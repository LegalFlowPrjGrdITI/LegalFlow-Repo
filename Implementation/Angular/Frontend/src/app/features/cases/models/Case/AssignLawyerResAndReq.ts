export interface AssignLawyerRequest {
  caseId: string;
  lawyerId: string;
  notes: string;
}

export interface AssignLawyerResponse {
  statusCode: number;
  meta: any;
  succeeded: boolean;
  message: string;
  errors: any;
  errorsBag: any;
  data: string;
}