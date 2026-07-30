export interface ChatMessageResponse {

    id: string;

    senderId: string;

    senderName: string;

    text: string;

    isRead: boolean;

    createdOn: string;

    attachments: MessageAttachmentResponse [];

}

export interface MessageAttachmentResponse  {
id: string;
  fileName: string;
  fileUrl: string;
  contentType: string;
  size: number;
}