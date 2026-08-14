export enum UserStatus {
  Active = 0,
  Pending = 1,
  Deactivated = 2,
  Suspended = 3,
}

export interface SubLawyer {
  id: string;
  name: string;
  email: string | null;
  phoneNumber: string | null;
  imageUrl: string | null;
  officeName: string | null;
  officePhone: string | null;
  officeAddress: string | null;
  government: string | null;
  barNumber: string | null;
  availability: boolean;
  rate: number;
  experienceYears: number;
  bio: string | null;
  status: UserStatus;
  createdAt: string;
  temporaryPassword: string | null;
}

export interface SubLawyerPayload {
  name: string;
  email: string;
  phoneNumber: string | null;
  officeName: string | null;
  officePhone: string | null;
  officeAddress: string | null;
  government: string | null;
  barNumber: string;
  rate: number;
  experienceYears: number;
  bio: string | null;
  availability: boolean;
  resetPassword: boolean;
}

export interface PaginatedData<T> {
  data: T[];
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

export interface ApiResponse<T> {
  statusCode: number;
  meta: unknown;
  succeeded: boolean;
  message: string;
  errors: string[] | null;
  errorsBag: Record<string, string[]> | null;
  data: T;
}

export type SubLawyerListResponse = ApiResponse<PaginatedData<SubLawyer>>;
export type SubLawyerCreateResponse = ApiResponse<SubLawyer>;
export type SubLawyerActionResponse = ApiResponse<string>;
