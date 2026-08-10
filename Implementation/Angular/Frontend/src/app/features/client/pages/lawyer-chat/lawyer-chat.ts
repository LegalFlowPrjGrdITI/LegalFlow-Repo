import { CommonModule, DatePipe } from '@angular/common';
import { Component, ElementRef, inject, OnDestroy, OnInit, signal, ViewChild } from '@angular/core';
import { FormsModule } from '@angular/forms';

import { JwtService } from '../../../auth/services/JwtService';
import { ChatHubService } from '../../services/chat-hub';
import { ChatServcie } from '../../services/chat-servcie';

import { ConversationDTO } from '../../../LawyerChatClient/models/conversation-dto';
import { Lawyerchatservice } from '../../../LawyerChatClient/services/lawyerchatservice';
import { ChatMessageResponse } from '../../models/chat-message-response';
import { SendMessageDTO } from '../../models/send-message-dto';

@Component({
  selector: 'app-client-chat',
  standalone: true,
  imports: [CommonModule, DatePipe, FormsModule],
  templateUrl: './lawyer-chat.html',
  styleUrl: './lawyer-chat.css',
})
export class LawyerChatComponent implements OnInit, OnDestroy {
  readonly chatHub = inject(ChatHubService);
  readonly chatService = inject(ChatServcie);
  readonly conversationService = inject(Lawyerchatservice);
  readonly jwtService = inject(JwtService);

  readonly messages = signal<ChatMessageResponse[]>([]);
  readonly messageText = signal('');

  // تحويل selectedConversation إلى Signal يضمن تحديث الـ @if في HTML لحظياً
  readonly selectedConversation = signal<ConversationDTO | undefined>(undefined);

  conversations: ConversationDTO[] = [];
  currentUserId = this.jwtService.getUserId()!;

  @ViewChild('chatBody') chatBody!: ElementRef<HTMLDivElement>;

  private scrollToBottom(): void {
    queueMicrotask(() => {
      if (!this.chatBody) return;
      const element = this.chatBody.nativeElement;
      element.scrollTop = element.scrollHeight;
    });
  }

  async ngOnInit(): Promise<void> {
    await this.chatHub.startConnection();
    this.registerSignalREvents();
    this.loadConversations();
  }

  ngOnDestroy(): void {
    this.chatHub.stopConnection();
  }

  selectConversation(conversation: ConversationDTO): void {
    console.log('Select Conversation Fired');

    this.selectedConversation.set(conversation);

    this.loadMessages(conversation.userId);
    console.log('Calling MarkMessagesAsRead');

    this.chatService.markMessagesAsRead(conversation.userId).subscribe({
      next: () => {
        console.log('MarkMessagesAsRead Success');
        conversation.unreadCount = 0;
      },

      error: (e) => console.error(e),
    });
  }

  private loadMessages(receiverId: string): void {
    this.chatService.getMessages(receiverId).subscribe({
      next: (response: any) => {
        // التحقق من هيلكية البيانات المقبولة من الـ Backend
        const dataList = response?.data ?? response ?? [];
        this.messages.set(dataList);
        this.scrollToBottom();
      },
      error: console.error,
    });
  }

  private loadConversations(): void {
    this.conversationService.getConversations().subscribe({
      next: (response: any) => {
        // التأكد من استخراج القائمة بشكل صحيح
        const list: ConversationDTO[] = response?.data ?? response ?? [];
        this.conversations = list;

        // تحديد أول محادثة تلقائياً عند وجود محادثات وعدم وجود محادثة محددة سابقاً
        if (this.conversations.length > 0 && !this.selectedConversation()) {
          this.selectConversation(this.conversations[0]);
        }
      },
      error: console.error,
    });
  }

  private registerSignalREvents(): void {
    this.chatHub.onReceiveMessage((message) => {
      const activeChat = this.selectedConversation();

      // إضافة الرسالة إلى الشات المفتوح حالياً فقط إذا كانت متعلقة به
      if (
        activeChat &&
        (message.senderId === activeChat.userId || message.senderId === this.currentUserId)
      ) {
        this.messages.update((messages) => {
          const exists = messages.some((m) => m.id === message.id);
          if (exists) return messages;
          return [...messages, message];
        });
        this.scrollToBottom();
      }

      const isMine = message.senderId === this.currentUserId;
      const targetUserId = isMine ? activeChat?.userId : message.senderId;

      if (!targetUserId) return;

      const index = this.conversations.findIndex((x) => x.userId === targetUserId);

      if (index !== -1) {
        this.conversations[index] = {
          ...this.conversations[index],
          lastMessage: message.text ?? '',
          lastMessageAt: message.createdOn,
        };

        const [updated] = this.conversations.splice(index, 1);
        this.conversations.unshift(updated);
      } else {
        this.loadConversations();
      }
    });

    this.chatHub.onMessagesRead((conversationUserId) => {
      console.log('🔥 MessagesRead Raw Event Received from SignalR! ID:', conversationUserId);

      const activeChat = this.selectedConversation();
      if (!activeChat) {
        console.warn('⚠️ No active conversation selected.');
        return;
      }

      console.log('Active Chat User ID:', activeChat.userId);

      // ⚠️ تحويل الطرفين إلى Case Insensitive لضمان عدم فشل المقارنة
      const isMatch = activeChat.userId.toLowerCase() === conversationUserId.toLowerCase();

      console.log('Is Match:', isMatch);

      if (!isMatch) return;

      // تحديث حالة الرسائل المسجلة في الشات الحالية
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

    this.chatHub.onChatListUpdated(() => {
      this.loadConversations();
    });
  }

  sendMessage(): void {
    const activeChat = this.selectedConversation();
    if (!activeChat) return;

    const text = this.messageText().trim();
    if (!text) return;

    const request: SendMessageDTO = {
      receiverId: activeChat.userId,
      text,
    };

    this.chatService.sendMessage(request).subscribe({
      next: () => {
        this.messageText.set('');
        this.scrollToBottom();

        // تحديث آخر رسالة في المحادثة الحالية
        activeChat.lastMessage = text;
        activeChat.lastMessageAt = new Date().toISOString();
        this.selectedConversation.set({ ...activeChat });
      },
      error: console.error,
    });
  }

  isMyMessage(message: ChatMessageResponse): boolean {
    return message.senderId === this.currentUserId;
  }
}
