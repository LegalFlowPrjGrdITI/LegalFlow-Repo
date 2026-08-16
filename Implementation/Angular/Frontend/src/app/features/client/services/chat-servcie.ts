import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';

import { ApiResponse } from '../models/api-response';
import { ChatMessageResponse } from '../models/chat-message-response';
import { SendMessageDTO } from '../models/send-message-dto';
import { environment } from '../../../environments/environment';

@Injectable({
  providedIn: 'root',
})
export class ChatServcie {
  private readonly http = inject(HttpClient);

  private readonly baseUrl =
    `${environment.BACK_API_URL}ClientChat`;

  // =========================================================
  // Get Messages
  // =========================================================

  getMessages(receiverId: string) {
    return this.http.get<ApiResponse<ChatMessageResponse[]>>(
      `${this.baseUrl}messages/${receiverId}`
    );
  }

  // =========================================================
  // Send Message
  // Supports:
  // Text only
  // File only
  // Text + Files
  // Multiple Files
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

    // Text
    if (dto.text?.trim()) {
      formData.append(
        'Text',
        dto.text.trim()
      );
    }

    // Attachments
    for (const file of files) {
      formData.append(
        'Attachments',
        file,
        file.name
      );
    }

    return this.http.post<ApiResponse<ChatMessageResponse>>(
      `${this.baseUrl}/Messages`,
      formData
    );
  }

  // =========================================================
  // Mark Messages As Read
  // =========================================================

  markMessagesAsRead(receiverId: string) {
    return this.http.put(
      `${this.baseUrl}/read/${receiverId}`,
      {}
    );
  }
}