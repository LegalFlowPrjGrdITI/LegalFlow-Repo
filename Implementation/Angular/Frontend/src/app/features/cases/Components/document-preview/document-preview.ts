import { Component } from '@angular/core';

interface AiSuggestion {
  id: number;
  title: string;
  description: string;
}

@Component({
  selector: 'app-document-preview',
  standalone:true,
  imports:[],
  templateUrl: './document-preview.html',
  styleUrls: ['./document-preview.css'],
})
export class DocumentPreview {
  // Document Statistics

  wordCount = 1247;
  pageCount = 3;
  attachmentsCount = 2;

  // AI Suggestions

  suggestions: AiSuggestion[] = [
    {
      id: 1,
      title: 'إضافة مادة قانونية',
      description: 'اقتراح إضافة المادة ١٦٣ من القانون المدني لدعم الحيثيات القانونية.',
    },
    {
      id: 2,
      title: 'تعزيز الحجة',
      description: 'يمكن تقوية الحجة بإضافة سوابق قضائية مشابهة.',
    },
    {
      id: 3,
      title: 'تحسين الصياغة',
      description: 'تحسين بعض الفقرات لتصبح أكثر وضوحاً واحترافية.',
    },
    {
      id: 4,
      title: 'إضافة طلب',
      description: 'اقتراح إضافة طلب احتياطي في نهاية المستند.',
    },
  ];

  // Actions

  editData(): void {
    console.log('Edit Data');
  }

  exportDocument(): void {
    console.log('Export Document');
  }

  goBack(): void {
    console.log('Back');
  }

  applySuggestion(item: AiSuggestion): void {
    console.log('Apply Suggestion:', item);
  }
}
