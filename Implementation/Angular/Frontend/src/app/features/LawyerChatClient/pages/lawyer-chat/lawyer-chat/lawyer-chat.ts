import { CommonModule, DatePipe } from '@angular/common';
import {
  Component,
  inject,
  OnInit,
  signal,
  ChangeDetectorRef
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
    EmptyStateComponent
  ],
  templateUrl: './lawyer-chat.html',
  styleUrl: './lawyer-chat.css',
})
export class LawyerChat implements OnInit {

  readonly messages = signal<ChatMessageResponse[]>([]);

  readonly chatHub = inject(ChatHubService);
  readonly jwtService = inject(JwtService);
  readonly chatService = inject(Lawyerchatservice);

  private readonly cdr = inject(ChangeDetectorRef);

  conversations = signal<ConversationDTO[]>([]);

  messageText = signal('');

  selectedConversation?: ConversationDTO;

  currentUserId = this.jwtService.getUserId()!;


  // ==========================================
  // Init
  // ==========================================

  async ngOnInit(): Promise<void> {

    this.currentUserId =
      this.jwtService.getUserId()!;

    await this.chatHub.startConnection();

    this.registerSignalREvents();

    this.loadConversations();
  }


  // ==========================================
  // Select Conversation
  // ==========================================

  selectConversation(
    conversation: ConversationDTO
  ): void {

    this.selectedConversation = conversation;

    this.loadMessages(
      conversation.userId
    );

    this.chatService
      .markMessagesAsRead(
        conversation.userId
      )
      .subscribe({

        next: () => {

          conversation.unreadCount = 0;

          // Update Signal conversations
          this.conversations.update(
            conversations =>
              conversations.map(c =>
                c.userId === conversation.userId
                  ? {
                      ...c,
                      unreadCount: 0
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
          )
      });
  }


  // ==========================================
  // SignalR Events
  // ==========================================

  private registerSignalREvents(): void {

    // ----------------------------------------
    // Receive Message
    // ----------------------------------------

    this.chatHub.onReceiveMessage(
      (message) => {

        this.messages.update(
          messages => {

            const exists =
              messages.some(
                m => m.id === message.id
              );

            if (exists) {
              return messages;
            }

            return [
              ...messages,
              message
            ];
          }
        );


        const isMyMessage =
          message.senderId === this.currentUserId;


        const targetUserId =
          isMyMessage
            ? this.selectedConversation?.userId
            : message.senderId;


        if (!targetUserId) {
          return;
        }


        this.conversations.update(
          conversations => {

            const convIndex =
              conversations.findIndex(
                c =>
                  c.userId === targetUserId
              );


            if (convIndex === -1) {
              return conversations;
            }


            const updatedConversations =
              [...conversations];


            updatedConversations[
              convIndex
            ] = {

              ...updatedConversations[
                convIndex
              ],

              lastMessage:
                message.text ?? '',

              lastMessageAt:
                message.createdOn

            };


            const [updatedConversation] =
              updatedConversations.splice(
                convIndex,
                1
              );


            updatedConversations.unshift(
              updatedConversation
            );


            return updatedConversations;
          }
        );


        this.cdr.detectChanges();
      }
    );


    // ----------------------------------------
    // Chat List Updated
    // ----------------------------------------

    this.chatHub.onChatListUpdated(
      () => {

        console.log(
          'ChatListUpdated'
        );

        this.loadConversations();
      }
    );


    // ----------------------------------------
    // Messages Read
    // ----------------------------------------

    this.chatHub.onMessagesRead(
      (conversationUserId) => {

        console.log(
          '🔥 MessagesRead Raw Event Received from SignalR! ID:',
          conversationUserId
        );


        if (!this.selectedConversation) {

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
          messages =>
            messages.map(
              message => {

                if (
                  message.senderId !==
                  this.currentUserId
                ) {
                  return message;
                }


                return {
                  ...message,
                  isRead: true
                };
              }
            )
        );


        this.cdr.detectChanges();
      }
    );
  }


  // ==========================================
  // Load Messages
  // ==========================================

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
          console.error(err)

      });
  }


  // ==========================================
  // Load Conversations
  // ==========================================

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


          /*
           * Select first conversation
           * automatically.
           *
           * setTimeout prevents
           * ExpressionChangedAfterItHasBeenCheckedError
           */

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
          console.error(err)

      });
  }


  // ==========================================
  // Send Message
  // ==========================================

  sendMessage(): void {

    if (!this.selectedConversation) {
      return;
    }


    const text =
      this.messageText().trim();


    if (!text) {
      return;
    }


    const request: SendMessageDTO = {

      receiverId:
        this.selectedConversation.userId,

      text

    };


    this.chatService
      .sendMessage(request)
      .subscribe({

        next: () => {

          this.messageText.set('');


          if (
            this.selectedConversation
          ) {

            this.selectedConversation.lastMessage =
              text;

            this.selectedConversation.lastMessageAt =
              new Date().toISOString();


            // Keep conversation list in sync
            this.conversations.update(
              conversations =>
                conversations.map(
                  conversation =>
                    conversation.userId ===
                    this.selectedConversation!.userId

                      ? {
                          ...conversation,
                          lastMessage: text,
                          lastMessageAt:
                            new Date().toISOString()
                        }

                      : conversation
                )
            );
          }


          this.cdr.detectChanges();
        },

        error: (err) =>
          console.error(
            'Send Message Error',
            err
          )

      });
  }


  // ==========================================
  // Message Owner
  // ==========================================

  isMyMessage(
    message: ChatMessageResponse
  ): boolean {

    return (
      message.senderId ===
      this.currentUserId
    );
  }
}