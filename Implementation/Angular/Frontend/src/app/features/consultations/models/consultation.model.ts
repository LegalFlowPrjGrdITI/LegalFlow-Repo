export enum ConsultationType {
  Written = 0,
  Call = 1,
  Meeting = 2,
  Video = 3
}

export enum ConsultationStatusType {
  Pending = 0,
  Approved = 1,
  Rejected = 2,
  Completed = 3,
  Cancelled = 4,
  NoShow = 5
}

export interface AddConsultationRequest {
  lawyerId: string;
  type: number; // 0, 1, 2, 3
  description?: string;
  preferredDate?: string;
  preferredTime?: string;
  caseId?: string;
  fullName: string;
  phone: string;
  email?: string;
  address?: string;
}

export interface ConsultationListItem {
  id: string;
  lawyerId: string;
  lawyerName: string;
  clientId: string;
  clientName: string;
  type: number;
  status: number;
  price: number;
  description?: string;
  preferredDate?: string;
  preferredTime?: string;
  durationMinutes?: number;
  responseNotes?: string;
  fullName?: string;
  phone?: string;
  email?: string;
  address?: string;
  createdAt: string;
}

export interface RespondToConsultationRequest {
  consultationId: string;
  approve: boolean;
  responseNotes?: string;
}

export interface ConsultationFee {
  id?: string;
  type: number;
  price: number;
  durationMinutes: number;
}
export interface SpecializationDto {
  id?: number | string;
  name?: string;
  title?: string;
}

export interface LawyerDetails {
  name: string;
  officeName: string;
  barNumber: string;
  availability: boolean;
  rate: number;
  experienceYears: number;
  bio?: string;
  qualifications?: string;
  specializations: SpecializationDto[];
}