import { MessageRole } from '../enums/message-role-chatAI.enum';
import { MessageType } from '../enums/message-type-chatAI.enum';

export interface ConversationMessageLawyerIdDTO {
  id: string;
  role: MessageRole;
  content: string;
  createdAt: string;
  filePath: string;
  type: MessageType;

  isTyping?: boolean;
}
