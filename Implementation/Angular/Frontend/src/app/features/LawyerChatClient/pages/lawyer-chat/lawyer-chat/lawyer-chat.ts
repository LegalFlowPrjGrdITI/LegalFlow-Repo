import { jwtDecode } from 'jwt-decode';
import { ChangeDetectorRef, Component, inject, OnInit, signal } from '@angular/core';
import { ConversationDTO } from '../../../models/conversation-dto';
import { Lawyerchatservice } from '../../../services/lawyerchatservice';
import { CommonModule, DatePipe } from '@angular/common';
import { ChatMessageResponse } from '../../../../client/models/chat-message-response';
import { JwtService } from '../../../../auth/services/Decode.service';
import { ChatHubService } from '../../../../client/services/chat-hub';
import { SendMessageDTO } from '../../../models/send-message-dto';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-lawyer-chat',
  imports: [DatePipe, CommonModule, FormsModule],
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

  selectConversation(conversation: ConversationDTO): void {
    this.selectedConversation = conversation;

    this.loadMessages(conversation.userId);
  }
private registerSignalREvents(): void {
  this.chatHub.onReceiveMessage((message) => {
    // 1. تحديث قائمة الرسائل للشات الحالية
    this.messages.update(messages => {
      const exists = messages.some(m => m.id === message.id);
      if (exists) return messages;
      return [...messages, message];
    });

    // 2. تحديد المعرف الخاص بالطرف الآخر في المحادثة
    const isMyMessage = message.senderId === this.currentUserId;
    const targetUserId = isMyMessage 
      ? this.selectedConversation?.userId 
      : message.senderId;

    if (!targetUserId) return;

    // 3. البحث عن المحادثة الجانبية وتحديثها
    const convIndex = this.conversations.findIndex(c => c.userId === targetUserId);

    if (convIndex !== -1) {
      // تحديث آخر رسالة وتاريخها
      this.conversations[convIndex] = {
        ...this.conversations[convIndex],
        lastMessage: message.text ?? '',
        lastMessageAt: message.createdOn
      };

      // اختياري: رفع المحادثة لأول القائمة لأنها الأحدث
      const [updatedConv] = this.conversations.splice(convIndex, 1);
      this.conversations.unshift(updatedConv);
    } else {
      // لو محادثة جديدة مش موجودة في اللستة، نعمل Load
      this.loadConversations();
    }
  });

  this.chatHub.onChatListUpdated(() => {
    console.log('ChatListUpdated');
    this.loadConversations();
  });
}
  async ngOnInit(): Promise<void> {
    this.currentUserId = this.jwtService.getUserId()!;

    await this.chatHub.startConnection();

    this.registerSignalREvents();

    this.loadConversations();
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
        console.log(response.data)
        this.conversations = response.data;

        if (this.conversations.length > 0 && !this.selectedConversation) {
          this.selectConversation(this.conversations[0]);
        }
      },
    });
  }
  isMyMessage(message: ChatMessageResponse): boolean {
    return message.senderId === this.currentUserId;
  }
// 1. تعريف الـ Signal

sendMessage(): void {
  if (!this.selectedConversation) return;

  // 2. قراءة قيمة الـ Signal باستخدام ()
  const text = this.messageText().trim();
  if (!text) return;

  const request: SendMessageDTO = {
    receiverId: this.selectedConversation.userId,
    text,
  };

  this.chatService.sendMessage(request).subscribe({
    next: () => {
      // 3. تفريغ الـ Signal فوراً
      this.messageText.set('');

      // تحديث قائمة المحادثات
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
}
