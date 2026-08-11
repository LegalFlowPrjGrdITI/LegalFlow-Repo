import {
  Component,
  inject,
  OnDestroy,
  OnInit,
  signal,
  ChangeDetectorRef,
} from '@angular/core';

import { CommonModule, DatePipe } from '@angular/common';
import { FormsModule } from '@angular/forms';

import { ChatHubService } from '../../services/chat-hub';
import { ChatServcie } from '../../services/chat-servcie';
import { JwtService } from '../../../auth/services/Decode.service';

import { ChatMessageResponse } from '../../models/chat-message-response';
import { SendMessageDTO } from '../../models/send-message-dto';
import { ConversationDTO } from '../../../LawyerChatClient/models/conversation-dto';
import { Lawyerchatservice } from '../../../LawyerChatClient/services/lawyerchatservice';

@Component({
  selector: 'app-client-chat',
  standalone: true,
  imports: [
    CommonModule,
    DatePipe,
    FormsModule,
  ],
  templateUrl: './lawyer-chat.html',
  styleUrl: './lawyer-chat.css',
})
export class LawyerChatComponent implements OnInit, OnDestroy {

  // =========================================================
  // SERVICES
  // =========================================================

  readonly chatHub = inject(ChatHubService);
  readonly chatService = inject(ChatServcie);
  readonly conversationService = inject(Lawyerchatservice);
  readonly jwtService = inject(JwtService);
  private readonly cdr = inject(ChangeDetectorRef);


  // =========================================================
  // STATE
  // =========================================================

  readonly messages = signal<ChatMessageResponse[]>([]);
  readonly messageText = signal('');
  readonly selectedConversation = signal<ConversationDTO | undefined>(undefined);

  conversations: ConversationDTO[] = [];
  currentUserId = this.jwtService.getUserId()!;


  // =========================================================
  // ONLINE / TYPING
  // =========================================================

  isOnline = false;
  isTyping = false;

  private typingTimeout?: ReturnType<typeof setTimeout>;


  // =========================================================
  // INIT
  // =========================================================

  async ngOnInit(): Promise<void> {
    this.currentUserId = this.jwtService.getUserId()!;

    // 1. تسجيل المستمعين أولاً لضمان الاستجابة لـ SignalR
    this.registerSignalREvents();

    // 2. بدء الاتصال
    await this.chatHub.startConnection();

    // 3. تحميل القوائم
    this.loadConversations();
  }


  // =========================================================
  // DESTROY
  // =========================================================

  ngOnDestroy(): void {
    if (this.typingTimeout) {
      clearTimeout(this.typingTimeout);
    }

    this.chatHub.stopConnection();
  }


  // =========================================================
  // SELECT CONVERSATION
  // =========================================================

  selectConversation(conversation: ConversationDTO): void {
    // Stop previous typing listener
    this.stopTyping();

    this.selectedConversation.set(conversation);

    this.loadMessages(conversation.userId);

    // Reset online status
    this.isOnline = false;

    // Check current user status
    this.chatHub.isUserOnline(conversation.userId);

    // Watch selected user
    this.chatHub.watchUser(conversation.userId);

    // Mark messages as read
    this.chatService.markMessagesAsRead(conversation.userId).subscribe({
      next: () => {
        conversation.unreadCount = 0;

        this.conversations = this.conversations.map(c =>
          c.userId === conversation.userId
            ? { ...c, unreadCount: 0 }
            : c
        );
        this.cdr.detectChanges();
      },
      error: (error) => {
        console.error('Mark messages as read error:', error);
      },
    });
  }


  // =========================================================
  // LOAD MESSAGES
  // =========================================================

  private loadMessages(receiverId: string): void {
    this.chatService.getMessages(receiverId).subscribe({
      next: (response: any) => {
        const dataList = response?.data ?? response ?? [];
        this.messages.set(dataList);
        this.cdr.detectChanges();
      },
      error: (error) => {
        console.error('Error loading messages:', error);
      },
    });
  }


  // =========================================================
  // LOAD CONVERSATIONS
  // =========================================================

  private loadConversations(): void {
    this.conversationService.getConversations().subscribe({
      next: (response: any) => {
        const list: ConversationDTO[] = response?.data ?? response ?? [];
        this.conversations = list;

        // Select first conversation if none is selected
        if (this.conversations.length > 0 && !this.selectedConversation()) {
          this.selectConversation(this.conversations[0]);
        }
        this.cdr.detectChanges();
      },
      error: (error) => {
        console.error('Error loading conversations:', error);
      },
    });
  }


  // =========================================================
  // SIGNALR EVENTS
  // =========================================================

