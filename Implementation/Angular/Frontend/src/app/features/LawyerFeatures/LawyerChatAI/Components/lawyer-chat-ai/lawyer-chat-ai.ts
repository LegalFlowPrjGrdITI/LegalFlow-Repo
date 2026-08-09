import { Component, OnInit, inject, signal } from '@angular/core';
import { finalize } from 'rxjs';

import { ChatStateService } from '../../services/chat-state.service';
import { LawyerChatApiService } from '../../services/lawyer-chat-api.service';
import { ChatMessageFactory } from '../../utils/chat-message.factory';
import { ChatHeader } from '../chat-header/chat-header';
import { ChatInputComponent, ChatInputEvent } from '../chat-input/chat-input';
import { ChatMessagesComponent } from '../chat-messages/chat-messages';
import { ChatSidebarComponent } from '../chat-sidebar/chat-sidebar';

@Component({
  selector: 'app-lawyer-chat-ai-v2',
  standalone: true,
  imports: [ChatHeader, ChatMessagesComponent, ChatInputComponent, ChatSidebarComponent],
  templateUrl: './lawyer-chat-ai.html',
  styleUrl: './lawyer-chat-ai.css',
})
export class LawyerChatAIComponent implements OnInit {
  private readonly api = inject(LawyerChatApiService);
  readonly state = inject(ChatStateService);

  isSidebarOpen = signal(false);

  deletingConversationId = signal<string | null>(null);
  isLoadingDeleted = signal(false);

  isLoadingCreated = signal(false);
  isLoadingQestion = signal(false);

  ngOnInit(): void {
    this.loadConversations();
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
        // if (res.succeeded) this.state.stopLoading();
        console.log('Messages res:', res);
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
      error: (err) => {
        this.isLoadingCreated.set(false);
      },
      complete: () => {
        this.isLoadingCreated.set(false);
      },
    });
  }

  deleteConversation(id: string): void {
    this.deletingConversationId.set(id);
    this.isLoadingDeleted.set(true);

    this.api.deleteConversation(id).subscribe({
      next: () => {
        this.state.removeConversation(id);
      },
      error: (err) => {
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
    this.isLoadingQestion.set(true);
    const formData = new FormData();

    if (event.question) {
      formData.append('question', event.question);
    }

    if (event.file) {
      formData.append('file', event.file);
    }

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
        },
        error: () => {
          this.isLoadingQestion.set(false);
          this.state.updateMessage(typingMessage.id, {
            content: 'حدث خطأ أثناء إرسال الرسالة.',
            isTyping: false,
          });
        },
        complete: () => {
          this.isLoadingQestion.set(false);
        },
      });
  }
}
