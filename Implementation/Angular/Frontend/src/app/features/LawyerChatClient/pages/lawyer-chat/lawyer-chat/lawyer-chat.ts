import { CommonModule, DatePipe } from '@angular/common';
import {
  Component,
  inject,
  OnDestroy,
  OnInit,
  signal,
  ChangeDetectorRef,
} from '@angular/core';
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
  imports: [
    DatePipe,
    CommonModule,
    FormsModule,
    EmptyStateComponent,
  ],
  templateUrl: './lawyer-chat.html',
  styleUrl: './lawyer-chat.css',
})
export class LawyerChat implements OnInit, OnDestroy {

  // =========================================================
  // SIGNALS
  // =========================================================

  readonly messages = signal<ChatMessageResponse[]>([]);
  readonly conversations = signal<ConversationDTO[]>([]);
  readonly messageText = signal('');

  // =========================================================
  // FILES
  // =========================================================

  /**
   * الملفات التي اختارها المحامي ولم يتم إرسالها بعد
   */
  selectedFiles: File[] = [];

  /**
   * أقصى عدد ملفات في الرسالة الواحدة
   */
  readonly maxFilesPerMessage = 5;

  /**
   * أقصى حجم للملف الواحد
   *
   * عدله لو الـBackend عندك له limit مختلف.
   */
  readonly maxFileSize = 20 * 1024 * 1024;

  /**
   * أنواع الملفات المسموح بها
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

    'text/plain',
  ];

  // =========================================================
  // SERVICES
  // =========================================================

  readonly chatHub = inject(ChatHubService);
  readonly jwtService = inject(JwtService);
  readonly chatService = inject(Lawyerchatservice);

  private readonly cdr = inject(ChangeDetectorRef);

  // =========================================================
  // CURRENT USER
  // =========================================================

  currentUserId = this.jwtService.getUserId()!;

  // =========================================================
  // SELECTED CONVERSATION
  // =========================================================

  selectedConversation?: ConversationDTO;

  // =========================================================
  // ONLINE / OFFLINE
  // =========================================================

  /**
   * حالة المستخدم الموجود في المحادثة الحالية
   */
  isOnline = false;

  // =========================================================
  // TYPING
  // =========================================================

  /**
   * هل الطرف الآخر يكتب الآن؟
   */
  isTyping = false;

  /**
   * هل أنا حاليًا في حالة Typing؟
   */
  private isCurrentlyTyping = false;

  /**
   * Timer لإرسال StopTyping
   */
  private typingTimeout: ReturnType<typeof setTimeout> | null = null;

  // =========================================================
  // INIT
  // =========================================================

  async ngOnInit(): Promise<void> {

    this.currentUserId = this.jwtService.getUserId()!;

    // Start SignalR
    await this.chatHub.startConnection();

    // Register Events
    this.registerSignalREvents();

    // Load conversations
    this.loadConversations();
  }

  // =========================================================
  // DESTROY
  // =========================================================

  ngOnDestroy(): void {

    // Stop typing
    this.stopTyping();

    // Clear selected files
    this.selectedFiles = [];

    // Stop watching selected user
    if (this.selectedConversation) {

      this.chatHub.unwatchUser(
        this.selectedConversation.userId
      );
    }

    // Stop SignalR
    this.chatHub.stopConnection();
  }

  // =========================================================
  // SELECT CONVERSATION
  // =========================================================

