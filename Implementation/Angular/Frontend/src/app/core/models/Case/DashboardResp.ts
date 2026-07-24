export interface DashboardResponse {
  data: CaseItem[];
  currentPage: number;
  totalPages: number;
  totalCount: number;
  meta: unknown | null;
  pageSize: number;
  hasPreviousPage: boolean;
  hasNextPage: boolean;
  messages: string[];
  succeeded: boolean;
}

export interface CaseItem {
  id: string;
  number: string;
  title: string;
  description: string;
  type: string;
  riskLevel: string;
  status: number;
  startDate: string;
  endDate: string | null;
  notes: string | null;
  clientName: string | null;
  createdByUserId: string;
  createdAt: string;
  updatedAt: string | null;
}