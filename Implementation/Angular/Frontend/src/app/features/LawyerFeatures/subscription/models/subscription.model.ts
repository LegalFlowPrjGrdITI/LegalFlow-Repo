/** الاشتراك بقى على حاجتين بس: محادثات الـ AI وتحليل المستندات */
export interface SubscriptionPlan {
  id: string;
  name: string;
  price: number;

  dailyAiQuota: number;
  dailyDocumentAnalysisQuota: number;

  isActive: boolean;
  isLawyer: boolean;

  // frontend only
  period?: string;
  features?: string[];
  isPopular?: boolean;
  isCurrent?: boolean;
}

export interface CurrentSubscription {
  planName: string;
  price: number;
  status?: string;
}

/** تفاصيل الاشتراك + الاستهلاك — من Subscription/me/details */
export interface MySubscriptionDetails {
  subscriptionId: string;
  planId: string;
  planName: string;
  price: number;
  isLawyer: boolean;
  isActive: boolean;
  autoRenew: boolean;

  dailyAiQuota: number;
  aiUsedToday: number;
  aiRemainingToday: number;

  dailyDocumentAnalysisQuota: number;
  documentAnalysisUsedToday: number;
  documentAnalysisRemainingToday: number;

  nextResetTimeUtc: string;
}

export interface Invoice {
  id: string;
  invoiceNumber: string;
  amount: number;
  totalAmount: number;
  currency: string;
  status: string;
  issueDate: string;
  paidAt: string | null;
}
