import { inject, Injectable } from '@angular/core';
import { environment } from '../../../environments/environment';
import { ApiResponse } from '../models/api-response';
import { ChatMessageResponse } from '../models/chat-message-response';
import { HttpClient } from '@angular/common/http';
import { SendMessageDTO } from '../models/send-message-dto';

@Injectable({
  providedIn: 'root',
})
export class ChatServcie {

  private readonly http=inject(HttpClient);

  getMessages(receiverId: string) {
  return this.http.get<ApiResponse<ChatMessageResponse[]>>(
    `https://localhost:7081/api/V1/ClientChatmessages/${receiverId}`);
}
sendMessage(dto: SendMessageDTO) {
  return this.http.post<ApiResponse<ChatMessageResponse>>(
    `https://localhost:7081/api/V1/ClientChat/Messages`,
    dto
  );
}
markMessagesAsRead(receiverId: string) {
  return this.http.put(
    `https://localhost:7081/api/V1/ClientChat/read/${receiverId}`,
    {}
  );
}
}
