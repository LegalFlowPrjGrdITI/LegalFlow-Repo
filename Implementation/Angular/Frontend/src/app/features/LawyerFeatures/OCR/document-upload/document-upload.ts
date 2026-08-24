import { Component, OnInit, ViewChild, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';

import { NgIcon, provideIcons } from '@ng-icons/core';
import {
  lucideAlertTriangle,
  lucideArrowLeft,
  lucideBrainCircuit,
  lucideBriefcase,
  lucideFileCheck,
  lucideFileText,
  lucideRotateCcw, // تم إضافة أيقونة الريسيت
  lucideSend,
} from '@ng-icons/lucide';
import { FileUpload } from '../../../../shared/ui/file-upload/file-upload';
import { ToastService } from '../../../../shared/ui/toast/toast.service';
import { DocumentCategoryDTO } from '../../CaseManagement/Models/documentCategory.dto';
import { DocumentCategoryService } from '../../CaseManagement/Services/documentCategory.service';
import { DocumentAnalysisService } from '../services/legal-rag.service';
import { AiUsageBar } from '../../../../shared/components/ai-usage-bar/ai-usage-bar';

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
  imports: [FormsModule, FileUpload, NgIcon, AiUsageBar],
  providers: [
    provideIcons({
      lucideFileText,
      lucideBrainCircuit,
      lucideSend,
      lucideAlertTriangle,
      lucideArrowLeft,
      lucideFileCheck,
      lucideBriefcase,
      lucideRotateCcw,
    }),
  ],
  templateUrl: './document-upload.html',
  styleUrls: ['./document-upload.css'],
})
export class DocumentUploadComponent implements OnInit {
  @ViewChild('usageBar') usageBar?: AiUsageBar;

  private readonly STORAGE_KEY = 'processed_legal_documents';

  private readonly _toast = inject(ToastService);
  private readonly router = inject(Router);
  private readonly analysisService = inject(DocumentAnalysisService);
  private readonly docCategoryService = inject(DocumentCategoryService);

  readonly selectedFiles = signal<File[]>([]);
  readonly aiNotes = signal<string>('');
  readonly selectedCategory = signal<string>('');
  readonly categories = signal<DocumentCategoryDTO[]>([]);
  readonly isSendingToAi = signal<boolean>(false);

  readonly processedFilesList = signal<ProcessedFile[]>([]);

  ngOnInit(): void {
    this.loadDocumentCategories();
    this.loadProcessedFilesFromStorage(); // استرجاع البيانات عند بدء الصفحة
  }

  // ----------------------------- LocalStorage Handlers -----------------------------
  private loadProcessedFilesFromStorage(): void {
    const savedData = localStorage.getItem(this.STORAGE_KEY);
    if (savedData) {
      try {
        this.processedFilesList.set(JSON.parse(savedData));
      } catch (error) {
        console.error('Error parsing stored processed files:', error);
      }
    }
  }

  private saveProcessedFilesToStorage(files: ProcessedFile[]): void {
    localStorage.setItem(this.STORAGE_KEY, JSON.stringify(files));
  }

  // ----------------------------- Reset Handler -----------------------------
  resetAllData(): void {
    this.selectedFiles.set([]);
    this.aiNotes.set('');
    this.selectedCategory.set('');
    this.processedFilesList.set([]);
    localStorage.removeItem(this.STORAGE_KEY);
    this._toast.show('تم إعادة ضبط النموذج ومسح البيانات المحفوظة بنجاح', 'success');
  }

  // ----------------------------- Load document Categories -----------------------------
  loadDocumentCategories() {
    this.docCategoryService.getAllDocumentCategory().subscribe({
      next: (response) => {
        if (response.succeeded) {
          this.categories.set(response.data);
        } else {
          console.error('Failed to load document categories:', response.message);
        }
      },
      error: (error) => {
        console.error('Error loading document categories:', error);
      },
    });
  }