  private registerSignalREvents(): void {

    // =======================================================
    // RECEIVE MESSAGE
    // =======================================================

    this.chatHub.onReceiveMessage((message) => {
      const activeChat = this.selectedConversation();

      if (
        activeChat &&
        (
          message.senderId?.toLowerCase() === activeChat.userId?.toLowerCase() ||
          message.senderId?.toLowerCase() === this.currentUserId?.toLowerCase()
        )
      ) {
        this.messages.update((messages) => {
          const exists = messages.some((m) => m.id === message.id);
          if (exists) return messages;
          return [...messages, message];
        });
      }

      const isMine = message.senderId?.toLowerCase() === this.currentUserId?.toLowerCase();
      const targetUserId = isMine ? activeChat?.userId : message.senderId;

      if (!targetUserId) return;

      const index = this.conversations.findIndex(
        (x) => x.userId?.toLowerCase() === targetUserId.toLowerCase()
      );

      if (index !== -1) {
        this.conversations[index] = {
          ...this.conversations[index],
          lastMessage: message.text ?? '',
          lastMessageAt: message.createdOn,
        };

        const [updatedConversation] = this.conversations.splice(index, 1);
        this.conversations.unshift(updatedConversation);
      } else {
        this.loadConversations();
      }

      this.cdr.detectChanges();
    });


    // =======================================================
    // CHAT LIST UPDATED
    // =======================================================

    this.chatHub.onChatListUpdated(() => {
      console.log('ChatListUpdated');
      this.loadConversations();
    });


    // =======================================================
    // MESSAGES READ
    // =======================================================

    this.chatHub.onMessagesRead((conversationUserId) => {
      console.log('MessagesRead:', conversationUserId);

      const activeChat = this.selectedConversation();
      if (!activeChat) return;

      const isMatch = activeChat.userId?.toLowerCase() === conversationUserId?.toLowerCase();
      if (!isMatch) return;

      this.messages.update((messages) =>
        messages.map((message) => {
          if (message.senderId?.toLowerCase() !== this.currentUserId?.toLowerCase()) {
            return message;
          }
          return { ...message, isRead: true };
        })
      );
      this.cdr.detectChanges();
    });


    // =======================================================
    // USER TYPING
    // =======================================================

    this.chatHub.onTyping((senderId?: string) => {
      console.log('🔥 UserTyping event received from:', senderId);
      const activeChat = this.selectedConversation();

      // التحقق من أن الذي يكتب هو صاحب المحادثة المفتوحة حالياً
      if (!senderId || (activeChat && activeChat.userId?.toLowerCase() === senderId?.toLowerCase())) {
        this.isTyping = true;
        this.cdr.detectChanges();
      }
    });


    // =======================================================
    // USER STOPPED TYPING
    // =======================================================

    this.chatHub.onStopTyping((senderId?: string) => {
      console.log('🛑 UserStoppedTyping event received from:', senderId);
      const activeChat = this.selectedConversation();

      if (!senderId || (activeChat && activeChat.userId?.toLowerCase() === senderId?.toLowerCase())) {
        this.isTyping = false;
        this.cdr.detectChanges();
      }
    });


    // =======================================================
    // USER ONLINE
    // =======================================================

    this.chatHub.onUserOnline((userId) => {
      const activeChat = this.selectedConversation();

      if (activeChat && activeChat.userId?.toLowerCase() === userId?.toLowerCase()) {
        this.isOnline = true;
      }

      this.conversations = this.conversations.map((conversation) =>
        conversation.userId?.toLowerCase() === userId?.toLowerCase()
          ? ({ ...conversation, isOnline: true } as any)
          : conversation
      );
      this.cdr.detectChanges();
    });


    // =======================================================
    // USER OFFLINE
    // =======================================================

    this.chatHub.onUserOffline((userId) => {
      const activeChat = this.selectedConversation();

      if (activeChat && activeChat.userId?.toLowerCase() === userId?.toLowerCase()) {
        this.isOnline = false;
      }

      this.conversations = this.conversations.map((conversation) =>
        conversation.userId?.toLowerCase() === userId?.toLowerCase()
          ? ({ ...conversation, isOnline: false } as any)
          : conversation
      );
      this.cdr.detectChanges();
    });


    // =======================================================
    // ONLINE STATUS
    // =======================================================

    this.chatHub.onUserOnlineStatus((data) => {
      const userId = data.userId;
      const online = data.isOnline;

      const activeChat = this.selectedConversation();

      if (activeChat && activeChat.userId?.toLowerCase() === userId?.toLowerCase()) {
        this.isOnline = online;
      }

      this.conversations = this.conversations.map((conversation) =>
        conversation.userId?.toLowerCase() === userId?.toLowerCase()
          ? ({ ...conversation, isOnline: online } as any)
          : conversation
      );
      this.cdr.detectChanges();
    });
  }


  // =========================================================
  // MESSAGE INPUT
  // =========================================================

  onMessageInput(text: string): void {
    this.messageText.set(text);

    const activeChat = this.selectedConversation();
    if (!activeChat) return;

    // Start typing
    this.chatHub.typing(activeChat.userId);

    // Clear previous timeout
    if (this.typingTimeout) {
      clearTimeout(this.typingTimeout);
    }

    // Stop typing after 1 second of inactivity
    this.typingTimeout = setTimeout(() => {
      this.stopTyping();
    }, 1000);
  }


  // =========================================================
  // STOP TYPING
  // =========================================================

  private stopTyping(): void {
    const activeChat = this.selectedConversation();
    if (!activeChat) return;

    this.chatHub.stopTyping(activeChat.userId);
  }


  // =========================================================
  // SEND MESSAGE
  // =========================================================

  sendMessage(): void {
    const activeChat = this.selectedConversation();
    if (!activeChat) return;

    const text = this.messageText().trim();
    if (!text) return;

    // Stop typing
    this.stopTyping();

    const request: SendMessageDTO = {
      receiverId: activeChat.userId,
      text,
    };

    this.chatService.sendMessage(request).subscribe({
      next: () => {
        this.messageText.set('');

        // Update current conversation
        activeChat.lastMessage = text;
        activeChat.lastMessageAt = new Date().toISOString();

        this.selectedConversation.set({ ...activeChat });

        // Update conversation list
        this.conversations = this.conversations.map((conversation) =>
          conversation.userId === activeChat.userId
            ? {
                ...conversation,
                lastMessage: text,
                lastMessageAt: new Date().toISOString(),
              }
            : conversation
        );
        this.cdr.detectChanges();
      },
      error: (error) => {
        console.error('Send Message Error:', error);
      },
    });
  }


  // =========================================================
  // MESSAGE OWNER
  // =========================================================

  isMyMessage(message: ChatMessageResponse): boolean {
    return message.senderId?.toLowerCase() === this.currentUserId?.toLowerCase();
  }
}