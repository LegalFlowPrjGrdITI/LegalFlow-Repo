// client-chat.service.ts
import { HttpClient, HttpContext } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { SKIP_SPINNER } from '../../../core/Context/skip-spinner';
import { Response } from '../../../core/models/Response/response-result';
import { environment } from '../../../environments/environment';
import {
  ClientChatMessageDto,
  ConversationClientAIDto,
  ConversationSummaryDto,
  CreateConversationCommand,
  SendChatMessageCommand,
} from '../models/chat-client-ai';

@Injectable({
  providedIn: 'root',
})
export class ClientChatService {
  private http = inject(HttpClient);
  private readonly baseUrl = environment.BACK_API_URL + 'ClientAIChat'; // قم بتعديل الـ Domain الخاص بك في الـ Interceptor

  // --------------------------- conversations
  createConversation(
    command: CreateConversationCommand,
  ): Observable<Response<ConversationClientAIDto>> {
    return this.http.post<Response<ConversationClientAIDto>>(
      `${this.baseUrl}/create-conversation`,
      command,
      {
        context: new HttpContext().set(SKIP_SPINNER, true),
      },
    );
  }
  getClientConversations(): Observable<Response<ConversationSummaryDto[]>> {
    return this.http.get<Response<ConversationSummaryDto[]>>(`${this.baseUrl}/client`);
  }

  // --------------------------- messages
  sendMessage(command: SendChatMessageCommand): Observable<Response<ClientChatMessageDto>> {
    return this.http.post<Response<ClientChatMessageDto>>(`${this.baseUrl}/send-message`, command, {
      context: new HttpContext().set(SKIP_SPINNER, true),
    });
  }
  getConversationMessages(conversationId: string): Observable<Response<ClientChatMessageDto[]>> {
    return this.http.get<Response<ClientChatMessageDto[]>>(
      `${this.baseUrl}/${conversationId}/messages`,
    );
  }

  // --------------------------- analysis
  analyzeDocument(conversationId: string, file: File): Observable<Response<ClientChatMessageDto>> {
    const formData = new FormData();

    formData.append('ConversationId', conversationId);
    formData.append('File', file);

    return this.http.post<Response<ClientChatMessageDto>>(
      `${this.baseUrl}/analyze-document`,
      formData,
      {
        context: new HttpContext().set(SKIP_SPINNER, true),
      },
    );
  }
}
