import { MessageRole } from '../enums/message-role-chatAI.enum';

export interface ConversationMessageLawyerIdDTO {
  id: string;
  role: MessageRole;
  content: string;
  createdAt: string;

  isTyping?: boolean;
}
