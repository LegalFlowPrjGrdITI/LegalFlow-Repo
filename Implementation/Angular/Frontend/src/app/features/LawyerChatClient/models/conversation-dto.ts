export interface ConversationDTO {

  userId: string;

  name: string;

  imageUrl: string | null;

  lastMessage: string;

  lastMessageAt: string;

  lastMessageFromMe: boolean;

  unreadCount: number;

  hasAttachments: boolean;
  lastAttachmentFileName: string | null;

}