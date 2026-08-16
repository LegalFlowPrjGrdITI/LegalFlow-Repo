export enum ConsultationType {
  Written = 0,
  Call = 1,
  Meeting = 2,
  Video = 3,
}

export enum ConsultationStatusType {
  Pending = 0,
  Approved = 1,
  Rejected = 2,
  Completed = 3,
  Cancelled = 4,
  NoShow = 5,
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
export interface ConsultationAttachment {
  id: string;
  fileName: string;
  filePath: string;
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
  lawyerNotes?: string;
  fullName?: string;
  phone?: string;
  email?: string;
  address?: string;
  createdAt: string;
  attachments?: ConsultationAttachment[];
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
  id?: string;
  name: string;
  imageUrl?: string;
  officeName?: string;
  barNumber?: string;
  availability: boolean;
  rate?: number;
  officePhone?: string;
  officeAddress?: string;
  experienceYears?: number;
  bio?: string;
  government?: string;
  specializationNames: string[];
  qualifications: string[];
  specializations?: SpecializationDto[];
}
export interface RawLawyerDetailsResponse {
  id?: string;
  name: string;
  email?: string;
  phoneNumber?: string;
  available: boolean;
  barNumber?: string;
  experienceYears?: number;
  baio?: string;
  officeName?: string;
  govern?: string;
  officeAddress?: string;
  officePhone?: string;
  specialties?: string[];
  qualificationResp?: { name?: string; location?: string }[];
}
export interface UpdateConsultationStatusRequest {
  consultationId: string;
  status: number; // 3 = Completed, 4 = Cancelled, 5 = NoShow
}