  selectConversation(
    conversation: ConversationDTO
  ): void {

    console.log(
      'Select Conversation:',
      conversation
    );

    // Stop Typing from previous conversation
    this.stopTyping();

    // Clear selected files when changing conversation
    this.selectedFiles = [];

    // Unwatch previous user
    if (
      this.selectedConversation &&
      this.selectedConversation.userId !==
        conversation.userId
    ) {

      this.chatHub.unwatchUser(
        this.selectedConversation.userId
      );
    }

    // Select new conversation
    this.selectedConversation = conversation;

    // Reset states
    this.isOnline = false;
    this.isTyping = false;

    // Watch selected user
    this.chatHub
      .watchUser(conversation.userId)
      ?.catch((error) => {

        console.error(
          'Watch User Error:',
          error
        );

      });

    // Check current online status
    this.checkUserOnlineStatus(
      conversation.userId
    );

    // Load messages
    this.loadMessages(
      conversation.userId
    );

    // Mark messages as read
    this.chatService
      .markMessagesAsRead(
        conversation.userId
      )
      .subscribe({

        next: () => {

          conversation.unreadCount = 0;

          this.conversations.update(
            (conversations) =>
              conversations.map(
                (c) =>
                  c.userId ===
                  conversation.userId
                    ? {
                        ...c,
                        unreadCount: 0,
                      }
                    : c
              )
          );

          this.cdr.detectChanges();
        },

        error: (err) =>
          console.error(
            'Mark as read error:',
            err
          ),
      });
  }

  // =========================================================
  // CHECK USER ONLINE
  // =========================================================

  private checkUserOnlineStatus(
    userId: string
  ): void {

    this.isOnline = false;

    this.chatHub
      .isUserOnline(userId)
      ?.catch((error) => {

        console.error(
          'Check Online Status Error:',
          error
        );

        this.isOnline = false;

        this.updateConversationOnlineStatus(
          userId,
          false
        );
      });
  }

  // =========================================================
  // UPDATE CONVERSATION ONLINE STATUS
  // =========================================================

  private updateConversationOnlineStatus(
    userId: string,
    online: boolean
  ): void {

    this.conversations.update(
      (conversations) =>
        conversations.map(
          (conversation) =>
            conversation.userId.toLowerCase() ===
            userId.toLowerCase()
              ? ({
                  ...conversation,
                  isOnline: online,
                } as ConversationDTO)
              : conversation
        )
    );

    this.cdr.detectChanges();
  }

  // =========================================================
  // SIGNALR EVENTS
  // =========================================================

