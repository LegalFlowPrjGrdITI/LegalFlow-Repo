export interface DocumentAnalysisDTO {
  hasIssues: boolean;
  issueSummary: string;
  details?: Record<string, any>[];
  supportingChunks: string[];
}
