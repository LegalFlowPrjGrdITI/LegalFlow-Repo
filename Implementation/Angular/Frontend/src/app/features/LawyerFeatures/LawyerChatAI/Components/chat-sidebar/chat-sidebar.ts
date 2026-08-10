import { CommonModule } from '@angular/common';
import { Component, EventEmitter, input, Input, Output } from '@angular/core';
import { NgIcon, provideIcons } from '@ng-icons/core';
import { lucideTrash2 } from '@ng-icons/lucide';
import { Button } from '../../../../../shared/ui/button/button';
 import { ConversationLawyerChatAIDTO } from '../../Models/ConversationsLawyerChatAI.model';
import { EmptyStateComponent } from '../../../../../shared/ui/empty-state/empty-state';

@Component({
  selector: 'app-chat-sidebar',
  standalone: true,
  imports: [CommonModule, EmptyStateComponent, NgIcon, Button],
  providers: [
    provideIcons({
      lucideTrash2,
    }),
  ],
  templateUrl: './chat-sidebar.html',
  styleUrl: './chat-sidebar.css',
})
export class ChatSidebarComponent {
  @Input({ required: true })
  conversations: ConversationLawyerChatAIDTO[] = [];

  @Input() selectedConversationId = '';

  @Output()
  conversationSelected = new EventEmitter<string>();

  @Output() deleteConversation = new EventEmitter<string>();

  isLoadingDeleted = input(false);
  deletingConversationId = input<string | null>(null);

  selectConversation(id: string): void {
    this.conversationSelected.emit(id);
  }

  delete(id: string, event: MouseEvent): void {
    event.stopPropagation();
    this.deleteConversation.emit(id);
  }

  trackByConversation(_: number, conversation: ConversationLawyerChatAIDTO): string {
    return conversation.id;
  }

  loadingState(id: string): boolean {
    return this.isLoadingDeleted() && this.deletingConversationId() === id;
  }
}
