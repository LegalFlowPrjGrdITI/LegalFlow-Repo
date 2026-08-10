import { HttpClient, HttpContext } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';

import { SKIP_SPINNER } from '../../../../core/Context/skip-spinner';
import { Response } from '../../../../core/models/Response/response-result';
import { environment } from '../../../../environments/environment';

import { ConversationLawyerChatAIDTO } from '../Models/ConversationsLawyerChatAI.model';
import { ChatLawyerAIResponse } from '../Models/chat-request';
import { ConversationMessageLawyerIdDTO } from '../Models/conversation-messages.model';

@Injectable({
  providedIn: 'root',
})
export class LawyerChatApiService {
  private readonly http = inject(HttpClient);

  private readonly baseUrl = `${environment.BACK_API_URL}LawyerChatAI`;

  private readonly skipSpinnerContext = new HttpContext().set(SKIP_SPINNER, true);

  getConversations(): Observable<Response<ConversationLawyerChatAIDTO[]>> {
    return this.http.get<Response<ConversationLawyerChatAIDTO[]>>(`${this.baseUrl}/get-all`);
  }

  getConversationMessages(
    conversationId: string,
  ): Observable<Response<ConversationMessageLawyerIdDTO[]>> {
    return this.http.get<Response<ConversationMessageLawyerIdDTO[]>>(
      `${this.baseUrl}/get-by-id/${conversationId}/messages`,
    );
  }

  startConversation(): Observable<Response<ConversationLawyerChatAIDTO>> {
    return this.http.post<Response<ConversationLawyerChatAIDTO>>(
      `${this.baseUrl}/start-new-chat`,
      {},
      {
        context: this.skipSpinnerContext,
      },
    );
  }

  deleteConversation(id: string): Observable<Response<string>> {
    return this.http.delete<Response<string>>(`${this.baseUrl}/delete/${id}`, {
      context: this.skipSpinnerContext,
    });
  }

  sendMessage(formData: FormData): Observable<Response<ChatLawyerAIResponse>> {
    return this.http.post<Response<ChatLawyerAIResponse>>(`${this.baseUrl}/chat`, formData, {
      context: this.skipSpinnerContext,
    });
  }
}
