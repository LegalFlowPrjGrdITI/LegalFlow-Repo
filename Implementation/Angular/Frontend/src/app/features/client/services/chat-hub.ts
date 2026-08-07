import { inject, Injectable } from '@angular/core';
import * as signalR from '@microsoft/signalr';

import { ChatMessageResponse } from '../models/chat-message-response';
import { TokenStorageService } from '../../auth/services/token-storage.service';
@Injectable({
  providedIn: 'root',
})
export class ChatHubService {
  private hubConnection?: signalR.HubConnection;

    private readonly tokenStorage = inject(TokenStorageService);

  async startConnection(): Promise<void> {
    if (this.hubConnection && this.hubConnection.state === signalR.HubConnectionState.Connected)
      return;
console.log(this.tokenStorage.get());
    this.hubConnection = new signalR.HubConnectionBuilder()
      .withUrl(`https://localhost:7081/hubs/chat`, {
        accessTokenFactory: () => this.tokenStorage.get() ?? '',
      })
      .withAutomaticReconnect()
      .build();

    this.hubConnection.onclose((error :any) => {
      console.log('Disconnected', error);
    });

    this.hubConnection.onreconnecting(() => {
      console.log('Reconnecting...');
    });

    this.hubConnection.onreconnected(() => {
      console.log('Connected Again');
    });

    await this.hubConnection.start();
    console.log('SignalR Connected');
  }

  stopConnection(): Promise<void> {
    return this.hubConnection?.stop() ?? Promise.resolve();
  }

  onReceiveMessage(callback: (message: ChatMessageResponse) => void): void {
    this.hubConnection?.off('ReceiveMessage');
    this.hubConnection?.on('ReceiveMessage', callback);
  }

  onChatListUpdated(callback: () => void): void {
    this.hubConnection?.off('ChatListUpdated');
    this.hubConnection?.on('ChatListUpdated', callback);
  }
  typing(receiverId: string) {
    return this.hubConnection?.invoke('Typing', receiverId);
  }

  stopTyping(receiverId: string) {
    return this.hubConnection?.invoke('StopTyping', receiverId);
  }
  onTyping(callback: () => void) {
    this.hubConnection?.off('UserTyping');

    this.hubConnection?.on('UserTyping', callback);
  }

  onStopTyping(callback: () => void) {
    this.hubConnection?.off('UserStoppedTyping');

    this.hubConnection?.on('UserStoppedTyping', callback);
  }
onMessagesRead(callback: (conversationUserId: string) => void): void {
  if (!this.hubConnection) {
    console.warn("⚠️ Hub connection not initialized yet!");
    return;
  }
  console.log("✅ MessagesRead Listener Registered Successfully");
  this.hubConnection.off('MessagesRead');
  this.hubConnection.on('MessagesRead', callback);
}
}
