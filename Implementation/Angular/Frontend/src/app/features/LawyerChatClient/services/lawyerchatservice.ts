import { SendMessageDTO } from './../../client/models/send-message-dto';
import { inject, Injectable } from '@angular/core';
import { ConversationDTO } from '../models/conversation-dto';
import { ApiResponse } from '../../client/models/api-response';
import { HttpClient } from '@angular/common/http';
import { ChatMessageResponse } from '../models/chat-message-dto';

@Injectable({
  providedIn: 'root',
})
export class Lawyerchatservice {
  private readonly http = inject(HttpClient);

  getConversations() {
    return this.http.get<ApiResponse<ConversationDTO[]>>(
      `https://localhost:7081/api/V1/ClientChat/chat-list`,
    );
  }
  getMessages(receiverId: string) {
    return this.http.get<ApiResponse<ChatMessageResponse[]>>(
      `https://localhost:7081/api/V1/ClientChatmessages/${receiverId}`,
    );
  }
  sendMessage(dto: SendMessageDTO) {
    return this.http.post<ApiResponse<any>>(
      `https://localhost:7081/api/V1/ClientChat/Messages`,
      dto,
    );
  }
  markMessagesAsRead(receiverId: string) {
  return this.http.put(
    `https://localhost:7081/api/V1/ClientChat/read/${receiverId}`,
    {}
  );
}
}
