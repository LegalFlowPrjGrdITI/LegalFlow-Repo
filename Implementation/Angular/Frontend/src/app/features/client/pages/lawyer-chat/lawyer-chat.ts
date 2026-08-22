import { Component, inject, OnDestroy, OnInit, signal, ChangeDetectorRef } from '@angular/core';
import { CommonModule, DatePipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute } from '@angular/router';

import { ChatHubService } from '../../services/chat-hub';
import { ChatServcie } from '../../services/chat-servcie';
import { JwtService } from '../../../auth/services/Decode.service';

import { ChatMessageResponse } from '../../models/chat-message-response';
import { SendMessageDTO } from '../../models/send-message-dto';
import { ConversationDTO } from '../../../LawyerChatClient/models/conversation-dto';
import { Lawyerchatservice } from '../../../LawyerChatClient/services/lawyerchatservice';

import { ClientService } from '../../services/client-service';

@Component({
  selector: 'app-client-chat',
  standalone: true,
  imports: [CommonModule, DatePipe, FormsModule],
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

  private readonly clientService = inject(ClientService);
  private readonly cdr = inject(ChangeDetectorRef);
  private readonly route = inject(ActivatedRoute);

  // =========================================================
  // STATE (SIGNALS)
  // =========================================================

  readonly messages = signal<ChatMessageResponse[]>([]);
  readonly messageText = signal('');
  readonly selectedConversation = signal<ConversationDTO | undefined>(undefined);
  readonly isLoadingConversations = signal<boolean>(false);
  readonly isLoadingMessages = signal<boolean>(false);
  readonly isStartingConversation = signal<boolean>(false);

  conversations: ConversationDTO[] = [];
  currentUserId = this.jwtService.getUserId()!;

  // =========================================================
  // FILE ATTACHMENTS
  // =========================================================

  selectedFiles: File[] = [];

  readonly allowedFileTypes = [
    'application/pdf',
    'application/msword',
    'application/vnd.openxmlformats-officedocument.wordprocessingml.document',
    'application/vnd.ms-excel',
    'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet',
    'image/jpeg',
    'image/png',
    'image/webp',
  ];

  readonly maxFileSize = 10 * 1024 * 1024;

  // =========================================================
  // ONLINE / TYPING
  // =========================================================

  isOnline = false;
  isTyping = false;
  private typingTimeout?: ReturnType<typeof setTimeout>;
  private isSignalRConnected = false;

  // =========================================================
  // INIT
  // =========================================================

  ngOnInit(): void {
    this.currentUserId = this.jwtService.getUserId()!;

    // 1. بدء اتصال SignalR بأمان ودون تعطيل الواجهة
    this.chatHub.startConnection()
      .then(() => {
        this.isSignalRConnected = true;
        this.registerSignalREvents();
        
        // إذا كان تم اختيار محادثة بالفعل قبل كمال الاتصال
        const active = this.selectedConversation();
        if (active) {
          this.chatHub.isUserOnline(active.userId);
          this.chatHub.watchUser(active.userId);
        }
      })
      .catch((err) => console.error('SignalR Connection Error:', err));

    // 2. قراءة الـ Params والتعامل مع الطلبات مرة واحدة فقط لمنع الـ Race Condition
    this.route.queryParams.subscribe((params) => {
  const userId =
    params['userId'] ||
    params['lawyerId'];

  const consultationId =
    params['consultationId'];

  const lawyerName =
    params['lawyerName'] ||
    'المحامي';

  const lawyerPhoto =
    params['lawyerPhoto'] ||
    '';

  if (userId) {
    this.isStartingConversation.set(true);

    this.openConversationByUserId(
      userId,
      consultationId,
      lawyerName,
      lawyerPhoto
    );
  } else {
    this.loadConversations();
  }
});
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
  // OPEN CONVERSATION FROM QUERY PARAM
  // =========================================================

  private openConversationByUserId(
    userId: string,
    consultationId?: string,
    lawyerName?: string,
    lawyerPhoto?: string
  ): void {
    if (!userId) {
      this.isStartingConversation.set(false);
      return;
    }

    const existingConversation = this.conversations.find(
      (conversation) => conversation.userId?.toLowerCase() === userId.toLowerCase(),
    );

    if (existingConversation) {
      this.selectConversation(existingConversation);
      this.isStartingConversation.set(false);
      this.loadConversationsOnly();
      return;
    }

    if (!consultationId) {
      console.error('Consultation ID is required to start a conversation.');
      this.isStartingConversation.set(false);
      this.loadConversationsOnly();
      return;
    }

    // إنشاء كائن مؤقت فوراً لعرض الواجهة بسرعة 0ms
    const tempConversation: ConversationDTO = {
      userId: userId,
      name: lawyerName || 'المحامي',
      imageUrl: lawyerPhoto || '',
      lastMessage: '',
      lastMessageAt: new Date().toISOString(),
      lastMessageFromMe: false,
      unreadCount: 0,
      hasAttachments: false,
      lastAttachmentFileName: null,
    };

    this.selectConversation(tempConversation);

    this.clientService.startConversation(userId, consultationId).subscribe({
      next: (response: any) => {
        this.isStartingConversation.set(false);

        if (response?.succeeded && response?.data) {
          const lawyer = response.data;

          const updatedConversation: ConversationDTO = {
            userId: lawyer.userId || userId,
            name: lawyer.name || lawyer.fullName || 'المحامي',
            imageUrl: lawyer.imageUrl || lawyer.photoUrl || '',
            lastMessage: '',
            lastMessageAt: new Date().toISOString(),
            lastMessageFromMe: false,
            unreadCount: 0,
            hasAttachments: false,
            lastAttachmentFileName: null,
          };

          this.selectedConversation.set(updatedConversation);

          const index = this.conversations.findIndex(c => c.userId?.toLowerCase() === userId.toLowerCase());
          if (index !== -1) {
            this.conversations[index] = updatedConversation;
          } else {
            this.conversations = [updatedConversation, ...this.conversations];
          }
        }
        
        this.loadConversationsOnly();
        this.cdr.detectChanges();
      },
      error: (error) => {
        this.isStartingConversation.set(false);
        console.error('Start conversation error:', error);
        this.loadConversationsOnly();
        this.cdr.detectChanges();
      },
    });
  }

  // =========================================================
  // SELECT CONVERSATION
  // =========================================================

  selectConversation(conversation: ConversationDTO): void {
    this.stopTyping();
    this.isTyping = false;
    this.clearSelectedFiles();

    this.selectedConversation.set(conversation);
    this.loadMessages(conversation.userId);

    this.isOnline = false;

    // استدعاء SignalR فقط إذا كان الاتصال جاهزاً
    if (this.isSignalRConnected) {
      this.chatHub.isUserOnline(conversation.userId);
      this.chatHub.watchUser(conversation.userId);
    }

    this.chatService.markMessagesAsRead(conversation.userId).subscribe({
      next: () => {
        conversation.unreadCount = 0;

        this.conversations = this.conversations.map((c) =>
          c.userId === conversation.userId
            ? {
                ...c,
                unreadCount: 0,
              }
            : c,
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
    this.messages.set([]);
    this.isLoadingMessages.set(true);

    this.chatService.getMessages(receiverId).subscribe({
      next: (response: any) => {
        const dataList = response?.data ?? response ?? [];
        this.messages.set(dataList);
        this.isLoadingMessages.set(false);
        this.cdr.detectChanges();
      },
      error: (error) => {
        console.error('Error loading messages:', error);
        this.isLoadingMessages.set(false);
        this.cdr.detectChanges();
      },
    });
  }

  // =========================================================
  // LOAD CONVERSATIONS
  // =========================================================

  private loadConversations(): void {
    this.isLoadingConversations.set(true);

    this.conversationService.getConversations().subscribe({
      next: (response: any) => {
        const list: ConversationDTO[] = response?.data ?? response ?? [];
        this.conversations = list;
        this.isLoadingConversations.set(false);

        if (this.conversations.length > 0 && !this.selectedConversation()) {
          this.selectConversation(this.conversations[0]);
        }

        this.cdr.detectChanges();
      },
      error: (error) => {
        console.error('Error loading conversations:', error);
        this.isLoadingConversations.set(false);
        this.cdr.detectChanges();
      },
    });
  }

  private loadConversationsOnly(): void {
    this.conversationService.getConversations().subscribe({
      next: (response: any) => {
        const list: ConversationDTO[] = response?.data ?? response ?? [];
        const active = this.selectedConversation();

        if (active) {
          const exists = list.some(c => c.userId?.toLowerCase() === active.userId?.toLowerCase());
          this.conversations = exists ? list : [active, ...list];
        } else {
          this.conversations = list;
        }

        this.cdr.detectChanges();
      },
      error: (err) => console.error('Error background loading conversations:', err)
    });
  }

  // =========================================================
  // SIGNALR EVENTS
  // =========================================================

  private registerSignalREvents(): void {
    this.chatHub.onReceiveMessage((message) => {
      const activeChat = this.selectedConversation();

      if (
        activeChat &&
        (message.senderId?.toLowerCase() === activeChat.userId?.toLowerCase() ||
          message.senderId?.toLowerCase() === this.currentUserId?.toLowerCase())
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
        (conversation) => conversation.userId?.toLowerCase() === targetUserId.toLowerCase(),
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
        this.loadConversationsOnly();
      }

      this.cdr.detectChanges();
    });

    this.chatHub.onChatListUpdated(() => {
      this.loadConversationsOnly();
    });

    this.chatHub.onMessagesRead((conversationUserId) => {
      const activeChat = this.selectedConversation();
      if (!activeChat) return;

      const isMatch = activeChat.userId?.toLowerCase() === conversationUserId?.toLowerCase();
      if (!isMatch) return;

      this.messages.update((messages) =>
        messages.map((message) => {
          if (message.senderId?.toLowerCase() !== this.currentUserId?.toLowerCase()) {
            return message;
          }
          return {
            ...message,
            isRead: true,
          };
        }),
      );

      this.cdr.detectChanges();
    });

    this.chatHub.onTyping((senderId?: string) => {
      const activeChat = this.selectedConversation();
      if (
        !senderId ||
        (activeChat && activeChat.userId?.toLowerCase() === senderId?.toLowerCase())
      ) {
        this.isTyping = true;
        this.cdr.detectChanges();
      }
    });

    this.chatHub.onStopTyping((senderId?: string) => {
      const activeChat = this.selectedConversation();
      if (
        !senderId ||
        (activeChat && activeChat.userId?.toLowerCase() === senderId?.toLowerCase())
      ) {
        this.isTyping = false;
        this.cdr.detectChanges();
      }
    });

    this.chatHub.onUserOnline((userId) => {
      const activeChat = this.selectedConversation();
      if (activeChat && activeChat.userId?.toLowerCase() === userId?.toLowerCase()) {
        this.isOnline = true;
      }

      this.conversations = this.conversations.map((conversation) =>
        conversation.userId?.toLowerCase() === userId?.toLowerCase()
          ? ({ ...conversation, isOnline: true } as any)
          : conversation,
      );

      this.cdr.detectChanges();
    });

    this.chatHub.onUserOffline((userId) => {
      const activeChat = this.selectedConversation();
      if (activeChat && activeChat.userId?.toLowerCase() === userId?.toLowerCase()) {
        this.isOnline = false;
      }

      this.conversations = this.conversations.map((conversation) =>
        conversation.userId?.toLowerCase() === userId?.toLowerCase()
          ? ({ ...conversation, isOnline: false } as any)
          : conversation,
      );

      this.cdr.detectChanges();
    });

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
          : conversation,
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

    if (this.isSignalRConnected) {
      this.chatHub.typing(activeChat.userId);
    }

    if (this.typingTimeout) {
      clearTimeout(this.typingTimeout);
    }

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

    if (this.isSignalRConnected) {
      this.chatHub.stopTyping(activeChat.userId);
    }

    if (this.typingTimeout) {
      clearTimeout(this.typingTimeout);
      this.typingTimeout = undefined;
    }

    this.isTyping = false;
  }

  // =========================================================
  // SELECT FILES
  // =========================================================

  onFilesSelected(event: Event): void {
    const input = event.target as HTMLInputElement;

    if (!input.files || input.files.length === 0) return;

    const files = Array.from(input.files);

    for (const file of files) {
      if (file.size > this.maxFileSize) {
        console.error(`File "${file.name}" exceeds the maximum size of 10 MB.`);
        continue;
      }

      if (!this.allowedFileTypes.includes(file.type)) {
        console.error(`File type "${file.type}" is not allowed.`);
        continue;
      }

      const alreadySelected = this.selectedFiles.some(
        (selectedFile) =>
          selectedFile.name === file.name &&
          selectedFile.size === file.size &&
          selectedFile.lastModified === file.lastModified,
      );

      if (alreadySelected) continue;

      this.selectedFiles.push(file);
    }

    input.value = '';
    this.cdr.detectChanges();
  }

  // =========================================================
  // REMOVE SELECTED FILE
  // =========================================================

  removeSelectedFile(index: number): void {
    if (index < 0 || index >= this.selectedFiles.length) return;
    this.selectedFiles.splice(index, 1);
    this.cdr.detectChanges();
  }

  // =========================================================
  // CLEAR SELECTED FILES
  // =========================================================

  private clearSelectedFiles(): void {
    this.selectedFiles = [];
    this.cdr.detectChanges();
  }

  // =========================================================
  // SEND MESSAGE
  // =========================================================

  sendMessage(): void {
    const activeChat = this.selectedConversation();
    if (!activeChat) return;

    const text = this.messageText().trim();

    if (!text && this.selectedFiles.length === 0) return;

    this.stopTyping();

    const request: SendMessageDTO = {
      receiverId: activeChat.userId,
      text,
    };

    const filesToSend = [...this.selectedFiles];

    this.chatService.sendMessage(request, filesToSend).subscribe({
      next: (response) => {
        this.messageText.set('');
        this.clearSelectedFiles();

        const sentMessage = response?.data;
        const lastMessageText =
          sentMessage?.text ?? (filesToSend.length > 0 ? `📎 ${filesToSend.length} ملف` : text);

        const now = sentMessage?.createdOn ?? new Date().toISOString();

        activeChat.lastMessage = lastMessageText;
        activeChat.lastMessageAt = now;
        activeChat.lastMessageFromMe = true;

        this.selectedConversation.set({
          ...activeChat,
        });

        this.conversations = this.conversations.map((conversation) =>
          conversation.userId === activeChat.userId
            ? {
                ...conversation,
                lastMessage: lastMessageText,
                lastMessageAt: now,
                lastMessageFromMe: true,
              }
            : conversation,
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