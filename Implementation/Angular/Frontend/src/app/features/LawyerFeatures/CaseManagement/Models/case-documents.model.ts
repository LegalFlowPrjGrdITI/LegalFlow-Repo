export interface CaseDocumentResponse {
  id: string;
  fileName: string;
  extention: string;
  filePath: string;
  caseName: string;
  fileSize: number;
  documentCategoryName: string | null;
  createdAt: string;
  selected?: boolean;
}

export interface DocumentFilterParams {
  pageIndex?: number;
  pageSize?: number;
  searchQuery?: string;
  selectedTypes?: string[];
  selectedDate?: string;
  categoryName?: string;
  sortOrder?: string;
}
