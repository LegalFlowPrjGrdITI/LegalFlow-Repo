import {
  Component,
  ElementRef,
  inject,
  OnDestroy,
  OnInit,
  signal,
  ViewChild,
  ChangeDetectorRef,
} from '@angular/core';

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
import { UnreadChatStore } from '../../services/unread-chat.store';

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
  readonly unreadChat = inject(UnreadChatStore);

  private readonly clientService = inject(ClientService);
  private readonly cdr = inject(ChangeDetectorRef);
  private readonly route = inject(ActivatedRoute);

  // =========================================================
  // STATE
  // =========================================================

  @ViewChild('messagesContainer')
  private messagesContainer?: ElementRef<HTMLDivElement>;

  /** نص البحث في قائمة المحادثات */
  readonly searchTerm = signal('');

  readonly messages = signal<ChatMessageResponse[]>([]);
  readonly messageText = signal('');
  readonly selectedConversation = signal<ConversationDTO | undefined>(
    undefined
  );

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

    /*
     * IMPORTANT:
     *
     * Load conversations immediately.
     *
     * Previously this was only called when there was no userId
     * in the query params.
     *
     * So when opening:
     *
     * /lawyer-chat?userId=...
     *
     * the application waited for startConversation()
     * before loading the chat list.
     *
     * This was the reason for the visible delay.
     */
    this.loadConversations();

    // =========================================================
    // Start SignalR independently
    // =========================================================

    this.chatHub
      .startConnection()
      .then(() => {
        this.isSignalRConnected = true;

        this.registerSignalREvents();

        const active = this.selectedConversation();

        if (active) {
          this.chatHub.isUserOnline(active.userId);
          this.chatHub.watchUser(active.userId);
        }
      })
      .catch((err) => {
        console.error('SignalR Connection Error:', err);
      });

    // =========================================================
    // Query Params
    // =========================================================

    this.route.queryParams.subscribe((params) => {
      const userId = params['userId'] || params['lawyerId'];

      const consultationId = params['consultationId'];

      const lawyerName = params['lawyerName'] || 'المحامي';

      const lawyerPhoto = params['lawyerPhoto'] || '';

      if (userId) {
        this.isStartingConversation.set(true);

        /*
         * Do NOT wait for conversations API.
         *
         * Open the requested conversation immediately.
         */
        this.openConversationByUserId(
          userId,
          consultationId,
          lawyerName,
          lawyerPhoto
        );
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

    // الاتصال مشترك مع بادج الرسائل في السايد بار، فمبنقفلوش
    const active = this.selectedConversation();

    if (active && this.isSignalRConnected) {
      this.chatHub.unwatchUser(active.userId);
    }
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

    const normalizedUserId = userId.toLowerCase();

    // =========================================================
    // Check existing conversation
    // =========================================================

    const existingConversation = this.conversations.find(
      (conversation) =>
        conversation.userId?.toLowerCase() === normalizedUserId
    );

    if (existingConversation) {
      this.selectConversation(existingConversation);

      this.isStartingConversation.set(false);

      return;
    }

    // =========================================================
    // Consultation is required only when we need to start
    // a new conversation.
    // =========================================================

    if (!consultationId) {
      console.error(
        'Consultation ID is required to start a conversation.'
      );

      this.isStartingConversation.set(false);

      return;
    }

    // =========================================================
    // Create temporary conversation immediately
    // =========================================================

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

    /*
     * Show the conversation immediately.
     */
    this.selectConversation(tempConversation);

    /*
     * Add it to the list immediately if it doesn't exist.
     */
    const alreadyExists = this.conversations.some(
      (conversation) =>
        conversation.userId?.toLowerCase() === normalizedUserId
    );

    if (!alreadyExists) {
      this.conversations = [
        tempConversation,
        ...this.conversations,
      ];

      this.cdr.detectChanges();
    }

    // =========================================================
    // Start conversation on backend
    // =========================================================

    this.clientService
      .startConversation(userId, consultationId)
      .subscribe({
        next: (response: any) => {
          this.isStartingConversation.set(false);

          if (response?.succeeded && response?.data) {
            const lawyer = response.data;

            const updatedConversation: ConversationDTO = {
              userId: lawyer.userId || userId,

              name:
                lawyer.name ||
                lawyer.fullName ||
                lawyerName ||
                'المحامي',

              imageUrl:
                lawyer.imageUrl ||
                lawyer.photoUrl ||
                lawyerPhoto ||
                '',

              lastMessage: '',
              lastMessageAt: new Date().toISOString(),
              lastMessageFromMe: false,
              unreadCount: 0,
              hasAttachments: false,
              lastAttachmentFileName: null,
            };

            /*
             * Update selected conversation.
             */
            this.selectedConversation.set(
              updatedConversation
            );

            /*
             * Replace temporary conversation instead
             * of creating a duplicate.
             */
            const index = this.conversations.findIndex(
              (conversation) =>
                conversation.userId?.toLowerCase() ===
                normalizedUserId
            );

            if (index !== -1) {
              this.conversations[index] =
                updatedConversation;
            } else {
              this.conversations = [
                updatedConversation,
                ...this.conversations,
              ];
            }

            /*
             * Keep SignalR status updated.
             */
            if (this.isSignalRConnected) {
              this.chatHub.isUserOnline(
                updatedConversation.userId
              );

              this.chatHub.watchUser(
                updatedConversation.userId
              );
            }
          }

          /*
           * Refresh the list in background.
           *
           * It doesn't block the UI anymore.
           */
          this.loadConversationsOnly();

          this.cdr.detectChanges();
        },

        error: (error) => {
          this.isStartingConversation.set(false);

          console.error(
            'Start conversation error:',
            error
          );

          /*
           * Don't clear the already displayed
           * conversation.
           *
           * The user can still see the UI.
           */
          this.loadConversationsOnly();

          this.cdr.detectChanges();
        },
      });
  }

  // =========================================================
  // SELECT CONVERSATION
  // =========================================================

  selectConversation(
    conversation: ConversationDTO
  ): void {
    this.stopTyping();

    this.isTyping = false;

    this.clearSelectedFiles();

    this.selectedConversation.set(conversation);

    this.loadMessages(conversation.userId);

    this.isOnline = false;

    // =========================================================
    // SignalR
    // =========================================================

    if (this.isSignalRConnected) {
      this.chatHub.isUserOnline(
        conversation.userId
      );

      this.chatHub.watchUser(
        conversation.userId
      );
    }

    // =========================================================
    // Mark Messages As Read
    // =========================================================

    const previousUnread = conversation.unreadCount ?? 0;

    this.chatService
      .markMessagesAsRead(conversation.userId)
      .subscribe({
        next: () => {
          this.unreadChat.decrement(previousUnread);

          conversation.unreadCount = 0;

          this.conversations =
            this.conversations.map((c) =>
              c.userId?.toLowerCase() ===
              conversation.userId?.toLowerCase()
                ? {
                    ...c,
                    unreadCount: 0,
                  }
                : c
            );

          this.cdr.detectChanges();
        },

        error: (error) => {
          console.error(
            'Mark messages as read error:',
            error
          );
        },
      });
  }

  // =========================================================
  // LOAD MESSAGES
  // =========================================================

  private loadMessages(
    receiverId: string
  ): void {
    this.isLoadingMessages.set(true);

    this.chatService
      .getMessages(receiverId)
      .subscribe({
        next: (response: any) => {
          const dataList =
            response?.data ??
            response ??
            [];

          this.messages.set(
            this.mergeMessages(this.messages(), dataList)
          );

          this.isLoadingMessages.set(false);

          this.cdr.detectChanges();

          this.scrollToBottom();
        },

        error: (error) => {
          console.error(
            'Error loading messages:',
            error
          );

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

    this.conversationService
      .getConversations()
      .subscribe({
        next: (response: any) => {
          const list: ConversationDTO[] =
            response?.data ??
            response ??
            [];

          const active =
            this.selectedConversation();

          /*
           * If there is already an active conversation
           * opened from query params, preserve it.
           */
          if (active) {
            const activeId =
              active.userId?.toLowerCase();

            const exists = list.some(
              (conversation) =>
                conversation.userId?.toLowerCase() ===
                activeId
            );

            this.conversations = exists
              ? list
              : [active, ...list];
          } else {
            this.conversations = list;

            /*
             * Normal chat page:
             * automatically select first conversation.
             */
            if (this.conversations.length > 0) {
              this.selectConversation(
                this.conversations[0]
              );
            }
          }

          this.isLoadingConversations.set(false);

          this.cdr.detectChanges();
        },

        error: (error) => {
          console.error(
            'Error loading conversations:',
            error
          );

          this.isLoadingConversations.set(false);

          this.cdr.detectChanges();
        },
      });
  }

  // =========================================================
  // LOAD CONVERSATIONS ONLY
  // =========================================================

  private loadConversationsOnly(): void {
    this.conversationService
      .getConversations()
      .subscribe({
        next: (response: any) => {
          const list: ConversationDTO[] =
            response?.data ??
            response ??
            [];

          const active =
            this.selectedConversation();

          if (active) {
            const activeId =
              active.userId?.toLowerCase();

            const exists = list.some(
              (conversation) =>
                conversation.userId?.toLowerCase() ===
                activeId
            );

            this.conversations = exists
              ? list
              : [active, ...list];
          } else {
            this.conversations = list;
          }

          this.cdr.detectChanges();
        },

        error: (error) => {
          console.error(
            'Error background loading conversations:',
            error
          );
        },
      });
  }

  // =========================================================
  // SIGNALR EVENTS
  // =========================================================

  private registerSignalREvents(): void {
    // =========================================================
    // RECEIVE MESSAGE
    // =========================================================

    this.chatHub.onReceiveMessage(
      (message) => {
        const activeChat =
          this.selectedConversation();

        if (
          activeChat &&
          (
            message.senderId?.toLowerCase() ===
              activeChat.userId?.toLowerCase() ||
            message.senderId?.toLowerCase() ===
              this.currentUserId?.toLowerCase()
          )
        ) {
          this.messages.update(
            (messages) => {
              const exists = messages.some(
                (m) => m.id === message.id
              );

              if (exists) {
                return messages;
              }

              return [
                ...messages,
                message,
              ];
            }
          );

          this.scrollToBottom();

        // المحادثة مفتوحة قدام المستخدم دلوقتي — اعتبرها مقروءة على طول
        // عشان البادج في السايد بار ميعدّش رسالة هو شايفها
        if (
          message.senderId?.toLowerCase() !==
          this.currentUserId?.toLowerCase()
        ) {
          this.chatService
            .markMessagesAsRead(activeChat.userId)
            .subscribe({
              next: () => this.unreadChat.refresh(),
              error: () => {},
            });
        }

        }

        const isMine =
          message.senderId?.toLowerCase() ===
          this.currentUserId?.toLowerCase();

        const targetUserId = isMine
          ? activeChat?.userId
          : message.senderId;

        if (!targetUserId) {
          return;
        }

        const index =
          this.conversations.findIndex(
            (conversation) =>
              conversation.userId?.toLowerCase() ===
              targetUserId.toLowerCase()
          );

        if (index !== -1) {
          this.conversations[index] = {
            ...this.conversations[index],

            lastMessage:
              message.text ?? '',

            lastMessageAt:
              message.createdOn,
          };

          const [
            updatedConversation,
          ] =
            this.conversations.splice(
              index,
              1
            );

          this.conversations.unshift(
            updatedConversation
          );
        } else {
          this.loadConversationsOnly();
        }

        this.cdr.detectChanges();
      }
    );

    // =========================================================
    // CHAT LIST UPDATED
    // =========================================================

    this.chatHub.onChatListUpdated(
      () => {
        this.loadConversationsOnly();
      }
    );

    // =========================================================
    // MESSAGES READ
    // =========================================================

    this.chatHub.onMessagesRead(
      (conversationUserId) => {
        const activeChat =
          this.selectedConversation();

        if (!activeChat) {
          return;
        }

        const isMatch =
          activeChat.userId?.toLowerCase() ===
          conversationUserId?.toLowerCase();

        if (!isMatch) {
          return;
        }

        this.messages.update(
          (messages) =>
            messages.map(
              (message) => {
                if (
                  message.senderId?.toLowerCase() !==
                  this.currentUserId?.toLowerCase()
                ) {
                  return message;
                }

                return {
                  ...message,
                  isRead: true,
                };
              }
            )
        );

        this.cdr.detectChanges();
      }
    );

    // =========================================================
    // TYPING
    // =========================================================

    this.chatHub.onTyping(
      (senderId?: string) => {
        const activeChat =
          this.selectedConversation();

        if (
          !senderId ||
          (
            activeChat &&
            activeChat.userId?.toLowerCase() ===
              senderId?.toLowerCase()
          )
        ) {
          this.isTyping = true;

          this.cdr.detectChanges();
        }
      }
    );

    // =========================================================
    // STOP TYPING
    // =========================================================

    this.chatHub.onStopTyping(
      (senderId?: string) => {
        const activeChat =
          this.selectedConversation();

        if (
          !senderId ||
          (
            activeChat &&
            activeChat.userId?.toLowerCase() ===
              senderId?.toLowerCase()
          )
        ) {
          this.isTyping = false;

          this.cdr.detectChanges();
        }
      }
    );

    // =========================================================
    // USER ONLINE
    // =========================================================

    this.chatHub.onUserOnline(
      (userId) => {
        const activeChat =
          this.selectedConversation();

        if (
          activeChat &&
          activeChat.userId?.toLowerCase() ===
            userId?.toLowerCase()
        ) {
          this.isOnline = true;
        }

        this.conversations =
          this.conversations.map(
            (conversation) =>
              conversation.userId?.toLowerCase() ===
              userId?.toLowerCase()
                ? ({
                    ...conversation,
                    isOnline: true,
                  } as any)
                : conversation
          );

        this.cdr.detectChanges();
      }
    );

    // =========================================================
    // USER OFFLINE
    // =========================================================

    this.chatHub.onUserOffline(
      (userId) => {
        const activeChat =
          this.selectedConversation();

        if (
          activeChat &&
          activeChat.userId?.toLowerCase() ===
            userId?.toLowerCase()
        ) {
          this.isOnline = false;
        }

        this.conversations =
          this.conversations.map(
            (conversation) =>
              conversation.userId?.toLowerCase() ===
              userId?.toLowerCase()
                ? ({
                    ...conversation,
                    isOnline: false,
                  } as any)
                : conversation
          );

        this.cdr.detectChanges();
      }
    );

    // =========================================================
    // USER ONLINE STATUS
    // =========================================================

    this.chatHub.onUserOnlineStatus(
      (data) => {
        const userId = data.userId;
        const online = data.isOnline;

        const activeChat =
          this.selectedConversation();

        if (
          activeChat &&
          activeChat.userId?.toLowerCase() ===
            userId?.toLowerCase()
        ) {
          this.isOnline = online;
        }

        this.conversations =
          this.conversations.map(
            (conversation) =>
              conversation.userId?.toLowerCase() ===
              userId?.toLowerCase()
                ? ({
                    ...conversation,
                    isOnline: online,
                  } as any)
                : conversation
          );

        this.cdr.detectChanges();
      }
    );
  }

  // =========================================================
  // MESSAGE INPUT
  // =========================================================

  onMessageInput(
    text: string
  ): void {
    this.messageText.set(text);

    const activeChat =
      this.selectedConversation();

    if (!activeChat) {
      return;
    }

    if (this.isSignalRConnected) {
      this.chatHub.typing(
        activeChat.userId
      );
    }

    if (this.typingTimeout) {
      clearTimeout(
        this.typingTimeout
      );
    }

    this.typingTimeout =
      setTimeout(() => {
        this.stopTyping();
      }, 1000);
  }

  // =========================================================
  // STOP TYPING
  // =========================================================

  private stopTyping(): void {
    const activeChat =
      this.selectedConversation();

    if (!activeChat) {
      return;
    }

    if (this.isSignalRConnected) {
      this.chatHub.stopTyping(
        activeChat.userId
      );
    }

    if (this.typingTimeout) {
      clearTimeout(
        this.typingTimeout
      );

      this.typingTimeout =
        undefined;
    }

    this.isTyping = false;
  }

  // =========================================================
  // SELECT FILES
  // =========================================================

  onFilesSelected(
    event: Event
  ): void {
    const input =
      event.target as HTMLInputElement;

    if (
      !input.files ||
      input.files.length === 0
    ) {
      return;
    }

    const files =
      Array.from(input.files);

    for (const file of files) {
      if (
        file.size >
        this.maxFileSize
      ) {
        console.error(
          `File "${file.name}" exceeds the maximum size of 10 MB.`
        );

        continue;
      }

      if (
        !this.allowedFileTypes.includes(
          file.type
        )
      ) {
        console.error(
          `File type "${file.type}" is not allowed.`
        );

        continue;
      }

      const alreadySelected =
        this.selectedFiles.some(
          (selectedFile) =>
            selectedFile.name ===
              file.name &&
            selectedFile.size ===
              file.size &&
            selectedFile.lastModified ===
              file.lastModified
        );

      if (alreadySelected) {
        continue;
      }

      this.selectedFiles.push(
        file
      );
    }

    input.value = '';

    this.cdr.detectChanges();
  }

  // =========================================================
  // REMOVE SELECTED FILE
  // =========================================================

  removeSelectedFile(
    index: number
  ): void {
    if (
      index < 0 ||
      index >=
        this.selectedFiles.length
    ) {
      return;
    }

    this.selectedFiles.splice(
      index,
      1
    );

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
    const activeChat =
      this.selectedConversation();

    if (!activeChat) {
      return;
    }

    const text =
      this.messageText().trim();

    if (
      !text &&
      this.selectedFiles.length === 0
    ) {
      return;
    }

    this.stopTyping();

    const request: SendMessageDTO = {
      receiverId:
        activeChat.userId,

      text,
    };

    const filesToSend = [
      ...this.selectedFiles,
    ];

    this.chatService
      .sendMessage(
        request,
        filesToSend
      )
      .subscribe({
        next: (response) => {
          this.messageText.set('');

          this.clearSelectedFiles();

          const sentMessage =
            response?.data;

          // نضيفها على طول بدل ما نستنى رجوعها من SignalR
          if (sentMessage?.id) {
            this.messages.update((messages) =>
              messages.some((m) => m.id === sentMessage.id)
                ? messages
                : [...messages, sentMessage]
            );

            this.scrollToBottom();
          }

          const lastMessageText =
            sentMessage?.text ??
            (
              filesToSend.length > 0
                ? `📎 ${filesToSend.length} ملف`
                : text
            );

          const now =
            sentMessage?.createdOn ??
            new Date().toISOString();

          activeChat.lastMessage =
            lastMessageText;

          activeChat.lastMessageAt =
            now;

          activeChat.lastMessageFromMe =
            true;

          this.selectedConversation.set(
            {
              ...activeChat,
            }
          );

          this.conversations =
            this.conversations.map(
              (conversation) =>
                conversation.userId?.toLowerCase() ===
                activeChat.userId?.toLowerCase()
                  ? {
                      ...conversation,

                      lastMessage:
                        lastMessageText,

                      lastMessageAt:
                        now,

                      lastMessageFromMe:
                        true,
                    }
                  : conversation
            );

          this.cdr.detectChanges();
        },

        error: (error) => {
          console.error(
            'Send Message Error:',
            error
          );
        },
      });
  }

  // =========================================================
  // MESSAGE OWNER
  // =========================================================

  isMyMessage(
    message: ChatMessageResponse
  ): boolean {
    return (
      message.senderId?.toLowerCase() ===
      this.currentUserId?.toLowerCase()
    );
  }

  /** دمج الرسائل الجاية من الـ API مع اللي وصلت realtime، مرتبة بالوقت */
  private mergeMessages(
    currentMessages: ChatMessageResponse[],
    newMessages: ChatMessageResponse[]
  ): ChatMessageResponse[] {
    const map = new Map<string, ChatMessageResponse>();

    for (const message of currentMessages) {
      if (message?.id) {
        map.set(message.id, message);
      }
    }

    for (const message of newMessages) {
      if (message?.id) {
        map.set(message.id, message);
      }
    }

    return Array.from(map.values()).sort(
      (a, b) =>
        new Date(a.createdOn).getTime() -
        new Date(b.createdOn).getTime()
    );
  }

  // UI HELPERS
  // =========================================================

  /** فلترة قائمة المحادثات حسب نص البحث */
  filteredConversations(): ConversationDTO[] {
    const term = this.searchTerm().trim().toLowerCase();

    if (!term) {
      return this.conversations;
    }

    return this.conversations.filter(
      (conversation) =>
        conversation.name?.toLowerCase().includes(term) ||
        conversation.lastMessage?.toLowerCase().includes(term)
    );
  }

  /** أول حرفين من الاسم — بديل الصورة الرمزية */
  initials(name?: string): string {
    if (!name) {
      return '؟';
    }

    const parts = name.trim().split(/s+/).filter(Boolean);

    if (parts.length === 0) {
      return '؟';
    }

    if (parts.length === 1) {
      return parts[0].charAt(0).toUpperCase();
    }

    return (parts[0].charAt(0) + parts[1].charAt(0)).toUpperCase();
  }

  /** وقت مختصر لقائمة المحادثات: الآن / HH:mm / أمس / التاريخ */
  relativeTime(value: string | Date): string {
    const date = new Date(value);

    if (isNaN(date.getTime())) {
      return '';
    }

    const now = new Date();
    const diffMinutes = (now.getTime() - date.getTime()) / 60000;

    if (diffMinutes < 1) {
      return 'الآن';
    }

    if (this.isSameDay(date, now)) {
      return date.toLocaleTimeString('ar-EG', {
        hour: '2-digit',
        minute: '2-digit',
      });
    }

    const yesterday = new Date(now);
    yesterday.setDate(now.getDate() - 1);

    if (this.isSameDay(date, yesterday)) {
      return 'أمس';
    }

    return date.toLocaleDateString('ar-EG', {
      day: '2-digit',
      month: '2-digit',
    });
  }

  /** هل نعرض فاصل تاريخ قبل الرسالة رقم i؟ */
  showDateSeparator(index: number): boolean {
    const list = this.messages();

    if (index === 0) {
      return true;
    }

    const current = new Date(list[index].createdOn);
    const previous = new Date(list[index - 1].createdOn);

    if (isNaN(current.getTime()) || isNaN(previous.getTime())) {
      return false;
    }

    return !this.isSameDay(current, previous);
  }

  /** نص فاصل التاريخ: اليوم / أمس / التاريخ الكامل */
  dateLabel(value: string | Date): string {
    const date = new Date(value);

    if (isNaN(date.getTime())) {
      return '';
    }

    const now = new Date();

    if (this.isSameDay(date, now)) {
      return 'اليوم';
    }

    const yesterday = new Date(now);
    yesterday.setDate(now.getDate() - 1);

    if (this.isSameDay(date, yesterday)) {
      return 'أمس';
    }

    return date.toLocaleDateString('ar-EG', {
      weekday: 'long',
      day: 'numeric',
      month: 'long',
      year: 'numeric',
    });
  }

  /** أول رسالة في مجموعة رسائل متتالية لنفس المُرسِل */
  startsGroup(index: number): boolean {
    const list = this.messages();

    if (index === 0) {
      return true;
    }

    return (
      list[index].senderId?.toLowerCase() !==
      list[index - 1].senderId?.toLowerCase()
    );
  }

  isImage(attachment: { contentType?: string | null }): boolean {
    return !!attachment.contentType?.startsWith('image/');
  }

  fileIcon(contentType?: string | null): string {
    if (!contentType) {
      return '📎';
    }

    if (contentType === 'application/pdf') {
      return '📄';
    }

    if (contentType.includes('word')) {
      return '📝';
    }

    if (contentType.includes('excel') || contentType.includes('spreadsheet')) {
      return '📊';
    }

    if (contentType.startsWith('image/')) {
      return '🖼️';
    }

    return '📎';
  }

  /** الزرار يشتغل لو فيه نص أو ملفات */
  canSend(): boolean {
    return (
      !!this.messageText().trim() || this.selectedFiles.length > 0
    );
  }

  /** Enter يبعت، Shift+Enter سطر جديد */
  onEnter(event: Event): void {
    const keyboardEvent = event as KeyboardEvent;

    if (keyboardEvent.shiftKey) {
      return;
    }

    keyboardEvent.preventDefault();

    this.sendMessage();
  }

  /** رجوع لقائمة المحادثات على الموبايل */
  closeConversation(): void {
    this.selectedConversation.set(undefined);
    this.messages.set([]);
    this.cdr.detectChanges();
  }

  private isSameDay(a: Date, b: Date): boolean {
    return (
      a.getFullYear() === b.getFullYear() &&
      a.getMonth() === b.getMonth() &&
      a.getDate() === b.getDate()
    );
  }

  /** تمرير لآخر رسالة */
  private scrollToBottom(): void {
    queueMicrotask(() => {
      const element = this.messagesContainer?.nativeElement;

      if (element) {
        element.scrollTop = element.scrollHeight;
      }
    });
  }

}