  private registerSignalREvents(): void {

    // =======================================================
    // RECEIVE MESSAGE
    // =======================================================

    this.chatHub.onReceiveMessage(
      (message) => {

        const active =
          this.selectedConversation;

        if (
          active &&
          (
            message.senderId ===
              active.userId ||
            message.senderId ===
              this.currentUserId
          )
        ) {

          this.messages.update(
            (messages) => {

              const exists =
                messages.some(
                  (m) =>
                    m.id === message.id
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

          this.cdr.detectChanges();
        }

        // Update conversation list
        const isMyMessage =
          message.senderId ===
          this.currentUserId;

        const targetUserId =
          isMyMessage
            ? active?.userId
            : message.senderId;

        if (!targetUserId) {
          return;
        }

        this.conversations.update(
          (conversations) => {

            const convIndex =
              conversations.findIndex(
                (c) =>
                  c.userId ===
                  targetUserId
              );

            if (convIndex === -1) {
              return conversations;
            }

            const updated = [
              ...conversations,
            ];

            updated[convIndex] = {
              ...updated[convIndex],

              /**
               * لو الرسالة مفيهاش Text
               * نعرض أيقونة ملف بدل ما تظهر فاضية.
               */
              lastMessage:
                message.text?.trim()
                  ? message.text
                  : '📎 ملف',

              lastMessageAt:
                message.createdOn,
            };

            const [
              updatedConversation,
            ] = updated.splice(
              convIndex,
              1
            );

            updated.unshift(
              updatedConversation
            );

            return updated;
          }
        );

        this.cdr.detectChanges();
      }
    );

    // =======================================================
    // CHAT LIST UPDATED
    // =======================================================

    this.chatHub.onChatListUpdated(
      () => {

        console.log(
          'ChatListUpdated'
        );

        this.loadConversations();
      }
    );

    // =======================================================
    // MESSAGES READ
    // =======================================================

    this.chatHub.onMessagesRead(
      (conversationUserId) => {

        console.log(
          '🔥 MessagesRead Raw Event Received:',
          conversationUserId
        );

        if (
          !this.selectedConversation
        ) {

          console.warn(
            '⚠️ No active conversation selected.'
          );

          return;
        }

        const isMatch =
          this.selectedConversation.userId
            .toLowerCase() ===
          conversationUserId.toLowerCase();

        if (!isMatch) {
          return;
        }

        this.messages.update(
          (messages) =>
            messages.map(
              (message) => {

                if (
                  message.senderId !==
                  this.currentUserId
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

    // =======================================================
    // USER ONLINE
    // =======================================================

    this.chatHub.onUserOnline(
      (userId) => {

        console.log(
          '🟢 User Online:',
          userId
        );

        this.updateConversationOnlineStatus(
          userId,
          true
        );

        const active =
          this.selectedConversation;

        if (
          active &&
          active.userId.toLowerCase() ===
            userId.toLowerCase()
        ) {

          this.isOnline = true;

          this.cdr.detectChanges();
        }
      }
    );

    // =======================================================
    // USER OFFLINE
    // =======================================================

    this.chatHub.onUserOffline(
      (userId) => {

        console.log(
          '🔴 User Offline:',
          userId
        );

        this.updateConversationOnlineStatus(
          userId,
          false
        );

        const active =
          this.selectedConversation;

        if (
          active &&
          active.userId.toLowerCase() ===
            userId.toLowerCase()
        ) {

          this.isOnline = false;

          this.cdr.detectChanges();
        }
      }
    );

    // =======================================================
    // INITIAL ONLINE STATUS
    // =======================================================

    this.chatHub.onUserOnlineStatus(
      (data) => {

        console.log(
          '📡 User Online Status:',
          data
        );

        if (
          !data ||
          !data.userId
        ) {

          return;
        }

        this.updateConversationOnlineStatus(
          data.userId,
          data.isOnline
        );

        const active =
          this.selectedConversation;

        if (
          active &&
          active.userId.toLowerCase() ===
            data.userId.toLowerCase()
        ) {

          this.isOnline =
            data.isOnline;

          this.cdr.detectChanges();
        }
      }
    );

    // =======================================================
    // USER TYPING
    // =======================================================

    this.chatHub.onTyping(
      () => {

        if (
          !this.selectedConversation
        ) {

          return;
        }

        console.log(
          '⌨️ User is typing...'
        );

        this.isTyping = true;

        this.cdr.detectChanges();
      }
    );

    // =======================================================
    // USER STOPPED TYPING
    // =======================================================

    this.chatHub.onStopTyping(
      () => {

        console.log(
          '🛑 User stopped typing'
        );

        this.isTyping = false;

        this.cdr.detectChanges();
      }
    );
  }

  // =========================================================
  // LOAD MESSAGES
  // =========================================================

  loadMessages(
    receiverId: string
  ): void {

    this.chatService
      .getMessages(receiverId)
      .subscribe({

        next: (response) => {

          this.messages.set(
            response.data
          );

          this.cdr.detectChanges();
        },

        error: (err) =>
          console.error(err),
      });
  }

  // =========================================================
  // LOAD CONVERSATIONS
  // =========================================================

  loadConversations(): void {

    this.chatService
      .getConversations()
      .subscribe({

        next: (response) => {

          console.log(
            'Conversations:',
            response.data
          );

          this.conversations.set(
            response.data
          );

          // Load Online Status
          this.loadConversationsOnlineStatus();

          // Select First Conversation
          if (
            response.data.length > 0 &&
            !this.selectedConversation
          ) {

            setTimeout(() => {

              this.selectConversation(
                response.data[0]
              );

            }, 0);
          }

          this.cdr.detectChanges();
        },

        error: (err) =>
          console.error(err),
      });
  }

  // =========================================================
  // LOAD ONLINE STATUS FOR CONVERSATIONS
  // =========================================================

  private loadConversationsOnlineStatus(): void {

    for (
      const conversation of
      this.conversations()
    ) {

      this.chatHub
        .isUserOnline(
          conversation.userId
        )
        ?.catch(() => {

          this.updateConversationOnlineStatus(
            conversation.userId,
            false
          );
        });
    }
  }

  // =========================================================
  // MESSAGE INPUT
  // =========================================================

  onMessageInput(
    value: string
  ): void {

    this.messageText.set(
      value
    );

    const active =
      this.selectedConversation;

    if (!active) {
      return;
    }

    // Start Typing
    if (
      value.trim().length > 0 &&
      !this.isCurrentlyTyping
    ) {

      this.isCurrentlyTyping =
        true;

      this.chatHub
        .typing(active.userId)
        ?.catch((error) => {

          console.error(
            'Typing Error:',
            error
          );
        });
    }

    // Reset timeout
    if (this.typingTimeout) {

      clearTimeout(
        this.typingTimeout
      );
    }

    // Stop Typing after 1 second
    if (
      value.trim().length > 0
    ) {

      this.typingTimeout =
        setTimeout(() => {

          this.stopTyping();

        }, 1000);

    } else {

      this.stopTyping();
    }
  }

  // =========================================================
  // STOP TYPING
  // =========================================================

  private stopTyping(): void {

    if (this.typingTimeout) {

      clearTimeout(
        this.typingTimeout
      );

      this.typingTimeout = null;
    }

    if (
      !this.isCurrentlyTyping
    ) {

      return;
    }

    this.isCurrentlyTyping =
      false;

    const active =
      this.selectedConversation;

    if (!active) {
      return;
    }

    this.chatHub
      .stopTyping(active.userId)
      ?.catch((error) => {

        console.error(
          'Stop Typing Error:',
          error
        );
      });
  }

  // =========================================================
  // FILE SELECTION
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

    const files = Array.from(
      input.files
    );

    for (const file of files) {

      // Maximum number of files
      if (
        this.selectedFiles.length >=
        this.maxFilesPerMessage
      ) {

        console.warn(
          `Maximum ${this.maxFilesPerMessage} files are allowed.`
        );

        break;
      }

      // Prevent duplicate files
      const alreadyExists =
        this.selectedFiles.some(
          (selectedFile) =>
            selectedFile.name ===
              file.name &&
            selectedFile.size ===
              file.size &&
            selectedFile.lastModified ===
              file.lastModified
        );

      if (alreadyExists) {
        continue;
      }

      // Validate file size
      if (
        file.size >
        this.maxFileSize
      ) {

        console.error(
          `File "${file.name}" exceeds the maximum allowed size.`
        );

        continue;
      }

      // Validate content type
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

      this.selectedFiles.push(
        file
      );
    }

    /**
     * Reset input so the same file
     * can be selected again later.
     */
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

    if (
      !this.selectedConversation
    ) {

      return;
    }

    // Stop typing immediately
    this.stopTyping();

    const text =
      this.messageText().trim();

    /**
     * Don't send empty message
     * without files.
     */
    if (
      !text &&
      this.selectedFiles.length === 0
    ) {

      return;
    }

    const request: SendMessageDTO = {

      receiverId:
        this.selectedConversation
          .userId,

      text,
    };

    /**
     * Copy files before calling service.
     * This prevents any unexpected changes
     * while the request is being processed.
     */
    const files = [
      ...this.selectedFiles,
    ];

    this.chatService
      .sendMessage(
        request,
        files
      )
      .subscribe({

        next: () => {

          // Clear text
          this.messageText.set('');

          // Clear selected files
          this.clearSelectedFiles();

          if (
            this.selectedConversation
          ) {

            /**
             * Update last message.
             *
             * If the message has no text,
             * show "📎 ملف".
             */
            const lastMessage =
              text ||
              '📎 ملف';

            const lastMessageAt =
              new Date().toISOString();

            this.selectedConversation =
              {
                ...this.selectedConversation,
                lastMessage,
                lastMessageAt,
              };

            // Keep conversation list in sync
            this.conversations.update(
              (conversations) =>
                conversations.map(
                  (conversation) =>
                    conversation.userId ===
                    this.selectedConversation!
                      .userId
                      ? {
                          ...conversation,
                          lastMessage,
                          lastMessageAt,
                        }
                      : conversation
                )
            );
          }

          this.cdr.detectChanges();
        },

        error: (err) => {

          console.error(
            'Send Message Error',
            err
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
      message.senderId ===
      this.currentUserId
    );
  }
}