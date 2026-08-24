export interface ProcessedFile {
  id: string;
  name: string;
  size: string;
  status: 'completed' | 'processing';
  hasIssues: boolean;
  issueSummary?: string;
  /** كل ثغرة مكتشفة كعنصر مستقل */
  issueDetailsKeyValues?: Record<string, any>[];
}
