export interface ProcessedFile {
  id: string;
  name: string;
  size: string;
  status: 'completed' | 'processing';
  hasIssues: boolean;
  issueSummary?: string;
  issueDetailsKeyValues?: Record<string, any>;
}
