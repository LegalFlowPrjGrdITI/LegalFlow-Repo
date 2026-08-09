import { CommonModule, DatePipe } from '@angular/common';
import { Component, inject, OnInit, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';

import { EmptyStateComponent } from '../../../../../shared/ui/empty-state/empty-state';
import { JwtService } from '../../../../auth/services/Decode.service';
import { ChatMessageResponse } from '../../../../client/models/chat-message-response';
import { ChatHubService } from '../../../../client/services/chat-hub';
import { ConversationDTO } from '../../../models/conversation-dto';
import { SendMessageDTO } from '../../../models/send-message-dto';
import { Lawyerchatservice } from '../../../services/lawyerchatservice';

@Component({
  selector: 'app-lawyer-chat',
  standalone: true,
  imports: [DatePipe, CommonModule, FormsModule, EmptyStateComponent],
  templateUrl: './lawyer-chat.html',
  styleUrl: './lawyer-chat.css',
})
export class LawyerChat implements OnInit {
  readonly messages = signal<ChatMessageResponse[]>([]);
  readonly chatHub = inject(ChatHubService);
  readonly jwtService = inject(JwtService);
  readonly chatService = inject(Lawyerchatservice);

  conversations: ConversationDTO[] = [];
  messageText = signal('');
  selectedConversation?: ConversationDTO;
  currentUserId = this.jwtService.getUserId()!;

  async ngOnInit(): Promise<void> {
    this.currentUserId = this.jwtService.getUserId()!;
    await this.chatHub.startConnection();
    this.registerSignalREvents();
    this.loadConversations();
  }

  selectConversation(conversation: ConversationDTO): void {
    this.selectedConversation = conversation;
    this.loadMessages(conversation.userId);

    // 1. تعليم الرسائل كمقروءة عند اختيار المحادثة
    this.chatService.markMessagesAsRead(conversation.userId).subscribe({
      next: () => {
        conversation.unreadCount = 0;
      },
      error: (err) => console.error('Mark as read error:', err),
    });
  }

  private registerSignalREvents(): void {
    // استقبال الرسائل الجديدة
    this.chatHub.onReceiveMessage((message) => {
      this.messages.update((messages) => {
        const exists = messages.some((m) => m.id === message.id);
        if (exists) return messages;
        return [...messages, message];
      });

      const isMyMessage = message.senderId === this.currentUserId;
      const targetUserId = isMyMessage ? this.selectedConversation?.userId : message.senderId;

      if (!targetUserId) return;

      const convIndex = this.conversations.findIndex((c) => c.userId === targetUserId);

      if (convIndex !== -1) {
        this.conversations[convIndex] = {
          ...this.conversations[convIndex],
          lastMessage: message.text ?? '',
          lastMessageAt: message.createdOn,
        };

        const [updatedConv] = this.conversations.splice(convIndex, 1);
        this.conversations.unshift(updatedConv);
      } else {
        this.loadConversations();
      }
    });

    // تحديث قائمة المحادثات
    this.chatHub.onChatListUpdated(() => {
      console.log('ChatListUpdated');
      this.loadConversations();
    });

    // 2. الاستماع لحدث قراءة الرسائل (MessagesRead)
    this.chatHub.onMessagesRead((conversationUserId) => {
      console.log('🔥 MessagesRead Raw Event Received from SignalR! ID:', conversationUserId);

      if (!this.selectedConversation) {
        console.warn('⚠️ No active conversation selected.');
        return;
      }

      const isMatch =
        this.selectedConversation.userId.toLowerCase() === conversationUserId.toLowerCase();

      if (!isMatch) return;

      // تحديث حالة رسائل المحامي المرسلة لتصبح isRead: true
      this.messages.update((messages) =>
        messages.map((m) => {
          if (m.senderId !== this.currentUserId) return m;

          return {
            ...m,
            isRead: true,
          };
        }),
      );
    });
  }

  loadMessages(receiverId: string): void {
    this.chatService.getMessages(receiverId).subscribe({
      next: (response) => {
        this.messages.set(response.data);
      },
      error: (err) => {
        console.error(err);
      },
    });
  }

  loadConversations(): void {
    this.chatService.getConversations().subscribe({
      next: (response) => {
        console.log(response.data);
        this.conversations = response.data;

        if (this.conversations.length > 0 && !this.selectedConversation) {
          this.selectConversation(this.conversations[0]);
        }
      },
    });
  }

  sendMessage(): void {
    if (!this.selectedConversation) return;

    const text = this.messageText().trim();
    if (!text) return;

    const request: SendMessageDTO = {
      receiverId: this.selectedConversation.userId,
      text,
    };

    this.chatService.sendMessage(request).subscribe({
      next: () => {
        this.messageText.set('');

        if (this.selectedConversation) {
          this.selectedConversation.lastMessage = text;
          this.selectedConversation.lastMessageAt = new Date().toISOString();
        }
      },
      error: (err) => {
        console.error('Send Message Error', err);
      },
    });
  }

  isMyMessage(message: ChatMessageResponse): boolean {
    return message.senderId === this.currentUserId;
  }
}
