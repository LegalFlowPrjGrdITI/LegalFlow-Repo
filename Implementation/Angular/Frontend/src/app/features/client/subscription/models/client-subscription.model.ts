export interface SubscriptionPlan {

  id: number;

  name: string;

  price: number;

  period: string;

  features: string[];

  isCurrent?: boolean;

  isPopular?: boolean;

}



export interface CurrentSubscription {

  planName: string;

  price: number;

  period: string;

  status: string;

  renewalDate?: string;

}



export interface Invoice {

  id: number;

  invoiceNumber: string;

  date: string;

  amount: number;

  status: string;

}