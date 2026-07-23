import { Component, signal, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';

import { NgIcon, provideIcons } from '@ng-icons/core';
import { 
  lucideScale, lucideLayoutDashboard, lucideBriefcase, lucideFileText, 
  lucideBrainCircuit, lucideCalendar, lucideSettings, lucideSearch, 
  lucideBell, lucideChevronDown, lucideSend, lucideAlertTriangle, 
  lucideArrowLeft, lucideMenu, lucideX, lucideFileCheck
} from '@ng-icons/lucide';
import { FileUpload } from '../../../shared/ui/file-upload/file-upload'; //[cite: 1]

export interface ProcessedFile {
  id: string;
  name: string;
  size: string;
  status: 'completed' | 'processing';
  hasIssues: boolean;
  issueSummary?: string;
  issueDetailsKeyValues?: Record<string, any>;
}

@Component({
  selector: 'app-document-upload',
  standalone: true,
  imports: [FormsModule, FileUpload, NgIcon], 
  providers: [
    provideIcons({ 
      lucideScale, lucideLayoutDashboard, lucideBriefcase, lucideFileText, 
      lucideBrainCircuit, lucideCalendar, lucideSettings, lucideSearch, 
      lucideBell, lucideChevronDown, lucideSend, lucideAlertTriangle, 
      lucideArrowLeft, lucideMenu, lucideX, lucideFileCheck
    })
  ],
  templateUrl: './document-upload.html',
  styleUrls: ['./document-upload.css']
})
export class DocumentUploadComponent {
  private readonly router = inject(Router);

  readonly selectedFiles = signal<File[]>([]);
  readonly aiNotes = signal<string>('');
  readonly isSendingToAi = signal<boolean>(false);

  readonly processedFilesList = signal<ProcessedFile[]>([
    {
      id: 'doc-101',
      name: 'عقد_ايجار_سكني.pdf',
      size: '2.3 ميجا',
      status: 'completed',
      hasIssues: true,
      issueSummary: 'البند رقم 5 قد يكون مخالفاً للمادة 558 من القانون المدني',
      issueDetailsKeyValues: {
        "عنوان المشكلة": "عدم وضوح آلية فض النزاعات وشرط الزيادة السنوية",
        "تاريخ الاكتشاف": "15 مارس 2026",
        "نوع المستند": "عقد إيجار عقار",
        "درجة الخطورة": "عالية",
        "الوصف التفصيلي": "العقد يتضمن شرط زيادة سنوية بنسبة 20% دون إشعار مسبق مع غياب بند واضح لفض النزاعات.",
        "المادة القانونية المخالفة": "المادة 558 من القانون المدني",
        "التأثير المحتمل": "تعقيدات قانونية في حال النزاع وبطلان جزئي للبند",
        "الحلول المقترحة": "إعادة صياغة البند لتحديد نسبة الزيادة بحد أقصى مسبق مع إضافة بند فض النزاعات"
      }
    },
    {
      id: 'doc-102',
      name: 'محضر_جلسة_صلح.docx',
      size: '1.1 ميجا',
      status: 'completed',
      hasIssues: false,
      issueSummary: 'لم يتم اكتشاف مشكلات قانونية حرجة',
      issueDetailsKeyValues: {
        "عنوان المشكلة": "مراجعة شكلية فقط",
        "تاريخ الاكتشاف": "10 مارس 2026",
        "نوع المستند": "محضر صلح",
        "درجة الخطورة": "منخفضة",
        "الوصف التفصيلي": "المستند مكتمل الأركان الشكليّة ولا يحتوي على مخالفات صريحة."
      }
    }
  ]);

  onFilesSelected(files: File[]): void {
    this.selectedFiles.set(files);
  }

  sendToAi(): void {
    const currentFiles = this.selectedFiles();
    
    if (!currentFiles.length) {
      alert('برجاء اختيار ملف واحد على الأقل أولاً');
      return;
    }

    this.isSendingToAi.set(true);

    const formData = new FormData();
    currentFiles.forEach((file) => formData.append('files', file));
    formData.append('notes', this.aiNotes());

    console.log('Sending Payload to AI Backend:', {
      files: currentFiles,
      notes: this.aiNotes()
    });

    setTimeout(() => {
      this.isSendingToAi.set(false);
      alert('تم إرسال المستندات والملاحظات للـ AI بنجاح!');
      this.selectedFiles.set([]);
      this.aiNotes.set('');
    }, 1500);
  }

  viewIssueDetails(file: ProcessedFile): void {
    this.router.navigate(['ocr/issue-detail'], { 
      state: { data: file.issueDetailsKeyValues } 
    });
  }
}