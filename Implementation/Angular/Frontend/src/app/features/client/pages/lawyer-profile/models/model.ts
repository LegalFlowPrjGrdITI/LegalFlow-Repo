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

export interface Specialization {
  id: string;
  name: string;
}

export interface LawyerReview {
  clientName: string;
  rate: number;
  comment: string;
  createdAt: Date;
}

export interface LawyerProfileResponse {
  id: string;
  name: string;
  email: string;
  phoneNumber: string;
  barNumber: string;
  experienceYears: number;
  baio: string;
  officeName: string;
  imageUrl?: string;
  available: boolean;
  govern: string;
  officeAddress: string;
  officePhone: string;
  specialties: string[];
  qualificationResp: Qualification[];
  lawyerWorkingHoursResponse: LawyerWorkingHour[];
  rate: number;
  lawyerReviewResp: LawyerReview[];
}
