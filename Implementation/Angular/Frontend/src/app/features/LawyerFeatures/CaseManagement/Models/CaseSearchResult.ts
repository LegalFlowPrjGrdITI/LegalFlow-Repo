export interface CaseSearchResult {
  caseId: string;
  caseNumber: string;
  caseTitle: string;
  caseStatus: string;
  courtName: string;
  matchingScore: number;
  matchedSnippet: string;
  matchedSourceType: string;
}
