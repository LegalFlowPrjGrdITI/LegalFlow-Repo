export interface LawyerSearch {
  id: string;
  name: string;
  imageUrl: string | null;
  government: string;
  experienceYears: number;
  rate: number;
  reviewsCount: number;
  availability: boolean;
  bio: string | null;
  specializations: string[];
}