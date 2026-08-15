export interface UploadedDocument {
  id: string;
  file: File;
  fileName: string;
  fileSizeMB: number;
  fileType: 'pdf' | 'docx' | 'jpg' | 'png';
  status: 'pending' | 'uploading' | 'completed' | 'error';
  progress: number;
  uploadedAt?: string;
  errorMessage?: string;

  // Editable Metadata Fields (CRUD)
  title: string;
  description: string;
  category: string;
  relatedCase: string;
  tags: string[];
  confidentialityLevel: 'عام' | 'خاص' | 'سري';
}
