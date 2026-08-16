export interface ClientCase {
  id: string;
  number: string;
  title: string;
  description: string;
  type?: string | number;
  riskLevel: string;
  status: number;
  startDate: string;
  endDate: string;
  notes: string | null;
  caseType?: string;
  clientName: string;
  createdByUserName: string;
  courtName: string;
  nextSession: string | null;
  createdByUserId: string;
  createdAt: string;
  updatedAt: string;
  caseNumber?: string;
}
