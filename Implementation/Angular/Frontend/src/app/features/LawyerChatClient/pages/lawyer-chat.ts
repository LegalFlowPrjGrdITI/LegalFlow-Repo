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

import { ChatHubService } from '../../client/services/chat-hub';
import { JwtService } from '../../auth/services/Decode.service';

import { ChatMessageResponse } from '../../client/models/chat-message-response';
import { SendMessageDTO } from '../models/send-message-dto';
import { ConversationDTO } from '../models/conversation-dto';
import { Lawyerchatservice } from '../services/lawyerchatservice';
import { UnreadChatStore } from '../../client/services/unread-chat.store';

@Component({
  selector: 'app-lawyer-chat',
  standalone: true,
  imports: [CommonModule, DatePipe, FormsModule],
  templateUrl: './lawyer-chat.html',
  styleUrl: './lawyer-chat.css',
})
export class LawyerChat implements OnInit, OnDestroy {
  // =========================================================
  // SERVICES
  // =========================================================

  readonly chatHub = inject(ChatHubService);
  readonly chatService = inject(Lawyerchatservice);
  readonly jwtService = inject(JwtService);
  readonly unreadChat = inject(UnreadChatStore);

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
  readonly selectedConversation =
    signal<ConversationDTO | undefined>(undefined);

  readonly isLoadingConversations = signal<boolean>(false);
  readonly isLoadingMessages = signal<boolean>(false);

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
    'text/plain',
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

    // =======================================================
    // Start SignalR
    // =======================================================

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

    // =======================================================
    // Load conversations
    // =======================================================

