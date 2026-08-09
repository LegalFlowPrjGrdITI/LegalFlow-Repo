import { Injectable, computed, signal } from '@angular/core';
import { ConversationLawyerChatAIDTO } from '../Models/ConversationsLawyerChatAI.model';
import { ConversationMessageLawyerIdDTO } from '../Models/conversation-messages.model';

@Injectable({
  providedIn: 'root',
})
export class ChatStateService {
  // =========================
  // Signals
  // =========================

  readonly conversations = signal<ConversationLawyerChatAIDTO[]>([]);

  readonly messages = signal<ConversationMessageLawyerIdDTO[]>([]);

  readonly loading = signal(false);

  readonly selectedConversationId = signal('');

  readonly selectedFile = signal<File | null>(null);

  readonly canSend = computed(() => {
    return !!this.selectedFile();
  });

  // =========================
  // Conversation
  // =========================

  setConversations(conversations: ConversationLawyerChatAIDTO[]): void {
    this.conversations.set(conversations);
  }

  addConversation(conversation: ConversationLawyerChatAIDTO): void {
    this.conversations.update((list) => [conversation, ...list]);
  }

  removeConversation(id: string): void {
    this.conversations.update((list) => list.filter((conversation) => conversation.id !== id));

    if (this.selectedConversationId() === id) {
      this.selectedConversationId.set('');
      this.clearMessages();
    }
  }

  updateConversation(id: string, changes: Partial<ConversationLawyerChatAIDTO>): void {
    this.conversations.update((list) =>
      list.map((conversation) =>
        conversation.id === id ? { ...conversation, ...changes } : conversation,
      ),
    );
  }

  selectConversation(id: string): void {
    this.selectedConversationId.set(id);
  }

  // =========================
  // Messages
  // =========================

  setMessages(messages: ConversationMessageLawyerIdDTO[]): void {
    this.messages.set(messages);
    console.log('Message conversation :', this.messages());
  }

  addMessage(message: ConversationMessageLawyerIdDTO): void {
    this.messages.update((messages) => [...messages, message]);
  }

  addMessages(messages: ConversationMessageLawyerIdDTO[]): void {
    this.messages.update((current) => [...current, ...messages]);
  }

  replaceMessage(id: string, updatedMessage: ConversationMessageLawyerIdDTO): void {
    this.messages.update((messages) =>
      messages.map((message) => (message.id === id ? updatedMessage : message)),
    );
  }

  updateMessage(id: string, changes: Partial<ConversationMessageLawyerIdDTO>): void {
    this.messages.update((messages) =>
      messages.map((message) => (message.id === id ? { ...message, ...changes } : message)),
    );
  }

  clearMessages(): void {
    this.messages.set([]);
  }

  // =========================
  // File
  // =========================

  setSelectedFile(file: File | null): void {
    this.selectedFile.set(file);
  }

  clearSelectedFile(): void {
    this.selectedFile.set(null);
  }

  // =========================
  // Loading
  // =========================

  startLoading(): void {
    this.loading.set(true);
  }

  stopLoading(): void {
    this.loading.set(false);
  }

  // =========================
  // Reset
  // =========================

  reset(): void {
    this.conversations.set([]);
    this.messages.set([]);
    this.loading.set(false);
    this.selectedConversationId.set('');
    this.selectedFile.set(null);
  }
}
