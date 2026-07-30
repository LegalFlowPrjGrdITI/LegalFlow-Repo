import { Component, ElementRef, inject, OnDestroy, OnInit, signal, ViewChild } from '@angular/core';
import { CommonModule, DatePipe } from '@angular/common';

import { ChatHubService } from '../../services/chat-hub';
import { ChatServcie } from '../../services/chat-servcie';
import { ChatMessageResponse } from '../../models/chat-message-response';
import { JwtService } from '../../../auth/services/Decode.service';
import { FormBuilder, FormsModule, ReactiveFormsModule, Validators } from '@angular/forms';
import { SendMessageDTO } from '../../models/send-message-dto';

@Component({
  selector: 'app-lawyer-chat',
  imports: [DatePipe,CommonModule,ReactiveFormsModule,FormsModule],
  templateUrl: './lawyer-chat.html',
  styleUrl: './lawyer-chat.css',
})
export class LawyerChatComponent implements OnInit, OnDestroy {
  private readonly chatHub = inject(ChatHubService);
  private readonly chatService = inject(ChatServcie);
  private readonly jwtService = inject(JwtService);

  readonly messages = signal<ChatMessageResponse[]>([]);

  readonly currentUserId = this.jwtService.getUserId();

  // مؤقتاً لحد ما ييجي من الـ Route
  readonly receiverId = '32B32B29-4D59-4B7C-E195-08DEE45378C8';

  private readonly fb = inject(FormBuilder);

  questionForm = this.fb.group({
  text: ['', Validators.required]
});

  async ngOnInit(): Promise<void> {
    await this.chatHub.startConnection();

  this.chatHub.onReceiveMessage((message) => {

    console.log('📩 Received:', message);

    this.messages.update(messages => [

      ...messages,

      message

    ]);


  });

  this.loadMessages();
  }

  ngOnDestroy(): void {
    this.chatHub.stopConnection();
  }

  private loadMessages(): void {
    this.chatService.getMessages(this.receiverId).subscribe({
      next: (response) => {
        this.messages.set(response.data);

        console.table(
          response.data.map((m) => ({
            text: m.text,
            senderId: m.senderId,
            currentUserId: this.currentUserId,
            isMine: m.senderId === this.currentUserId,
          }))
        );
      },

      error: (err) => {
        console.error('Load Messages Error', err);
      },
    });
  }

  private registerHubEvents(): void {
    this.chatHub.onReceiveMessage((message: ChatMessageResponse) => {
      console.log('New Message', message);

      this.messages.update((messages) => {
        const exists = messages.some((m) => m.id === message.id);

        if (exists) {
          return messages;
        }

        return [...messages, message];
      });
    });

    this.chatHub.onChatListUpdated(() => {
      console.log('Chat List Updated');
    });
  }
  @ViewChild('messageInput')
messageInput!: ElementRef<HTMLTextAreaElement>;
sendMessage() {

  const text = this.questionForm.value.text?.trim();

  if (!text)
    return;

  const request: SendMessageDTO = {

    receiverId: this.receiverId,

    text

  };

  this.chatService.sendMessage(request).subscribe({

    next: () => {

      this.questionForm.reset();

      this.messageInput.nativeElement.focus();

    }

  });

}
onKeyDown(event: KeyboardEvent): void {

  // Shift + Enter => New Line
  if (event.key === 'Enter' && event.shiftKey) {
    return;
  }

  // Enter => Send
  if (event.key === 'Enter') {

    event.preventDefault();

    this.sendMessage();

  }

}
}