export interface AssignClientRequest {
  caseId: string;
  clientId: string;
}

export interface AssignClientResponse {
  statusCode: number;
  meta: any;
  succeeded: boolean;
  message: string;
  errors: any;
  errorsBag: any;
  data: string;
}