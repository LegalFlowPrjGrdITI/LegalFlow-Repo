import { ConversationMessageLawyerIdDTO } from '../Models/conversation-messages.model';
import { MessageRole } from '../enums/message-role-chatAI.enum';
import { MessageType } from '../enums/message-type-chatAI.enum';

export class ChatMessageFactory {
  static createUserMessage(
    content: string,
    filePath: string = '',
    hasFile: boolean = false,
  ): ConversationMessageLawyerIdDTO {
    return {
      id: crypto.randomUUID(),
      role: MessageRole.User,
      content,
      filePath,
      type: hasFile ? MessageType.File : MessageType.Text,
      createdAt: new Date().toISOString(),
    };
  }

  static createTypingMessage(): ConversationMessageLawyerIdDTO {
    return {
      id: crypto.randomUUID(),
      role: MessageRole.Assistant,
      content: '',
      filePath: '',
      type: MessageType.Text,
      createdAt: new Date().toISOString(),
      isTyping: true,
    };
  }

  static createAssistantMessage(
    content: string,
    filePath: string = '',
  ): ConversationMessageLawyerIdDTO {
    return {
      id: crypto.randomUUID(),
      role: MessageRole.Assistant,
      content,
      filePath,
      type: MessageType.Text,
      createdAt: new Date().toISOString(),
      isTyping: false,
    };
  }

  static replaceTypingMessage(
    typingMessage: ConversationMessageLawyerIdDTO,
    answer: string,
  ): ConversationMessageLawyerIdDTO {
    return {
      ...typingMessage,
      content: answer,
      isTyping: false,
    };
  }
}
