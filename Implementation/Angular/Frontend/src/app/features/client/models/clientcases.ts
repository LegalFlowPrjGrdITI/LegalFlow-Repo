export interface ClientCase {
  id: string;
  number: string;
  title: string;
  description: string;
  type: string;
  riskLevel: string;
  status: number;
  startDate: string;
  endDate: string;
  notes: string | null;
  clientName: string;
  createdByUserName: string;
  courtName: string;
  nextSession: string | null;
  createdByUserId: string;
  createdAt: string;
  updatedAt: string;
}