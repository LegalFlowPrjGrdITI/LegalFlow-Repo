
export interface UserUsageStatus {
  dailyQuota: number;
  requestsUsedToday: number;
  remainingRequests: number;
  maxFileSizeInBytes: number;
  storageLimitInBytes: number;
  usedStorageInBytes: number;
  nextResetTimeUtc: string;
}