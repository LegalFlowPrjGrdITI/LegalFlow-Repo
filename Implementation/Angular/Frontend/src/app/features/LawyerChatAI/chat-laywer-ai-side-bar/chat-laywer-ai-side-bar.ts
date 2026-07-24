import { Component, inject, input, output, signal } from '@angular/core';
import { EmptyStateComponent } from '../../../shared/ui/empty-state/empty-state';
import { ConversationLawyerChatAIDTO } from '../Models/ConversationsLawyerChatAI.model';
import { ShortSentencePipe } from '../pipes/short-sentence-pipe';
import { LawyerChatAIService } from '../services/lawyer-chat-aiservice';

import { lucideFileText, lucideLightbulb, lucideMessageCircleQuestion } from '@ng-icons/lucide';
import { provideIcons, NgIcon } from '@ng-icons/core';
@Component({
  selector: 'app-chat-laywer-ai-side-bar',
  imports: [ShortSentencePipe, EmptyStateComponent, NgIcon],
  providers: [
    provideIcons({
      lucideLightbulb,
      lucideFileText,
      lucideMessageCircleQuestion,
    }),
  ],
  templateUrl: './chat-laywer-ai-side-bar.html',
  styleUrl: './chat-laywer-ai-side-bar.css',
})
export class ChatLaywerAiSideBar {
  private readonly _lawyerChatAIService = inject(LawyerChatAIService);

  conversationId = output<string>();
  selectedConversationId = signal<string>('');
  conversations = input.required<ConversationLawyerChatAIDTO[]>();

  // ----------------------- event to send conversation id to parent
  selectConversation(conId: string) {
    this.conversationId.emit(conId);
    this.selectedConversationId.set(conId);
  }
 getConversationTitle(conversation: ConversationLawyerChatAIDTO): string {
    const con = conversation as any;
    if (con.firstMessage) {
      return con.firstMessage;
    }

    return conversation.title || 'محادثة جديدة';
  }
}
