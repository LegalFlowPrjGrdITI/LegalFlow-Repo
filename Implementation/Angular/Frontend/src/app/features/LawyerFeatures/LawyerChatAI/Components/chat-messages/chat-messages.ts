import { CommonModule } from '@angular/common';
import {
  AfterViewChecked,
  Component,
  ElementRef,
  Input,
  ViewChild,
  inject,
  input,
} from '@angular/core';

 import { ConversationMessageLawyerIdDTO } from '../../Models/conversation-messages.model';
import { ChatScrollService } from '../../services/chat-scroll.service';
import { ChatMessageComponent } from '../chat-message/chat-message';
import { EmptyStateComponent } from '../../../../../shared/ui/empty-state/empty-state';

@Component({
  selector: 'app-chat-messages',
  standalone: true,
  imports: [CommonModule, ChatMessageComponent, EmptyStateComponent],
  templateUrl: './chat-messages.html',
  styleUrl: './chat-messages.css',
})
export class ChatMessagesComponent implements AfterViewChecked {
  private readonly scrollService = inject(ChatScrollService);

  @Input({ required: true })
  messages: ConversationMessageLawyerIdDTO[] = [];

  @ViewChild('messagesContainer')
  private messagesContainer!: ElementRef<HTMLDivElement>;

  private previousLength = 0;

  selectedConversationId = input<string>('');

  ngAfterViewChecked(): void {
    if (this.messages.length !== this.previousLength) {
      this.previousLength = this.messages.length;

      this.scrollService.scrollToBottom(this.messagesContainer?.nativeElement);
    }
  }
  get isSelected() {
    return this.selectedConversationId() !== '';
  }
}