  onFilesSelected(files: File[]): void {
    this.selectedFiles.set(files);
  }
  sendToAi(): void {
    const files = this.selectedFiles();

    if (!files.length) {
      this._toast.show('برجاء اختيار ملف واحد على الأقل أولاً', 'error');
      return;
    }

    if (!this.selectedCategory()) {
      this._toast.show('برجاء اختيار تصنيف التحليل القانوني', 'error');
      return;
    }

    this.isSendingToAi.set(true);
    const fileToUpload = files[0];

    this.analysisService
      .analyzeDocument(fileToUpload, this.selectedCategory(), this.aiNotes())
      .subscribe({
        next: (res) => {
          this.isSendingToAi.set(false);
          this.usageBar?.refresh();

          if (res.succeeded) {
            const newProcessedFile: ProcessedFile = {
              id: `doc-${Date.now()}`,
              name: fileToUpload.name,
              size: `${(fileToUpload.size / (1024 * 1024)).toFixed(2)} ميجا`,
              status: 'completed',
              hasIssues: res.data.hasIssues,
              issueSummary: res.data.issueSummary,
              issueDetailsKeyValues: res.data.details ?? [],
            };

            this.processedFilesList.update((list) => {
              const updatedList = [newProcessedFile, ...list];
              this.saveProcessedFilesToStorage(updatedList);
              return updatedList;
            });

            this.selectedFiles.set([]);
            this.aiNotes.set('');
            this._toast.show('تم تحليل المستند واكتشاف الثغرات بنجاح!', 'success');
          } else {
            // معالجة إذا أرجعت الـ API استجابة 200 ولكن Succeeded = false
            this._toast.show(res.message || 'تعذر تحليل المستند.', 'error', 6000);
          }
        },
        error: (err: Error) => {
          this.isSendingToAi.set(false);
          this.usageBar?.refresh();
          // عرض الرسالة المستخرجة من الـ Pipeline (الكوتة أو غيرها)
          const errorMsg = err.message || 'حدث خطأ أثناء معالجة الملف';
          this._toast.show(errorMsg, 'error', 6000);
        },
      });
  }
  viewIssueDetails(file: ProcessedFile): void {
    this.router.navigate(['/lawyer/ocr/issue-detail'], {
      state: { data: file.issueDetailsKeyValues },
    });
  }
}

// prompt :

// 1-

// أنت مستشار قانوني ومحلل عقود وخبير في اكتشاف الثغرات والشروط الباطلة في العقود.
// مهمتك هي إجراء فحص قانوني دقيق وعميق لعقد الإيجار السكني المرفق، واكتشاف كافة الثغرات والشروط المجحفة والتناقضات بين البنود بناءً على القوانين المدنية المعمول بها والمرجعيات المرفقة داخل [Qdrant Context].

// قم بالتركيز على النقاط والتحليلات التالية:

// 1. فحص بند "فسخ العقد وقطع المرافق":
// - استخرج مدى بطلان شرط الدخول الجبري للعين المؤجرة، وقطع المياه والكهرباء، والتحفظ على المنقولات دون حكم قضائي أو إعذار رسمي.
// - بين مدى مخالفته لقواعد حظر اقتطاع الحق بالذات وقواعد الحيازة وضمان الانتفاع بالعين.

// 2. فحص بند "التنازل والإكراه / التجديد":
// - رصد التناقض الصريح والواضح بين بند "التزامات المستأجر" (الذي يحظر التأجير من الباطن أو التنازل) وبين بند "الشروط الإضافية" (الذي يبيح التنازل والتأجير من الباطن دون موافقة المؤجر).
// - تحليل مخاطر شرط "التجديد التلقائي لأجل غير مسمى" ومدى تأثيره على إعادة تكييف العقد أو إنهائه.

// 3. فحص بند "صيانة العين المؤجرة":
// - المقارنة بين بند "التزامات المؤجر" (الذي يلزمه بالصيانة الجسيمة والأساسات) وبين بند "الشروط الإضافية" (الذي يحمل المستأجر كافة الترميمات الجسيمة والضرورية دون الرجوع على المؤجر).
// - بيان الإجحاف والتناقض الجوهري بين البندين.

// 4. الاستناد القانوني والصياغة البديلة:
// - ربط كل ثغرة بالمادة القانونية المناسبة من القانون المدني (مثل المادتين 567 و 586 للترميمات والصيانة، والمادة 563 لتنبيه الإخلاء وقواعد الحيازة).
// - تقديم صياغة قانونية متوازنة وبديلة تعيد التوازن العادي بين المؤجر والمستأجر.

// [تعليمات الإخراج القياسية]:
// يجب إرجاع النتيجة حصراً بصيغة JSON بالتنسيق المحدد بدقة ليعبر عن الثغرات والتناقضات والحلول المقترحة.

// -----------------------------

// 2-

// قم بمسح ومراجعة عقد الإيجار السكني المرفق بدقة، واكتشف كافة الثغرات القانونية والشروط الباطلة أو المتناقضة، مع التركيز على النقاط التالية:

// 1. فحص بند "فسخ العقد وقطع المرافق": تحقق من مدى قانونية شرط قطع المياه والكهرباء، ودخول العين المؤجرة جبرياً، والتحفظ على المنقولات دون حكم قضائي ومدى مخالفته للشرعية والقانون المدني.
// 2. فحص بند "التنازل والإكراه/التجديد": استخرج التناقض الصريح بين حظر التأجير من الباطن في التزامات المستأجر وبين تجويزه في الشروط الإضافية، ومدى خطورة شرط "التجديد التلقائي لأجل غير مسمى".
// 3. فحص بند "صيانة العين المؤجرة": قارن بين التزامات المؤجر والمستأجر بشأن الترميمات الجسيمة والأساسية للعين ومدى إجحافها بأحد الطرفين.
// 4. استخرج المادة القانونية المخالفة لكل ثغرة من واقع القوانين المرفقة في Qdrant، وقدم التوصيات والصياغة البديلة المحكمة لحماية حقوق الطرفين.
