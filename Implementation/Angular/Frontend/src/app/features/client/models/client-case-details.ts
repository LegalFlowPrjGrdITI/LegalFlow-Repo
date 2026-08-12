export interface ClientCaseDetails {
  id: string;
  number: string;
  title: string;
  description: string | null;
  type: string;
  riskLevel: string | null;
  status: number;
  startDate: string | null;
  endDate: string | null;
  notes: string | null;

  lawyer: ClientCaseLawyer | null;
  court: ClientCaseCourt | null;

  sessions: ClientCaseSession[];
  claim: ClientCaseClaim | null;
  documents: ClientCaseDocuments;
}

export interface ClientCaseLawyer {
  id: string;
  name: string;
  imageUrl: string | null;
}

export interface ClientCaseCourt {
  id: string;
  name: string;
  location: string | null;
}

export interface ClientCaseSession {
  id: string;
  number: string;
  date: string;
  startAt: string;
  endAt: string;
  notes: string | null;
  title: string;
  type: number;
  location: string | null;
  status: number;
}

export interface ClientCaseClaim {
  id: string;
  subject: string;
  facts: string | null;
  requests: string | null;
  amount: number;
}

export interface ClientCaseDocuments {
  totalCount: number;
  items: ClientCaseDocument[];
}

export interface ClientCaseDocument {
  id: string;
  fileName: string;
  contentType: string;
  fileSize: number;
  isConfidential: boolean;
  createdAt: string;
}
export interface ApiResponse<T> {
  statusCode: number;
  meta: unknown;
  succeeded: boolean;
  message: string;
  errors: unknown;
  errorsBag: unknown;
  data: T;
}