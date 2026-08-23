import { inject, Injectable } from '@angular/core';
import * as signalR from '@microsoft/signalr';

import { ChatMessageResponse } from '../models/chat-message-response';
import { TokenStorageService } from '../../auth/services/token-storage.service';
import { environment } from '../../../environments/environment';

@Injectable({
  providedIn: 'root',
})
export class ChatHubService {
  private hubConnection?: signalR.HubConnection;
  private readonly tokenStorage = inject(TokenStorageService);

  // لحفظ الـ Callbacks لضمان التسجيل دائماً وإعادة الربط
  private typingCallback?: (senderId?: string) => void;
  private stopTypingCallback?: (senderId?: string) => void;
  private receiveMessageCallback?: (message: ChatMessageResponse) => void;
  private chatListUpdatedCallback?: () => void;
  private messagesReadCallback?: (conversationUserId: string) => void;
  private userOnlineCallback?: (userId: string) => void;
  private userOfflineCallback?: (userId: string) => void;
  private userOnlineStatusCallback?: (data: { userId: string; isOnline: boolean }) => void;

  // مشتركين إضافيين — البادج بيسمع من هنا من غير ما يلغي اشتراك صفحة الشات
  private readonly extraMessageSubscribers = new Set<(message: ChatMessageResponse) => void>();
  private readonly extraChatListSubscribers = new Set<() => void>();

  // =========================================================
  // CONNECTION MANAGEMENT
  // =========================================================

  async startConnection(): Promise<void> {
    if (this.hubConnection && this.hubConnection.state === signalR.HubConnectionState.Connected) {
      return;
    }

    this.hubConnection = new signalR.HubConnectionBuilder()
      .withUrl(`${environment.BACK_API}/hubs/chat`, {
        accessTokenFactory: () => this.tokenStorage.get() ?? '',
      })
      .withAutomaticReconnect()
      .build();

    this.hubConnection.onclose((error: any) => {
      console.log('Disconnected', error);
    });

    this.hubConnection.onreconnecting(() => {
      console.log('Reconnecting...');
    });

    this.hubConnection.onreconnected(() => {
      console.log('Connected Again');
      this.registerInternalListeners();
    });

    // تسجيل الأحداث الأساسية قبل الـ Start
    this.registerInternalListeners();

    await this.hubConnection.start();
    console.log('SignalR Connected Successfully');
  }

  stopConnection(): Promise<void> {
    return this.hubConnection?.stop() ?? Promise.resolve();
  }

  public isConnected(): boolean {
    return this.hubConnection?.state === signalR.HubConnectionState.Connected;
  }

  // =========================================================
  // REGISTER LISTENERS ON RECONNECT/INIT
  // =========================================================

  private registerInternalListeners(): void {
    if (!this.hubConnection) return;

    if (this.typingCallback) this.attachTypingListener(this.typingCallback);
    if (this.stopTypingCallback) this.attachStopTypingListener(this.stopTypingCallback);
    this.attachReceiveMessageListener();
    this.attachChatListUpdatedListener();
    if (this.messagesReadCallback) this.onMessagesRead(this.messagesReadCallback);
    if (this.userOnlineCallback) this.onUserOnline(this.userOnlineCallback);
    if (this.userOfflineCallback) this.onUserOffline(this.userOfflineCallback);
    if (this.userOnlineStatusCallback) this.onUserOnlineStatus(this.userOnlineStatusCallback);
  }

  // =========================================================
  // ACTIONS / INVOKES
  // =========================================================

  typing(receiverId: string) {
    if (!this.isConnected()) return Promise.resolve();
    return this.hubConnection?.invoke('Typing', receiverId);
  }

  stopTyping(receiverId: string) {
    if (!this.isConnected()) return Promise.resolve();
    return this.hubConnection?.invoke('StopTyping', receiverId);
  }

  isUserOnline(userId: string) {
    if (!this.isConnected()) return Promise.resolve();
    return this.hubConnection?.invoke('CheckUserOnline', userId);
  }

  watchUser(userId: string) {
    if (!this.isConnected()) return Promise.resolve();
    return this.hubConnection?.invoke('WatchUser', userId);
  }

  unwatchUser(userId: string) {
    if (!this.isConnected()) return Promise.resolve();
    return this.hubConnection?.invoke('UnwatchUser', userId);
  }

