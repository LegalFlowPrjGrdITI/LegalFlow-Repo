import { HttpClient, HttpContext } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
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
export class LawyerChatAIService {
  baseUrl = environment.BACK_API_URL + 'LawyerChatAI';

  private readonly _httpClient = inject(HttpClient);

  getAllConversations(): Observable<Response<ConversationLawyerChatAIDTO[]>> {
    return this._httpClient.get<Response<ConversationLawyerChatAIDTO[]>>(`${this.baseUrl}/get-all`);
  }

  getAllConversationMessages(
    conId: string,
  ): Observable<Response<ConversationMessageLawyerIdDTO[]>> {
    return this._httpClient.get<Response<ConversationMessageLawyerIdDTO[]>>(
      `${this.baseUrl}/get-by-id/${conId}/messages`,
    );
  }

  askQuestion(request: FormData): Observable<Response<ChatLawyerAIResponse>> {
    return this._httpClient.post<Response<ChatLawyerAIResponse>>(`${this.baseUrl}/chat`, request, {
      context: new HttpContext().set(SKIP_SPINNER, true),
    });
  }

  startNewConversation(): Observable<Response<ConversationLawyerChatAIDTO>> {
    return this._httpClient.post<Response<ConversationLawyerChatAIDTO>>(
      `${this.baseUrl}/start-new-chat`,
        {},
      {
        context: new HttpContext().set(SKIP_SPINNER, true),
      },
    );
  }

  deleteConversation(id: string): Observable<Response<string>> {
    return this._httpClient.delete<Response<string>>(`${this.baseUrl}/delete/${id}`, {
      context: new HttpContext().set(SKIP_SPINNER, true),
    });
  }
}
