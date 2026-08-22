import { SendMessageDTO } from './../../client/models/send-message-dto';
import { inject, Injectable } from '@angular/core';
import { ConversationDTO } from '../models/conversation-dto';
import { ApiResponse } from '../../client/models/api-response';
import { HttpClient, HttpContext } from '@angular/common/http';
import { ChatMessageResponse } from '../models/chat-message-dto';
import { environment } from '../../../environments/environment';
import { SKIP_SPINNER } from '../../../core/Context/skip-spinner'; // <-- تعديل مسار SKIP_SPINNER حسب مشروتك

@Injectable({
  providedIn: 'root',
})
export class Lawyerchatservice {
  private readonly http = inject(HttpClient);

  private readonly baseUrl = `${environment.BACK_API_URL}ClientChat`;

  // دالة مساعدة لإنشاء Context جديد لكل طلب لمنع تداخل الـ References
  private get skipSpinnerContext(): HttpContext {
    return new HttpContext().set(SKIP_SPINNER, true);
  }

  // =========================================================
  // GET CONVERSATIONS
  // =========================================================

  getConversations() {
    return this.http.get<ApiResponse<ConversationDTO[]>>(
      `${this.baseUrl}/chat-list`,
      {
        context: this.skipSpinnerContext, // <-- تخطي الـ Spinner
      }
    );
  }

  // =========================================================
  // GET MESSAGES
  // =========================================================

  getMessages(receiverId: string) {
    return this.http.get<ApiResponse<ChatMessageResponse[]>>(
      `${this.baseUrl}/messages/${receiverId}`,
      {
        context: this.skipSpinnerContext, // <-- تخطي الـ Spinner
      }
    );
  }

  // =========================================================
  // SEND MESSAGE + FILES
  // =========================================================

  sendMessage(dto: SendMessageDTO, files: File[] = []) {
    const formData = new FormData();

    // Receiver
    formData.append('ReceiverId', dto.receiverId);

    // Message text
    formData.append('Text', dto.text ?? '');

    // Attachments
    for (const file of files) {
      formData.append('Attachments', file, file.name);
    }

    return this.http.post<ApiResponse<any>>(
      `${this.baseUrl}/Messages`,
      formData,
      {
        context: this.skipSpinnerContext, // <-- تخطي الـ Spinner
      }
    );
  }

  // =========================================================
  // MARK MESSAGES AS READ
  // =========================================================

  markMessagesAsRead(receiverId: string) {
    return this.http.put(
      `${environment.BACK_API_URL}ClientChat/read/${receiverId}`,
      {},
      {
        context: this.skipSpinnerContext, // <-- تخطي الـ Spinner
      }
    );
  }
}