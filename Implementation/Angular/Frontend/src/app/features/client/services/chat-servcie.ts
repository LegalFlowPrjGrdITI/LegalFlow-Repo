import { inject, Injectable } from '@angular/core';
import { HttpClient, HttpContext } from '@angular/common/http';

import { ApiResponse } from '../models/api-response';
import { ChatMessageResponse } from '../models/chat-message-response';
import { SendMessageDTO } from '../models/send-message-dto';
import { environment } from '../../../environments/environment';
import { SKIP_SPINNER } from '../../../core/Context/skip-spinner';

@Injectable({
  providedIn: 'root',
})
export class ChatServcie {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${environment.BACK_API_URL}ClientChat`;

  // دالة مساعدة لإنشاء Context جديد لكل طلب لمنع تداخل الـ Reference
  private get skipSpinnerContext(): HttpContext {
    return new HttpContext().set(SKIP_SPINNER, true);
  }

  // =========================================================
  // Get Messages
  // =========================================================

  getMessages(receiverId: string) {
    return this.http.get<ApiResponse<ChatMessageResponse[]>>(
      `${this.baseUrl}messages/${receiverId}`, // تنبيه: تأكد من وجود الـ slash هنا لعدم تلف الـ URL
      {
        context: this.skipSpinnerContext,
      }
    );
  }

  // =========================================================
  // Send Message
  // =========================================================

  sendMessage(dto: SendMessageDTO, files: File[] = []) {
    const formData = new FormData();

    formData.append('ReceiverId', dto.receiverId);

    if (dto.text?.trim()) {
      formData.append('Text', dto.text.trim());
    }

    for (const file of files) {
      formData.append('Attachments', file, file.name);
    }

    return this.http.post<ApiResponse<ChatMessageResponse>>(
      `${this.baseUrl}/Messages`,
      formData,
      {
        context: this.skipSpinnerContext,
      }
    );
  }

  // =========================================================
  // Mark Messages As Read
  // =========================================================

  markMessagesAsRead(receiverId: string) {
    return this.http.put(
      `${this.baseUrl}/read/${receiverId}`,
      {},
      {
        context: this.skipSpinnerContext,
      }
    );
  }
}