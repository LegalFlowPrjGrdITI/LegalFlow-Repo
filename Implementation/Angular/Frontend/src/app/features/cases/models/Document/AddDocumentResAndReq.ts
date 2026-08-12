export interface AddDocumentRequest {
  categoryId?: string;
  caseId: string;
  sessionId?: string;
  consultationId?: string;
  file: File;
}


export interface AddDocumentRequestWithConfidential extends AddDocumentRequest {
  
  isConfidential: boolean;
}

export interface AddDocumentResponse {
  statusCode: number;
  meta: any;
  succeeded: boolean;
  message: string;
  errors: any;
  errorsBag: any;
  data: string;
}


