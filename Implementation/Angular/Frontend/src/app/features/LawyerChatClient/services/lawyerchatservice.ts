import { SendMessageDTO } from './../../client/models/send-message-dto';
import { inject, Injectable } from '@angular/core';
import { ConversationDTO } from '../models/conversation-dto';
import { ApiResponse } from '../../client/models/api-response';
import { HttpClient } from '@angular/common/http';
import { ChatMessageResponse } from '../models/chat-message-dto';
import { environment } from '../../../environments/environment';

@Injectable({
  providedIn: 'root',
})
export class Lawyerchatservice {
  private readonly http = inject(HttpClient);

  getConversations() {
    return this.http.get<ApiResponse<ConversationDTO[]>>(
      ` ${environment.BACK_API_URL}ClientChat/chat-list`,
    );
  }
  getMessages(receiverId: string) {
    return this.http.get<ApiResponse<ChatMessageResponse[]>>(
      ` ${environment.BACK_API_URL}ClientChatmessages/${receiverId}`,
    );
  }
  sendMessage(dto: SendMessageDTO) {
    return this.http.post<ApiResponse<any>>(` ${environment.BACK_API_URL}ClientChat/Messages`, dto);
  }
  markMessagesAsRead(receiverId: string) {
    return this.http.put(` ${environment.BACK_API_URL}ClientChat/read/${receiverId}`, {});
  }
}
