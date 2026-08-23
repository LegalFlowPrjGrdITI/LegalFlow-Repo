import { CommonModule } from '@angular/common';
import { Component, ElementRef, OnInit, ViewChild, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Button } from '../../../../shared/ui/button/button';
import {
  ClientChatMessageDto,
  ConversationMode,
  ConversationSummaryDto,
  MessageRole,
} from '../../models/chat-client-ai';
import { ClientChatService } from '../../services/client-chat-ai-service';

import { NgIcon, provideIcons } from '@ng-icons/core';
import {
  lucideAlertTriangle,
  lucideArrowLeft,
  lucideBrainCircuit,
  lucideBriefcase,
  lucideFileCheck,
  lucideFileText,
  lucideRotateCcw,
  lucideSend,
  lucidePlusCircle,lucideMenu,lucideX
} from '@ng-icons/lucide';
import { MarkdownComponent } from 'ngx-markdown';
import { AiUsageBar } from '../../../../shared/components/ai-usage-bar/ai-usage-bar';

export interface ChatMessageUI {
  id: string;
  role: MessageRole;
  content: string;
  isUser: boolean;
  sentAt: Date | string;
  findings?: any[];
}

@Component({
  selector: 'app-client-contract-chat',
  standalone: true,
  imports: [CommonModule, FormsModule, Button, NgIcon, MarkdownComponent, AiUsageBar],
  providers: [
    provideIcons({
      lucideFileText,
      lucideBrainCircuit,
      lucideSend,
      lucideAlertTriangle,
      lucideArrowLeft,
      lucideFileCheck,
      lucideBriefcase,
      lucideRotateCcw,lucidePlusCircle,lucideMenu,lucideX
    }),
  ],
  templateUrl: './client-chat-ai.html',
  styleUrl: './client-chat-ai.css',
})
export class ClientChatAI implements OnInit {
  @ViewChild('usageBar') usageBar?: AiUsageBar;

  private chatService = inject(ClientChatService);

  @ViewChild('chatMessagesContainer') private chatMessagesContainer!: ElementRef;

  // UI States
  selectedFile: File | null = null;
  isAnalyzing: boolean = false;
  isMobileSidebarOpen: boolean = false;
  userPrompt: string = '';
  analysisSummary: { highRisks: number; mediumRisks: number } | null = null;

  // State
  currentConversationId: string | null = null;
  currentClientId: string = 'YOUR_VALID_CLIENT_GUID_HERE';

  // Signals
  conversationsHistory = signal<ConversationSummaryDto[]>([]);
  messages = signal<ChatMessageUI[]>([]);
  isloading = signal<boolean>(false);

  ngOnInit(): void {
    this.loadHistoryAndStart();
  }

  private scrollToBottom(): void {
    setTimeout(() => {
      if (this.chatMessagesContainer) {
        this.chatMessagesContainer.nativeElement.scrollTop =
          this.chatMessagesContainer.nativeElement.scrollHeight;
      }
    }, 50);
  }

  loadHistoryAndStart(): void {
    this.chatService.getClientConversations().subscribe({
      next: (res) => {
        if (res.succeeded && res.data) {
          this.conversationsHistory.set(res.data);

          if (res.data.length > 0) {
            this.selectConversation(res.data[0].id);
          } else {
            this.createNewChat();
          }
        }
      },
      error: () => this.createNewChat(),
    });
  }

  createNewChat(): void {
    const command = {
      clientId: this.currentClientId,
      title: `محادثة جديدة - ${new Date().toLocaleTimeString('ar-EG', { hour: '2-digit', minute: '2-digit' })}`,
      conversationMode: ConversationMode.Global,
    };

    this.chatService.createConversation(command).subscribe({
      next: (res) => {
        if (res.succeeded && res.data) {
          this.currentConversationId = res.data.id;
          this.mapDtoToUI(res.data.messages);
          this.clearFile();
          this.refreshHistory();
        }
      },
      error: (err) => console.error('Error creating new conversation:', err),
    });
  }

  selectConversation(conversationId: string): void {
    if (this.currentConversationId === conversationId) return;

    this.currentConversationId = conversationId;
    this.clearFile();

    this.chatService.getConversationMessages(conversationId).subscribe({
      next: (res) => {
        if (res.succeeded && res.data) {
          this.mapDtoToUI(res.data);
          this.scrollToBottom();
        }
      },
      error: (err) => console.error('Error loading conversation messages:', err),
    });
  }

  refreshHistory(): void {
    this.chatService.getClientConversations().subscribe({
      next: (res) => {
        if (res.succeeded && res.data) {
          this.conversationsHistory.set(res.data);
        }
      },
    });
  }

  toggleMobileSidebar(): void {
    this.isMobileSidebarOpen = !this.isMobileSidebarOpen;
  }

  onFileSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    if (input.files && input.files.length > 0) {
      this.selectedFile = input.files[0];
    }
  }

  clearFile(): void {
    this.selectedFile = null;
    this.analysisSummary = null;
  }

  startAgenticAnalysis(): void {
    if (!this.selectedFile || !this.currentConversationId) return;

    this.isAnalyzing = true;
    this.isloading.set(true);
    this.isMobileSidebarOpen = false;
    this.scrollToBottom();

    this.chatService.analyzeDocument(this.currentConversationId, this.selectedFile).subscribe({
      next: (res) => {
        if (res.succeeded && res.data) {
          this.messages.update((prev) => [...prev, this.mapSingleMessageToUI(res.data)]);

          const highRisks = res.data.findings.filter((f) => f.riskLevel === 3).length;
          const mediumRisks = res.data.findings.filter((f) => f.riskLevel === 2).length;
          this.analysisSummary = { highRisks, mediumRisks };
          this.scrollToBottom();
        }
      },
      error: (err) => console.error('Error analyzing document:', err),
      complete: () => {
        this.isAnalyzing = false;
        this.isloading.set(false);
      },
    });
  }

  sendMessage(): void {
    if (!this.userPrompt.trim() || !this.currentConversationId) return;

    const query = this.userPrompt;
    this.userPrompt = '';

    const optimisticUserMsg: ChatMessageUI = {
      id: crypto.randomUUID(),
      role: MessageRole.User,
      content: query,
      isUser: true,
      sentAt: new Date(),
    };

    this.messages.update((prev) => [...prev, optimisticUserMsg]);
    this.isloading.set(true);
    this.scrollToBottom();

    this.chatService
      .sendMessage({
        conversationId: this.currentConversationId,
        userMessage: query,
      })
      .subscribe({
        next: (res) => {
          if (res.succeeded && res.data) {
            this.messages.update((prev) => [...prev, this.mapSingleMessageToUI(res.data)]);
            this.scrollToBottom();
          }
        },
        error: (err) => {
          console.error('Error sending message:', err);
          this.usageBar?.refresh();
        },
        complete: () => {
          this.isloading.set(false);
          this.scrollToBottom();
        },
      });
  }

  private mapDtoToUI(messages: ClientChatMessageDto[]): void {
    const uiMessages = messages.map((msg) => this.mapSingleMessageToUI(msg));
    this.messages.set(uiMessages);
    this.scrollToBottom();
  }

  private mapSingleMessageToUI(msg: ClientChatMessageDto): ChatMessageUI {
    return {
      id: msg.id,
      role: msg.role,
      content: msg.content,
      isUser: msg.role === MessageRole.User,
      sentAt: msg.createdAt,
      findings: msg.findings || [],
    };
  }
}