export interface LawyerSearchParams {
  search?: string;
  government?: string;
  specializationId?: string;
  minExperience?: number;
  maxExperience?: number;
  minRate?: number;
  maxRate?: number;
  availability?: boolean;
  sortBy?: number;
  pageNumber?: number;
  pageSize?: number;
}