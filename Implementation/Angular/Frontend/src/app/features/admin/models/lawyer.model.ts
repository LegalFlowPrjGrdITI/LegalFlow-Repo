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