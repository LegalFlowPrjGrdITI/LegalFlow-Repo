import { Component, inject, OnInit, output, signal } from '@angular/core';
import { ConversationLawyerChatAIDTO } from '../Models/ConversationsLawyerChatAI.model';
import { ShortSentencePipe } from '../pipes/short-sentence-pipe';
import { LawyerChatAIService } from '../services/lawyer-chat-aiservice';
import { EmptyStateComponent } from "../../../shared/ui/empty-state/empty-state";

@Component({
  selector: 'app-chat-laywer-ai-side-bar',
  imports: [ShortSentencePipe, EmptyStateComponent],
  templateUrl: './chat-laywer-ai-side-bar.html',
  styleUrl: './chat-laywer-ai-side-bar.css',
})
export class ChatLaywerAiSideBar implements OnInit {
  private readonly _lawyerChatAIService = inject(LawyerChatAIService);
  allConversations = signal<ConversationLawyerChatAIDTO[]>([]);

  conversationId = output<string>();
  selectedConversationId = signal<string>('');

  ngOnInit(): void {
    this.getAllConversation();
  }

  getAllConversation() {
    this._lawyerChatAIService.getAllConversations().subscribe({
      next: (res) => {
        console.log('All conversations : ', res);
        this.allConversations.set(res.data);
      },
      error: (err) => {
        console.log(err);
      },
    });
  }

  // ----------------------- event to send conversation id to parent
  selectConversation(conId: string) {
    this.conversationId.emit(conId);
    this.selectedConversationId.set(conId);
  }
}
