export interface SubscriptionPlan {
  id: string;
  name: string;
  price: number;

  dailyAiQuota: number;
  maxFileSizeInBytes: number;
  storageLimitInBytes: number;

  isActive: boolean;
  isLawyer: boolean;

  // frontend only
  period?: string;
  features?: string[];
  isPopular?: boolean;
}



export interface CurrentSubscription {
  planName: string;
  price: number;
  status: string;
}



export interface Invoice {
  id: number;
  invoiceNumber: string;
  date: string;
  amount: number;
  status: string;
}