    this.route.queryParams.subscribe((params) => {
      const clientId = params['userId'] || params['clientId'];

      if (clientId) {
        this.loadConversationsWithSelection(clientId);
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

    // الاتصال مشترك مع بادج الرسائل في السايد بار، فمبنقفلوش —
    // بنبطّل متابعة الطرف التاني بس
    const active = this.selectedConversation();

    if (active && this.isSignalRConnected) {
      this.chatHub.unwatchUser(active.userId);
    }
  }

  // =========================================================
  // SELECT CONVERSATION
  // =========================================================

  selectConversation(conversation: ConversationDTO): void {
    if (!conversation) {
      return;
    }

    this.stopTyping();

    this.isTyping = false;

    this.clearSelectedFiles();

    this.selectedConversation.set(conversation);

    this.loadMessages(conversation.userId);

    this.isOnline = false;

    if (this.isSignalRConnected) {
      this.chatHub.isUserOnline(conversation.userId);
      this.chatHub.watchUser(conversation.userId);
    }

    const previousUnread = conversation.unreadCount ?? 0;

    this.chatService.markMessagesAsRead(conversation.userId).subscribe({
      next: () => {
        this.unreadChat.decrement(previousUnread);

        conversation.unreadCount = 0;

        this.conversations = this.conversations.map((c) =>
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

  private loadMessages(receiverId: string): void {
    this.isLoadingMessages.set(true);

    /*
     * Don't immediately destroy messages here.
     *
     * A SignalR message could arrive while the HTTP request
     * is still loading.
     *
     * The API result will be merged with the current messages
     * instead of replacing them.
     */

    this.chatService.getMessages(receiverId).subscribe({
      next: (response: any) => {
        const dataList =
          this.extractArray(response) as ChatMessageResponse[];

        const currentMessages = this.messages();

        const mergedMessages =
          this.mergeMessages(
            currentMessages,
            dataList
          );

        this.messages.set(mergedMessages);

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

    this.chatService.getConversations().subscribe({
      next: (response: any) => {
        const list =
          this.extractArray(response) as ConversationDTO[];

        this.conversations = list;

        this.isLoadingConversations.set(false);

        if (
          this.conversations.length > 0 &&
          !this.selectedConversation()
        ) {
          this.selectConversation(
            this.conversations[0]
          );
        }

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
  // LOAD CONVERSATIONS WITH SELECTION
  // =========================================================

  private loadConversationsWithSelection(
    targetUserId: string
  ): void {
    this.isLoadingConversations.set(true);

    this.chatService.getConversations().subscribe({
      next: (response: any) => {
        const list =
          this.extractArray(response) as ConversationDTO[];

        this.conversations = list;

        this.isLoadingConversations.set(false);

        const target =
          this.conversations.find(
            (c) =>
              c.userId?.toLowerCase() ===
              targetUserId.toLowerCase()
          );

        if (target) {
          this.selectConversation(target);
        } else if (this.conversations.length > 0) {
          this.selectConversation(
            this.conversations[0]
          );
        }

        this.cdr.detectChanges();
      },

      error: (error) => {
        console.error(
          'Error loading conversations with selection:',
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
    this.chatService.getConversations().subscribe({
      next: (response: any) => {
        const list =
          this.extractArray(response) as ConversationDTO[];

        const active =
          this.selectedConversation();

        if (active) {
          const exists = list.some(
            (c) =>
              c.userId?.toLowerCase() ===
              active.userId?.toLowerCase()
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
    this.chatHub.onReceiveMessage((message) => {
      const activeChat =
        this.selectedConversation();

      // =====================================================
      // Add message to active conversation
      // =====================================================

      if (
        activeChat &&
        (
          message.senderId?.toLowerCase() ===
            activeChat.userId?.toLowerCase() ||
          message.senderId?.toLowerCase() ===
            this.currentUserId?.toLowerCase()
        )
      ) {
        this.messages.update((messages) => {
          const exists = messages.some(
            (m) => m.id === message.id
          );

          if (exists) {
            return messages;
          }

          return [...messages, message];
        });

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

      // =====================================================
      // Update conversation list
      // =====================================================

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
          (c) =>
            c.userId?.toLowerCase() ===
            targetUserId.toLowerCase()
        );

      if (index !== -1) {
        const existing =
          this.conversations[index];

        this.conversations[index] = {
          ...existing,

          lastMessage:
            message.text ??
            (message.attachments?.length
              ? '📎 ملف مرفق'
              : ''),

          lastMessageAt:
            message.createdOn,
        };

        const [updatedConversation] =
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
    });

    // =====================================================
    // CHAT LIST UPDATED
    // =====================================================

    this.chatHub.onChatListUpdated(() => {
      this.loadConversationsOnly();
    });

    // =====================================================
    // MESSAGES READ
    // =====================================================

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

        this.messages.update((messages) =>
          messages.map((message) => {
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
          })
        );

        this.cdr.detectChanges();
      }
    );

    // =====================================================
    // TYPING
    // =====================================================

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

    // =====================================================
    // STOP TYPING
    // =====================================================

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

    // =====================================================
    // USER ONLINE
    // =====================================================

    this.chatHub.onUserOnline((userId) => {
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
    });

    // =====================================================
    // USER OFFLINE
    // =====================================================

    this.chatHub.onUserOffline((userId) => {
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
    });

    // =====================================================
    // USER ONLINE STATUS
    // =====================================================

    this.chatHub.onUserOnlineStatus((data) => {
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
    });
  }

  // =========================================================
  // MESSAGE INPUT
  // =========================================================

  onMessageInput(text: string): void {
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
      clearTimeout(this.typingTimeout);

      this.typingTimeout = undefined;
    }

    this.isTyping = false;
  }

  // =========================================================
  // SELECT FILES
  // =========================================================

  onFilesSelected(event: Event): void {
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
      if (file.size > this.maxFileSize) {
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

      this.selectedFiles.push(file);
    }

    input.value = '';

    this.cdr.detectChanges();
  }

  // =========================================================
  // REMOVE SELECTED FILE
  // =========================================================

  removeSelectedFile(index: number): void {
    if (
      index < 0 ||
      index >= this.selectedFiles.length
    ) {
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

    const filesToSend =
      [...this.selectedFiles];

    this.chatService
      .sendMessage(
        request,
        filesToSend
      )
      .subscribe({
        next: (response: any) => {
          this.messageText.set('');

          this.clearSelectedFiles();

          const sentMessage =
            response?.data;

          // =================================================
          // Add returned message immediately
          // =================================================

          if (
            sentMessage &&
            sentMessage.id
          ) {
            this.messages.update(
              (messages) => {
                const exists =
                  messages.some(
                    (message) =>
                      message.id ===
                      sentMessage.id
                  );

                if (exists) {
                  return messages;
                }

                return [
                  ...messages,
                  sentMessage,
                ];
              }
            );

            this.scrollToBottom();
          }

          // =================================================
          // Update conversation preview
          // =================================================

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

          this.selectedConversation.set({
            ...activeChat,
          });

          this.conversations =
            this.conversations.map(
              (conversation) =>
                conversation.userId ===
                activeChat.userId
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

  // =========================================================
  // MERGE MESSAGES
  // =========================================================

  private mergeMessages(
    currentMessages: ChatMessageResponse[],
    newMessages: ChatMessageResponse[]
  ): ChatMessageResponse[] {
    const map =
      new Map<
        string,
        ChatMessageResponse
      >();

    for (const message of currentMessages) {
      if (message?.id) {
        map.set(
          message.id,
          message
        );
      }
    }

    for (const message of newMessages) {
      if (message?.id) {
        map.set(
          message.id,
          message
        );
      }
    }

    return Array.from(
      map.values()
    ).sort((a, b) => {
      const dateA =
        new Date(
          a.createdOn
        ).getTime();

      const dateB =
        new Date(
          b.createdOn
        ).getTime();

      return dateA - dateB;
    });
  }

  // =========================================================
  // HELPERS
  // =========================================================

  private extractArray(
    response: any
  ): any[] {
    if (!response) {
      return [];
    }

    if (Array.isArray(response)) {
      return response;
    }

    if (
      Array.isArray(
        response.data
      )
    ) {
      return response.data;
    }

    if (
      Array.isArray(
        response.data?.items
      )
    ) {
      return response.data.items;
    }

    if (
      Array.isArray(
        response.items
      )
    ) {
      return response.items;
    }

    return [];
  }

  // =========================================================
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