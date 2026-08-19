export interface LawyersList {
  id: string;
  name: string;
  availability: boolean;
  rate: number;
  experienceYears: number;
  specializations: string[];
  supervisorLawyerId: string | null;
  isSupervisor: boolean;
}

export interface LawyersListResponse {
  statusCode: number;
  meta: any;
  succeeded: boolean;
  message: string;
  errors: any;
  errorsBag: any;
  data: LawyersList[];
}