export enum ConversationMode {
  Global = 1,
  CurrentDocument = 2,
  Case = 3,
}

export enum MessageRole {
  User = 1,
  Assistant = 2,
  System = 3,
}

export enum MessageType {
  Text = 1,
  Image = 2,
  File = 3,
  Voice = 4,
  System = 5,
}

export interface ClientAnalysisFindingDto {
  clauseTitle: string;
  issueDescription: string;
  recommendation: string;
  riskLevel: number;
}

export interface ClientChatMessageDto {
  id: string;
  role: MessageRole;
  type: MessageType;
  content: string;
  filePath?: string;
  createdAt: Date | string;
  findings: ClientAnalysisFindingDto[];
}

export interface ConversationClientAIDto {
  id: string;
  title: string;
  conversationMode: ConversationMode;
  currentDocumentId?: string;
  messages: ClientChatMessageDto[];
}

export interface CreateConversationCommand {
  title: string;
  conversationMode: ConversationMode;
  documentId?: string;
}

export interface SendChatMessageCommand {
  conversationId: string;
  userMessage: string;
}
export interface ConversationSummaryDto {
  id: string;
  title: string;
  conversationMode: number;
  currentDocumentId?: string;
  createdAt: Date | string;
  lastMessageSnippet?: string;
}