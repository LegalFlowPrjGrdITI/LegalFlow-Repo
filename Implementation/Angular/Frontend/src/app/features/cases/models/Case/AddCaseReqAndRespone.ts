export interface AddCaseRequest {
  title: string;
  type: string;
  riskLevel: string;
  status: number|null;
  startDate: string;
  endDate?: string | null;
  notes: string;
  description: string;
}

export interface CaseResponseData {
  id: string;
  number: string;
  title: string;
  description: string;
  type: string;
  riskLevel: string;
  status: number;
  startDate: string;
  endDate: string | null;
  notes: string;
  clientName: string | null;
  createdByUserId: string;
  createdAt: string;
  updatedAt: string | null;
}

export interface AddCaseResponse {
  statusCode: number;
  meta: any;
  succeeded: boolean;
  message: string;
  errors: any;
  errorsBag: any;
  data: CaseResponseData;
}