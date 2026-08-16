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
  // STATE
  // =========================================================

  readonly messages = signal<ChatMessageResponse[]>([]);

  readonly messageText = signal('');

  readonly selectedConversation = signal<ConversationDTO | undefined>(undefined);

  conversations: ConversationDTO[] = [];

  currentUserId = this.jwtService.getUserId()!;

  // =========================================================
  // FILE ATTACHMENTS
  // =========================================================

  /**
   * Files selected by the user
   * and waiting to be sent.
   */
  selectedFiles: File[] = [];

  /**
   * Allowed file types.
   *
   * We allow common legal documents:
   * PDF
   * Word
   * Excel
   * Images
   */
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

  /**
   * Maximum size for a single attachment.
   *
   * 10 MB.
   */
  readonly maxFileSize = 10 * 1024 * 1024;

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

    /*
     * IMPORTANT:
     *
     * Start SignalR BEFORE registering listeners.
     */
    await this.chatHub.startConnection();

    this.registerSignalREvents();

    /*
     * Read lawyer userId from:
     *
     * /client/chat?userId=xxxx
     */
    this.route.queryParams.subscribe((params) => {
      const userId = params['userId'];

      this.loadConversations(userId);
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

  private openConversationByUserId(userId: string): void {
    if (!userId) {
      return;
    }

    /*
     * First check existing conversations.
     */

    const existingConversation = this.conversations.find(
      (conversation) => conversation.userId?.toLowerCase() === userId.toLowerCase(),
    );

    if (existingConversation) {
      this.selectConversation(existingConversation);

      return;
    }

    /*
     * Conversation doesn't exist yet.
     *
     * Get lawyer information from
     * Start Conversation endpoint.
     */

    this.clientService.startConversation(userId).subscribe({
      next: (response: any) => {
        if (!response?.succeeded || !response?.data) {
          console.error('Failed to start conversation:', response?.message);

          return;
        }

        const lawyer = response.data;

        /*
         * Build temporary conversation object.
         *
         * No database conversation is created here.
         * The first message will create ClientMessage.
         */

        const conversation: ConversationDTO = {
          userId: lawyer.userId,

          name: lawyer.name,

          imageUrl: lawyer.imageUrl,

          lastMessage: '',

          lastMessageAt: '',

          lastMessageFromMe: false,
          unreadCount: 0,
          hasAttachments: false,

          lastAttachmentFileName: null,
        };

        /*
         * Add it to the list so it appears
         * immediately in the sidebar.
         */

        this.conversations = [conversation, ...this.conversations];

        /*
         * Open chat.
         */

        this.selectConversation(conversation);

        this.cdr.detectChanges();
      },

      error: (error) => {
        console.error('Start conversation error:', error);
      },
    });
  }

  // =========================================================
  // SELECT CONVERSATION
  // =========================================================

  selectConversation(conversation: ConversationDTO): void {
    /*
     * Stop typing for previous conversation.
     */

    this.stopTyping();

    /*
     * Clear typing indicator.
     */

    this.isTyping = false;

    /*
     * Clear files selected for previous conversation.
     */

    this.clearSelectedFiles();

    /*
     * Set selected conversation.
     */

    this.selectedConversation.set(conversation);

    /*
     * Load messages.
     */

    this.loadMessages(conversation.userId);

    /*
     * Reset online state before checking.
     */

    this.isOnline = false;

    /*
     * Ask SignalR for current status.
     */

    this.chatHub.isUserOnline(conversation.userId);

    /*
     * Watch this user for future
     * Online / Offline events.
     */

    this.chatHub.watchUser(conversation.userId);

    /*
     * Mark messages as read.
     */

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

  private loadConversations(requestedUserId?: string): void {
    this.conversationService.getConversations().subscribe({
      next: (response: any) => {
        const list: ConversationDTO[] = response?.data ?? response ?? [];

        this.conversations = list;

        /*
         * If a specific lawyer was requested
         * from the profile page:
         *
         * /client/chat?userId=LAWYER_ID
         *
         * open that conversation.
         */

        if (requestedUserId) {
          this.openConversationByUserId(requestedUserId);

          return;
        }

        /*
         * Normal chat page:
         *
         * No userId in URL.
         *
         * Select first conversation.
         */

        if (this.conversations.length > 0 && !this.selectedConversation()) {
          setTimeout(() => {
            this.selectConversation(this.conversations[0]);
          }, 0);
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

      /*
       * Add message only if it belongs
       * to the currently opened conversation.
       */

      if (
        activeChat &&
        (message.senderId?.toLowerCase() === activeChat.userId?.toLowerCase() ||
          message.senderId?.toLowerCase() === this.currentUserId?.toLowerCase())
      ) {
        this.messages.update((messages) => {
          const exists = messages.some((m) => m.id === message.id);

          if (exists) {
            return messages;
          }

          return [...messages, message];
        });
      }

      /*
       * Update conversation list.
       */

      const isMine = message.senderId?.toLowerCase() === this.currentUserId?.toLowerCase();

      const targetUserId = isMine ? activeChat?.userId : message.senderId;

      if (!targetUserId) {
        return;
      }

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

      if (!activeChat) {
        return;
      }

      const isMatch = activeChat.userId?.toLowerCase() === conversationUserId?.toLowerCase();

      if (!isMatch) {
        return;
      }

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

    // =======================================================
    // USER TYPING
    // =======================================================

    this.chatHub.onTyping((senderId?: string) => {
      console.log('🔥 UserTyping event received from:', senderId);

      const activeChat = this.selectedConversation();

      if (
        !senderId ||
        (activeChat && activeChat.userId?.toLowerCase() === senderId?.toLowerCase())
      ) {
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

      if (
        !senderId ||
        (activeChat && activeChat.userId?.toLowerCase() === senderId?.toLowerCase())
      ) {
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
          ? ({
              ...conversation,
              isOnline: true,
            } as any)
          : conversation,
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
          ? ({
              ...conversation,
              isOnline: false,
            } as any)
          : conversation,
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
          ? ({
              ...conversation,
              isOnline: online,
            } as any)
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

    if (!activeChat) {
      return;
    }

    /*
     * Tell receiver that current user
     * is typing.
     */

    this.chatHub.typing(activeChat.userId);

    /*
     * Clear previous timeout.
     */

    if (this.typingTimeout) {
      clearTimeout(this.typingTimeout);
    }

    /*
     * Stop typing after 1 second.
     */

    this.typingTimeout = setTimeout(() => {
      this.stopTyping();
    }, 1000);
  }

  // =========================================================
  // STOP TYPING
  // =========================================================

  private stopTyping(): void {
    const activeChat = this.selectedConversation();

    if (!activeChat) {
      return;
    }

    this.chatHub.stopTyping(activeChat.userId);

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

    if (!input.files || input.files.length === 0) {
      return;
    }

    const files = Array.from(input.files);

    for (const file of files) {
      /*
       * Validate file size.
       */

      if (file.size > this.maxFileSize) {
        console.error(`File "${file.name}" exceeds the maximum size of 10 MB.`);

        continue;
      }

      /*
       * Validate file type.
       */

      if (!this.allowedFileTypes.includes(file.type)) {
        console.error(`File type "${file.type}" is not allowed.`);

        continue;
      }

      /*
       * Prevent duplicate files.
       */

      const alreadySelected = this.selectedFiles.some(
        (selectedFile) =>
          selectedFile.name === file.name &&
          selectedFile.size === file.size &&
          selectedFile.lastModified === file.lastModified,
      );

      if (alreadySelected) {
        continue;
      }

      this.selectedFiles.push(file);
    }

    /*
     * Reset input value.
     *
     * This allows selecting the same file
     * again after removing it.
     */

    input.value = '';

    this.cdr.detectChanges();
  }

  // =========================================================
  // REMOVE SELECTED FILE
  // =========================================================

  removeSelectedFile(index: number): void {
    if (index < 0 || index >= this.selectedFiles.length) {
      return;
    }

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

    if (!activeChat) {
      return;
    }

    const text = this.messageText().trim();

    /*
     * Allow:
     *
     * Text only
     * File only
     * Text + Files
     *
     * But don't send an empty message
     * without attachments.
     */

    if (!text && this.selectedFiles.length === 0) {
      return;
    }

    /*
     * Stop typing.
     */

    this.stopTyping();

    const request: SendMessageDTO = {
      receiverId: activeChat.userId,

      text,
    };

    /*
     * Copy files before sending.
     *
     * This prevents the array from being
     * accidentally modified while request
     * is in progress.
     */

    const filesToSend = [...this.selectedFiles];

    this.chatService.sendMessage(request, filesToSend).subscribe({
      next: (response) => {
        /*
         * Clear input.
         */

        this.messageText.set('');

        /*
         * Clear selected files.
         */

        this.clearSelectedFiles();

        /*
         * If backend returned the created
         * message, don't manually create
         * another message here.
         *
         * SignalR will send the message
         * to the clients.
         */

        const sentMessage = response?.data;

        const lastMessageText =
          sentMessage?.text ?? (filesToSend.length > 0 ? `📎 ${filesToSend.length} ملف` : text);

        const now = sentMessage?.createdOn ?? new Date().toISOString();

        /*
         * Update current conversation.
         */

        activeChat.lastMessage = lastMessageText;

        activeChat.lastMessageAt = now;

        activeChat.lastMessageFromMe = true;

        this.selectedConversation.set({
          ...activeChat,
        });

        /*
         * Update conversation list.
         */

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
