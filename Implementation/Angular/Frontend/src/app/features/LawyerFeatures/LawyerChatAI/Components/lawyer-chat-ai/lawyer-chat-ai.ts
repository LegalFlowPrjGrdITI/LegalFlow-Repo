import { Component, OnInit, OnDestroy, inject, signal, computed } from '@angular/core';
import { Router } from '@angular/router';
import { finalize } from 'rxjs';

import { ChatStateService } from '../../services/chat-state.service';
import { LawyerChatApiService } from '../../services/lawyer-chat-api.service';
import { ChatMessageFactory } from '../../utils/chat-message.factory';
import { ChatHeader } from '../chat-header/chat-header';
import { ChatInputComponent, ChatInputEvent } from '../chat-input/chat-input';
import { ChatMessagesComponent } from '../chat-messages/chat-messages';
import { ChatSidebarComponent } from '../chat-sidebar/chat-sidebar';
import { AiUsageService } from '../../../Services/AiUsageService';
import { UserUsageStatus } from '../../../Models/UserUsageStatus.AI';

@Component({
  selector: 'app-lawyer-chat-ai-v2',
  standalone: true,
  imports: [ChatHeader, ChatMessagesComponent, ChatInputComponent, ChatSidebarComponent],
  templateUrl: './lawyer-chat-ai.html',
  styleUrl: './lawyer-chat-ai.css',
})
export class LawyerChatAIComponent implements OnInit, OnDestroy {
  private readonly api = inject(LawyerChatApiService);
  private readonly aiUsage = inject(AiUsageService);
  private readonly router = inject(Router);
  readonly state = inject(ChatStateService);

  isSidebarOpen = signal(false);

  deletingConversationId = signal<string | null>(null);
  isLoadingDeleted = signal(false);

  isLoadingCreated = signal(false);
  isLoadingQestion = signal(false);

  // Signals الخاصة بإدارة كوتا الاستخدام
  usageStatus = signal<UserUsageStatus | null>(null);
  timeRemaining = signal<string>('');
  private timerInterval: any = null;

  // Computed Signal للتحقق من استنفاد المحاولات
  isQuotaExceeded = computed(() => {
    const status = this.usageStatus();
    return status ? status.dailyQuota > 0 && status.remainingRequests <= 0 : false;
  });

  ngOnInit(): void {
    this.loadConversations();
    this.loadUsageStatus();
  }

  goToSubscription(): void {
    this.router.navigate(['/lawyer/subscription']);
  }

  ngOnDestroy(): void {
    if (this.timerInterval) {
      clearInterval(this.timerInterval);
    }
  }

  // ===========================
  // Usage Status & Countdown
  // ===========================

  loadUsageStatus(): void {
    this.aiUsage.getUsageStatus().subscribe({
      next: (res) => {
        // افترضنا أن الـ API يرجع الكائن داخل res.data أو res مباشرة حسب الهيكلة
        const data: UserUsageStatus = res || res;
        this.usageStatus.set(data);

        if (data.remainingRequests <= 0) {
          this.startCountdown(new Date(data.nextResetTimeUtc));
        } else {
          this.stopCountdown();
        }
      },
      error: (err) => console.error('فشل في جلب حالة الاستخدام', err),
    });
  }

  private startCountdown(resetDate: Date): void {
    this.stopCountdown();

    const updateTimer = () => {
      const now = new Date().getTime();
      const distance = resetDate.getTime() - now;

      if (distance <= 0) {
        this.stopCountdown();
        this.loadUsageStatus(); // إعادة فحص الكوتا تلقائياً عند انتهاء الـ 24 ساعة
        return;
      }

      const hours = Math.floor(distance / (1000 * 60 * 60));
      const minutes = Math.floor((distance % (1000 * 60 * 60)) / (1000 * 60));
      this.timeRemaining.set(`${hours} ساعة و ${minutes} دقيقة`);
    };

    updateTimer();
    this.timerInterval = setInterval(updateTimer, 60000); // تحديث كل دقيقة
  }

  private stopCountdown(): void {
    if (this.timerInterval) {
      clearInterval(this.timerInterval);
      this.timerInterval = null;
    }
    this.timeRemaining.set('');
  }

  // ===========================
  // Conversations
  // ===========================

  loadConversations(): void {
    this.api.getConversations().subscribe({
      next: (res) => {
        this.state.setConversations(res.data);
      },
    });
  }

  selectConversation(id: string): void {
    this.state.selectConversation(id);

    this.api.getConversationMessages(id).subscribe({
      next: (res) => {
        this.state.setMessages(res.data);
      },
      complete: () => {
        this.state.stopLoading();
      },
    });

    this.isSidebarOpen.set(false);
  }

  startConversation(): void {
    this.isLoadingCreated.set(true);
    this.api.startConversation().subscribe({
      next: (res) => {
        this.state.addConversation(res.data);
        this.state.selectConversation(res.data.id);
        this.state.clearMessages();
      },
      error: () => this.isLoadingCreated.set(false),
      complete: () => this.isLoadingCreated.set(false),
    });
  }

  deleteConversation(id: string): void {
    this.deletingConversationId.set(id);
    this.isLoadingDeleted.set(true);

    this.api.deleteConversation(id).subscribe({
      next: () => this.state.removeConversation(id),
      error: () => {
        this.isLoadingDeleted.set(false);
        this.deletingConversationId.set(null);
      },
      complete: () => {
        this.isLoadingDeleted.set(false);
        this.deletingConversationId.set(null);
      },
    });
  }

  // ===========================
  // Send Message
  // ===========================

  sendMessage(event: ChatInputEvent): void {
    if (this.isQuotaExceeded()) return;

    this.isLoadingQestion.set(true);
    const formData = new FormData();

    if (event.question) formData.append('question', event.question);
    if (event.file) formData.append('file', event.file);
    if (this.state.selectedConversationId()) {
      formData.append('conversationId', this.state.selectedConversationId());
    }

    const userMessage = ChatMessageFactory.createUserMessage(event.question, '', !!event.file);
    const typingMessage = ChatMessageFactory.createTypingMessage();

    this.state.addMessages([userMessage, typingMessage]);
    this.state.startLoading();

    this.api
      .sendMessage(formData)
      .pipe(finalize(() => this.state.stopLoading()))
      .subscribe({
        next: (res) => {
          this.state.updateMessage(
            typingMessage.id,
            ChatMessageFactory.replaceTypingMessage(typingMessage, res.data.answer),
          );

          this.state.updateConversation(this.state.selectedConversationId(), {
            lastMessage: res.data.answer,
            lastMessageAt: new Date().toISOString(),
          });

          // خصم الاستخدام وتحديث الكوتا المتبقية بعد كل استجابة ناجحة
          this.loadUsageStatus();
        },
        error: (err) => {
          this.isLoadingQestion.set(false);
          
          // إذا كان الخطأ بسبب انتهاء الكوتا
          if (err.status === 429) {
            this.loadUsageStatus();
          }

          this.state.updateMessage(typingMessage.id, {
            content: err?.error?.message || 'حدث خطأ أثناء إرسال الرسالة.',
            isTyping: false,
          });
        },
        complete: () => {
          this.isLoadingQestion.set(false);
        },
      });
  }
}