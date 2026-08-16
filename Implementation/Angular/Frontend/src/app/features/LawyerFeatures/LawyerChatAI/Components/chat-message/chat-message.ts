import { CommonModule } from '@angular/common';
import { Component, Input } from '@angular/core';
import { MarkdownComponent } from 'ngx-markdown';
import { MessageRole } from '../../enums/message-role-chatAI.enum';
import { ConversationMessageLawyerIdDTO } from '../../Models/conversation-messages.model';
import { environment } from '../../../../../environments/environment';

@Component({
  selector: 'app-chat-message',
  standalone: true,
  imports: [CommonModule, MarkdownComponent],
  templateUrl: './chat-message.html',
  styleUrl: './chat-message.css',
})
export class ChatMessageComponent {
  @Input({ required: true })
  message!: ConversationMessageLawyerIdDTO;

  readonly MessageRole = MessageRole;

  get fileName(): string {
    if (!this.message.filePath) return '';

    return this.message.filePath.split('/').pop() ?? this.message.filePath;
  }

  openFile(): void {
    if (!this.message.filePath) return;

    const fileUrl = `${environment.BACK_API_URL.replace(/\/$/, '')}/${this.message.filePath.replace(/^\//, '')}`;
    window.open(fileUrl, '_blank');
  }
}