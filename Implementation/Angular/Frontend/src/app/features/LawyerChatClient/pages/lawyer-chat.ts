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

import { NgIcon, provideIcons } from '@ng-icons/core';
import {
  lucideSearch,
  lucideSend,
  lucideCheck,
  lucideCheckCheck,
  lucideUser
} from '@ng-icons/lucide';

import { EmptyStateComponent } from '../../../shared/ui/empty-state/empty-state';
import { JwtService } from '../../auth/services/Decode.service';
import { ChatMessageResponse } from '../../client/models/chat-message-response';
import { ChatHubService } from '../../client/services/chat-hub';
import { ConversationDTO } from '../models/conversation-dto';
import { SendMessageDTO } from '../models/send-message-dto';
import { Lawyerchatservice } from '../services/lawyerchatservice';

@Component({
  selector: 'app-lawyer-chat',
  standalone: true,
  imports: [
    DatePipe,
    CommonModule,
    FormsModule,
    NgIcon,
    EmptyStateComponent,
  ],
  providers: [
    provideIcons({
      lucideSearch,
      lucideSend,
      lucideCheck,
      lucideCheckCheck,
      lucideUser
    })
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
  readonly searchTerm = signal('');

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

  isOnline = false;

  // =========================================================
  // TYPING
  // =========================================================

  isTyping = false;
  private isCurrentlyTyping = false;
  private typingTimeout: ReturnType<typeof setTimeout> | null = null;

  // =========================================================
  // FILTERED CONVERSATIONS
  // =========================================================

  get filteredConversations(): ConversationDTO[] {
    const term = this.searchTerm().trim().toLowerCase();
    if (!term) return this.conversations();
    return this.conversations().filter(c => 
      c.name.toLowerCase().includes(term)
    );
  }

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

    // Stop watching selected user
    if (this.selectedConversation) {
      this.chatHub.unwatchUser(this.selectedConversation.userId);
    }

    // Stop SignalR
    this.chatHub.stopConnection();
  }

  // =========================================================
  // SELECT CONVERSATION
  // =========================================================

  selectConversation(conversation: ConversationDTO): void {
    console.log('Select Conversation:', conversation);

    // Stop Typing from previous conversation
    this.stopTyping();

    // Unwatch previous user
    if (
      this.selectedConversation &&
      this.selectedConversation.userId !== conversation.userId
    ) {
      this.chatHub.unwatchUser(this.selectedConversation.userId);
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
        console.error('Watch User Error:', error);
      });

    // Check current online status
    this.checkUserOnlineStatus(conversation.userId);

    // Load messages
    this.loadMessages(conversation.userId);

    // Mark messages as read
    this.chatService.markMessagesAsRead(conversation.userId).subscribe({
      next: () => {
        conversation.unreadCount = 0;

        this.conversations.update((conversations) =>
          conversations.map((c) =>
            c.userId === conversation.userId
              ? { ...c, unreadCount: 0 }
              : c
          )
        );

        this.cdr.detectChanges();
      },
      error: (err) => console.error('Mark as read error:', err),
    });
  }

  // =========================================================
  // CHECK USER ONLINE
  // =========================================================

  private checkUserOnlineStatus(userId: string): void {
    this.isOnline = false;

    this.chatHub.isUserOnline(userId)?.catch((error) => {
      console.error('Check Online Status Error:', error);
      this.isOnline = false;
      this.updateConversationOnlineStatus(userId, false);
    });
  }

  // =========================================================
  // UPDATE CONVERSATION ONLINE STATUS
  // =========================================================

  private updateConversationOnlineStatus(
    userId: string,
    online: boolean
  ): void {
    this.conversations.update((conversations) =>
      conversations.map((conversation) =>
        conversation.userId.toLowerCase() === userId.toLowerCase()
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

    // RECEIVE MESSAGE
    this.chatHub.onReceiveMessage((message) => {
      const active = this.selectedConversation;

      if (
        active &&
        (message.senderId === active.userId ||
          message.senderId === this.currentUserId)
      ) {
        this.messages.update((messages) => {
          const exists = messages.some((m) => m.id === message.id);
          if (exists) return messages;
          return [...messages, message];
        });

        this.cdr.detectChanges();
      }

      // Update conversation list
      const isMyMessage = message.senderId === this.currentUserId;
      const targetUserId = isMyMessage ? active?.userId : message.senderId;

      if (!targetUserId) return;

      this.conversations.update((conversations) => {
        const convIndex = conversations.findIndex(
          (c) => c.userId === targetUserId
        );

        if (convIndex === -1) return conversations;

        const updated = [...conversations];
        updated[convIndex] = {
          ...updated[convIndex],
          lastMessage: message.text ?? '',
          lastMessageAt: message.createdOn,
        };

        const [updatedConversation] = updated.splice(convIndex, 1);
        updated.unshift(updatedConversation);

        return updated;
      });

      this.cdr.detectChanges();
    });

    // CHAT LIST UPDATED
    this.chatHub.onChatListUpdated(() => {
      console.log('ChatListUpdated');
      this.loadConversations();
    });

    // MESSAGES READ
    this.chatHub.onMessagesRead((conversationUserId) => {
      if (!this.selectedConversation) return;

      const isMatch =
        this.selectedConversation.userId.toLowerCase() ===
        conversationUserId.toLowerCase();

      if (!isMatch) return;

      this.messages.update((messages) =>
        messages.map((message) => {
          if (message.senderId !== this.currentUserId) {
            return message;
          }
          return {
            ...message,
            isRead: true,
          };
        })
      );

      this.cdr.detectChanges();
    });

    // USER ONLINE
    this.chatHub.onUserOnline((userId) => {
      this.updateConversationOnlineStatus(userId, true);

      const active = this.selectedConversation;
      if (active && active.userId.toLowerCase() === userId.toLowerCase()) {
        this.isOnline = true;
        this.cdr.detectChanges();
      }
    });

    // USER OFFLINE
    this.chatHub.onUserOffline((userId) => {
      this.updateConversationOnlineStatus(userId, false);

      const active = this.selectedConversation;
      if (active && active.userId.toLowerCase() === userId.toLowerCase()) {
        this.isOnline = false;
        this.cdr.detectChanges();
      }
    });

    // INITIAL ONLINE STATUS
    this.chatHub.onUserOnlineStatus((data) => {
      if (!data || !data.userId) return;

      this.updateConversationOnlineStatus(data.userId, data.isOnline);

      const active = this.selectedConversation;
      if (active && active.userId.toLowerCase() === data.userId.toLowerCase()) {
        this.isOnline = data.isOnline;
        this.cdr.detectChanges();
      }
    });

    // USER TYPING
    this.chatHub.onTyping(() => {
      if (!this.selectedConversation) return;
      this.isTyping = true;
      this.cdr.detectChanges();
    });

    // USER STOPPED TYPING
    this.chatHub.onStopTyping(() => {
      this.isTyping = false;
      this.cdr.detectChanges();
    });
  }

  // =========================================================
  // LOAD MESSAGES
  // =========================================================

  loadMessages(receiverId: string): void {
    this.chatService.getMessages(receiverId).subscribe({
      next: (response) => {
        this.messages.set(response.data);
        this.cdr.detectChanges();
      },
      error: (err) => console.error(err),
    });
  }

  // =========================================================
  // LOAD CONVERSATIONS
  // =========================================================

  loadConversations(): void {
    this.chatService.getConversations().subscribe({
      next: (response) => {
        this.conversations.set(response.data);

        // Load Online Status for each user in background
        this.loadConversationsOnlineStatus();

        // Select First Conversation
        if (response.data.length > 0 && !this.selectedConversation) {
          setTimeout(() => {
            this.selectConversation(response.data[0]);
          }, 0);
        }

        this.cdr.detectChanges();
      },
      error: (err) => console.error(err),
    });
  }

  // =========================================================
  // LOAD ONLINE STATUS FOR CONVERSATIONS
  // =========================================================

  private loadConversationsOnlineStatus(): void {
    for (const conversation of this.conversations()) {
      this.chatHub.isUserOnline(conversation.userId)?.catch(() => {
        this.updateConversationOnlineStatus(conversation.userId, false);
      });
    }
  }

  // =========================================================
  // MESSAGE INPUT
  // =========================================================

  onMessageInput(value: string): void {
    this.messageText.set(value);

    const active = this.selectedConversation;
    if (!active) return;

    // Start Typing
    if (value.trim().length > 0 && !this.isCurrentlyTyping) {
      this.isCurrentlyTyping = true;
      this.chatHub.typing(active.userId)?.catch((error) => {
        console.error('Typing Error:', error);
      });
    }

    // Reset timeout
    if (this.typingTimeout) {
      clearTimeout(this.typingTimeout);
    }

    // Stop Typing after 1 second
    if (value.trim().length > 0) {
      this.typingTimeout = setTimeout(() => {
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
      clearTimeout(this.typingTimeout);
      this.typingTimeout = null;
    }

    if (!this.isCurrentlyTyping) return;

    this.isCurrentlyTyping = false;

    const active = this.selectedConversation;
    if (!active) return;

    this.chatHub.stopTyping(active.userId)?.catch((error) => {
      console.error('Stop Typing Error:', error);
    });
  }

  // =========================================================
  // SEND MESSAGE
  // =========================================================

  sendMessage(): void {
    if (!this.selectedConversation) return;

    // Stop typing immediately
    this.stopTyping();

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

          // Keep conversation list in sync
          this.conversations.update((conversations) =>
            conversations.map((conversation) =>
              conversation.userId === this.selectedConversation!.userId
                ? {
                    ...conversation,
                    lastMessage: text,
                    lastMessageAt: new Date().toISOString(),
                  }
                : conversation
            )
          );
        }

        this.cdr.detectChanges();
      },
      error: (err) => console.error('Send Message Error', err),
    });
  }

  // =========================================================
  // MESSAGE OWNER
  // =========================================================

  isMyMessage(message: ChatMessageResponse): boolean {
    return message.senderId === this.currentUserId;
  }
}