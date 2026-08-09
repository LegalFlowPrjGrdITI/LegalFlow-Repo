export interface ChatLawyerAIRequestDTO {
  conversationId: string | null;
  question: string;
}

export interface ChatLawyerAIResponse {
  answer: string;
}
