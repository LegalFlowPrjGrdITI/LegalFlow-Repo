export interface DocumentItem {
  id: string;
  name: string;
  type: 'PDF' | 'Word' | 'صور'; // Document type
  tag: string; // e.g., 'عقد', 'مذكرة', 'حكم', 'وثيقة', 'صورة'
  caseName: string; // e.g., 'قضية محمد أحمد'
  date: string; // ISO format or formatted string
  sizeMb: number; // File size in MB
  selected?: boolean;
}

export interface DocumentFilter {
  searchQuery: string;
  selectedTypes: string[];
  selectedCases: string[];
  uploadDate: string | null;
  maxSizeMb: number;
  sortOrder: 'newest' | 'oldest';
  fileTypeCategory: string; // e.g., 'جميع الأنواع'
}