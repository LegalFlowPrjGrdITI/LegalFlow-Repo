export interface EditCaseRequest {
  id: string;
  title: string;
  type: string;
  riskLevel: string;
  status: number;
  startDate: string;
  endDate: string | null;
  notes: string;
  description: string;
}

export interface EditCaseResponse {
  statusCode: number;
  meta: any;
  succeeded: boolean;
  message: string;
  errors: any;
  errorsBag: any;
  data: string;
}