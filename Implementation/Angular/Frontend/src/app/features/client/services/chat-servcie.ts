import { inject, Injectable } from '@angular/core';
import { environment } from '../../../environments/environment';
import { ApiResponse } from '../models/api-response';
import { ChatMessageResponse } from '../models/chat-message-response';
import { HttpClient, HttpParams } from '@angular/common/http';
import { SendMessageDTO } from '../models/send-message-dto';
import { Observable } from 'rxjs';
import { LawyerSearch } from '../models/lawyer-search';
import { LawyerSearchParams } from '../models/lawyer-search-params';
import { PaginatedResult } from '../models/paginated-result';

@Injectable({
  providedIn: 'root',
})
export class ChatServcie {
  private readonly http = inject(HttpClient);

  getMessages(receiverId: string) {
    return this.http.get<ApiResponse<ChatMessageResponse[]>>(
      ` ${environment.BACK_API_URL}ClientChatmessages/${receiverId}`,
    );
  }
  sendMessage(dto: SendMessageDTO) {
    return this.http.post<ApiResponse<ChatMessageResponse>>(
      ` ${environment.BACK_API_URL}ClientChat/Messages`,
      dto,
    );
  }
  markMessagesAsRead(receiverId: string) {
    return this.http.put(` ${environment.BACK_API_URL}ClientChat/read/${receiverId}`, {});
  }
}
