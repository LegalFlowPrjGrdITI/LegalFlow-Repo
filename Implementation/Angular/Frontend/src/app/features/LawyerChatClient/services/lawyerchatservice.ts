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

  private readonly baseUrl =
      `${environment.BACK_API_URL}ClientChat`;
  // =========================================================
  // GET CONVERSATIONS
  // =========================================================

  getConversations() {
    return this.http.get<ApiResponse<ConversationDTO[]>>(
      `${this.baseUrl}/chat-list`,
    );
  }

  // =========================================================
  // GET MESSAGES
  // =========================================================

  getMessages(receiverId: string) {
    return this.http.get<ApiResponse<ChatMessageResponse[]>>(
      `${this.baseUrl}messages/${receiverId}`,
    );
  }

  // =========================================================
  // SEND MESSAGE + FILES
  // =========================================================

  sendMessage(
    dto: SendMessageDTO,
    files: File[] = []
  ) {

    const formData = new FormData();

    // Receiver
    formData.append(
      'ReceiverId',
      dto.receiverId
    );

    // Message text
    formData.append(
      'Text',
      dto.text ?? ''
    );

    // Attachments
    for (const file of files) {

      formData.append(
        'Attachments',
        file,
        file.name
      );
    }

    return this.http.post<ApiResponse<any>>(
      `${this.baseUrl}/Messages`,
      formData,
    );
  }

  // =========================================================
  // MARK MESSAGES AS READ
  // =========================================================

  markMessagesAsRead(
    receiverId: string
  ) {

    return this.http.put(
      `https://localhost:7081/api/V1/ClientChat/read/${receiverId}`,
      {}
    );
  }
}