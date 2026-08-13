export enum UserStatus {
  Active = 0,
  Pending = 1,
  Deactivated = 2,
  Suspended = 3
}

export interface Lawyer {
  id: string;
  name: string;
  imageUrl: string | null;
  government: string;
  experienceYears: number;
  rate: number;
  reviewsCount: number;
  status: UserStatus;
  availability: boolean;
  bio: string | null;
  specializations: string[];
}

export interface LawyerResponse {
  data: Lawyer[];
  currentPage: number;
  totalPages: number;
  totalCount: number;
  meta: unknown;
  pageSize: number;
  hasPreviousPage: boolean;
  hasNextPage: boolean;
  messages: string[];
  succeeded: boolean;
}

export interface ChangeStatusResponse {
  statusCode: number;
  meta: unknown;
  succeeded: boolean;
  message: string;
  errors: unknown;
  errorsBag: unknown;
  data: unknown;
}

export interface Qualification {
  name: string;
  location: string;
}

export interface LawyerWorkingHour {
  dayOfWeek: number;
  startTime: string;
  endTime: string;
  isWorking: boolean;
}

export interface LawyerReview {
  clientName: string;
  rate: number;
  comment: string;
  createdAt: string;
}

export interface LawyerDetails {
  id: string;
  name: string;
  imageUrl: string | null;
  email: string;
  phoneNumber: string;
  available: boolean;
  barNumber: string | null;
  experienceYears: number;
  baio: string;
  officeName: string | null;
  govern: string | null;
  officeAddress: string | null;
  officePhone: string | null;
  status: UserStatus;
  specialties: string[];
  qualificationResp: Qualification[];
  lawyerWorkingHoursResponse: LawyerWorkingHour[];
  lawyerReviewResp: LawyerReview[];
}

export interface LawyerDocument {
  id: string;
  fileName: string;
  filePath: string;
  contentType: string;
  fileSize: number;
  documentCategoryName: string | null;
  createdAt: string;
}

export interface LawyerDocumentsResponse {
  statusCode: number;
  meta: unknown;
  succeeded: boolean;
  message: string;
  errors: unknown;
  errorsBag: unknown;
  data: LawyerDocument[];
}