  // =========================================================
  // LISTENERS
  // =========================================================

  onReceiveMessage(callback: (message: ChatMessageResponse) => void): void {
    this.receiveMessageCallback = callback;
    this.attachReceiveMessageListener();
  }

  private attachReceiveMessageListener(): void {
    if (!this.hubConnection) return;

    this.hubConnection.off('ReceiveMessage');

    this.hubConnection.on('ReceiveMessage', (message: ChatMessageResponse) => {
      this.receiveMessageCallback?.(message);

      for (const subscriber of this.extraMessageSubscribers) {
        subscriber(message);
      }
    });
  }

  /**
   * اشتراك إضافي على الرسائل الواردة — بيرجّع دالة لإلغاء الاشتراك.
   * بيستخدمه بادج الرسائل غير المقروءة في السايد بار.
   */
  subscribeToMessages(callback: (message: ChatMessageResponse) => void): () => void {
    this.extraMessageSubscribers.add(callback);
    this.attachReceiveMessageListener();

    return () => this.extraMessageSubscribers.delete(callback);
  }

  /** اشتراك إضافي على تحديث قائمة المحادثات */
  subscribeToChatListUpdates(callback: () => void): () => void {
    this.extraChatListSubscribers.add(callback);
    this.attachChatListUpdatedListener();

    return () => this.extraChatListSubscribers.delete(callback);
  }

  onChatListUpdated(callback: () => void): void {
    this.chatListUpdatedCallback = callback;
    this.attachChatListUpdatedListener();
  }

  private attachChatListUpdatedListener(): void {
    if (!this.hubConnection) return;

    this.hubConnection.off('ChatListUpdated');

    this.hubConnection.on('ChatListUpdated', () => {
      this.chatListUpdatedCallback?.();

      for (const subscriber of this.extraChatListSubscribers) {
        subscriber();
      }
    });
  }

  onMessagesRead(callback: (conversationUserId: string) => void): void {
    this.messagesReadCallback = callback;
    if (!this.hubConnection) return;
    this.hubConnection.off('MessagesRead');
    this.hubConnection.on('MessagesRead', callback);
  }

  // --- TYPING ---

  onTyping(callback: (senderId?: string) => void): void {
    this.typingCallback = callback;
    if (this.hubConnection) {
      this.attachTypingListener(callback);
    }
  }

  private attachTypingListener(callback: (senderId?: string) => void): void {
    if (!this.hubConnection) return;
    console.log('🎧 Registering UserTyping listener');
    this.hubConnection.off('UserTyping');
    this.hubConnection.on('UserTyping', (senderId?: string) => {
      console.log('🔥 UserTyping EVENT RECEIVED FROM SERVER', senderId);
      callback(senderId);
    });
  }

  onStopTyping(callback: (senderId?: string) => void): void {
    this.stopTypingCallback = callback;
    if (this.hubConnection) {
      this.attachStopTypingListener(callback);
    }
  }

  private attachStopTypingListener(callback: (senderId?: string) => void): void {
    if (!this.hubConnection) return;
    console.log('🎧 Registering UserStoppedTyping listener');
    this.hubConnection.off('UserStoppedTyping');
    this.hubConnection.on('UserStoppedTyping', (senderId?: string) => {
      console.log('🛑 UserStoppedTyping EVENT RECEIVED FROM SERVER', senderId);
      callback(senderId);
    });
  }

  // --- ONLINE / OFFLINE PRESENCE ---

  onUserOnline(callback: (userId: string) => void): void {
    this.userOnlineCallback = callback;
    if (!this.hubConnection) return;
    this.hubConnection.off('UserOnline');
    this.hubConnection.on('UserOnline', callback);
  }

  onUserOffline(callback: (userId: string) => void): void {
    this.userOfflineCallback = callback;
    if (!this.hubConnection) return;
    this.hubConnection.off('UserOffline');
    this.hubConnection.on('UserOffline', callback);
  }

  onUserOnlineStatus(callback: (data: { userId: string; isOnline: boolean }) => void): void {
    this.userOnlineStatusCallback = callback;
    if (!this.hubConnection) return;
    this.hubConnection.off('UserOnlineStatus');
    this.hubConnection.on('UserOnlineStatus', callback);
  }
}
