/** رد Subscription AIUsage/status — الاشتراك بقى على حدّين بس */
export interface UserUsageStatus {
  dailyQuota: number;
  requestsUsedToday: number;
  remainingRequests: number;

  dailyDocumentAnalysisQuota: number;
  documentAnalysisUsedToday: number;
  documentAnalysisRemaining: number;

  nextResetTimeUtc: string;
}
