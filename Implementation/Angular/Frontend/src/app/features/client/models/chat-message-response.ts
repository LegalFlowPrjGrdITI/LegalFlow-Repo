import { MessageAttachmentResponse } from "./message-attachment-response";

export interface ChatMessageResponse {
  id: string;
  senderId: string;
  senderName: string;
  text: string | null;
  isRead: boolean;
  createdOn: string;
  attachments: MessageAttachmentResponse[];
}