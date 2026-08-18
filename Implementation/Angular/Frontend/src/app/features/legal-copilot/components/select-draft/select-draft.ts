import { CommonModule } from '@angular/common';
import {
    ChangeDetectorRef,
    Component,
    computed,
    ElementRef,
    HostListener,
    inject,
    NgZone,
    OnInit,
    signal,
} from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { NgIconComponent, provideIcons } from '@ng-icons/core';
import {
    lucideAlertTriangle,
    lucideFileText,
    lucideSearch,
    lucideTrash2,
    lucideUpload,
} from '@ng-icons/lucide';
import { ToastService } from '../../../../shared/ui/toast/toast.service';
import { DocumentCategoryDTO } from '../../../LawyerFeatures/CaseManagement/Models/documentCategory.dto';
import { DocumentCategoryService } from '../../../LawyerFeatures/CaseManagement/Services/documentCategory.service';
import {
    DocumentListItem,
    DocumentService,
} from '../../../LawyerFeatures/Services/document.service';

interface UploadedFileItem {
  file: File;
  icon: string;
}

@Component({
  selector: 'app-select-draft',
  standalone: true,
  imports: [CommonModule, FormsModule, NgIconComponent],
  providers: [
    provideIcons({
      lucideUpload,
      lucideTrash2,
      lucideFileText,
      lucideSearch,
      lucideAlertTriangle,
    }),
  ],

  templateUrl: './select-draft.html',
  styleUrl: './select-draft.css',
})
export class SelectDraft implements OnInit {
  constructor(
    private ngZone: NgZone,
    private cdr: ChangeDetectorRef,
  ) {}

  private readonly _toast = inject(ToastService);
  private readonly _documentService = inject(DocumentService);
  private readonly router = inject(Router);
  private readonly route = inject(ActivatedRoute);
  private readonly elementRef = inject(ElementRef);
  private readonly docCategoryService = inject(DocumentCategoryService);

  documentCategories = signal<DocumentCategoryDTO[]>([]);
  myDocuments = signal<DocumentListItem[]>([]);
  isLoading = signal(false);

  isDragOver = false;
  uploadedFiles: UploadedFileItem[] = [];
  hint = 'PDF, DOCX, PNG, JPG (الحد الأقصى 10MB)';

  searchQuery = signal('');
  isDropdownOpen = signal(false);
  selectedDocId = signal<string>('');
  selectedDocCatId = signal<string>('');

  filteredDocuments = computed(() => {
    const query = this.searchQuery().trim().toLowerCase();
    if (!query) return this.myDocuments();

    return this.myDocuments().filter((doc) =>
      (doc.fileName || 'مستند بدون عنوان').toLowerCase().includes(query),
    );
  });

  ngOnInit(): void {
    this.loadDocumentCategories();
  }
  loadDocuments(): void {
    this._documentService.getMyDocuments(this.selectedDocCatId()).subscribe((res) => {
      if (res.succeeded) this.myDocuments.set(res.data);
      console.log(res);
    });
  }
  loadDocumentCategories(): void {
    this.docCategoryService.getAllDocumentCategory().subscribe({
      next: (response) => {
        if (response.succeeded) {
          this.documentCategories.set(response.data);
        } else {
          console.error('Failed to load document categories:', response.message);
        }
      },
      error: (error) => {
        console.error('Error loading document categories:', error);
      },
    });
  }

  @HostListener('document:click', ['$event'])
  onDocumentClick(event: Event): void {
    if (!this.elementRef.nativeElement.contains(event.target)) {
      this.isDropdownOpen.set(false);
    }
  }

  onSelectCategoryChange(docCatId: string): void {
    if (!docCatId) return;
    this.selectedDocCatId.set(docCatId);
    this.loadDocuments();
  }

  onSelectChange(docId: string): void {
    if (!this.selectedDocCatId()) {
      this._toast.show('يرجى اختيار فئة المستند أولاً', 'error');
      return;
    }
    if (!docId) return;
    this.selectedDocId.set(docId);
    this.isDropdownOpen.set(false);
    this.selectDocument(docId);
  }

  selectDocument(documentId: string): void {
    this.isLoading.set(true);
    this._documentService.getDocumentJson(documentId).subscribe({
      next: (res) => {
        if (!res.succeeded) {
          this.isLoading.set(false);
          return;
        }
        this.saveAndNavigateD(documentId, res.data);
      },
      error: (err) => {
        this._toast.show('فشل في معالجة الملف', 'error');
        this.isLoading.set(false);
      },
    });
  }

  // ---------------- Drag & Drop Handling ----------------
  onDragOver(event: DragEvent): void {
    event.preventDefault();
    event.stopPropagation();
    if (this.selectedDocCatId()) {
      this.isDragOver = true;
    }
  }

  onDragLeave(event: DragEvent): void {
    event.preventDefault();
    event.stopPropagation();
    this.isDragOver = false;
  }

  onDrop(event: DragEvent): void {
    event.preventDefault();
    event.stopPropagation();
    this.isDragOver = false;

    if (!this.selectedDocCatId()) {
      this._toast.show('يرجى اختيار فئة المستند أولاً قبل رفع أي ملف', 'error');
      return;
    }

    const files = event.dataTransfer?.files;
    if (files && files.length > 0) {
      this.handleFile(files[0]);
    }
  }

  triggerFileInput(fileInput: HTMLInputElement): void {
    if (!this.selectedDocCatId()) {
      this._toast.show('يرجى اختيار فئة المستند أولاً قبل رفع أي ملف', 'error');
      return;
    }
    fileInput.click();
  }

  onFileSelected(event: Event): void {
    if (!this.selectedDocCatId()) {
      this._toast.show('يرجى اختيار فئة المستند أولاً قبل رفع أي ملف', 'error');
      return;
    }

    const input = event.target as HTMLInputElement;
    if (!input.files || input.files.length === 0) return;

    const file = input.files[0];
    if (this.isLoading()) return;

    input.value = '';
    this.handleFile(file);
  }

  private handleFile(file: File): void {
    this.uploadedFiles = [{ file, icon: 'lucideFileText' }];
    this.isLoading.set(true);

    this._documentService.extractDocument(file).subscribe({
      next: (res: any) => {
        const extractedData = res?.data ? res.data : res;

        if (!extractedData || (!extractedData.sections && !extractedData.documentTitle)) {
          console.error('Extraction failed: Invalid Data structure', res);
          this.isLoading.set(false);
          this.cdr.detectChanges();
          return;
        }
        this.isLoading.set(false);
        this.saveAndNavigate(null, extractedData, 'ocr');
      },
      error: (err) => {
        console.error('OCR Error:', err);
        this.isLoading.set(false);
        this.cdr.detectChanges();
      },
    });
  }

  removeFile(index: number): void {
    this.uploadedFiles.splice(index, 1);
  }

  formatSize(bytes: number): string {
    if (bytes === 0) return '0 Bytes';
    const k = 1024;
    const sizes = ['Bytes', 'KB', 'MB', 'GB'];
    const i = Math.floor(Math.log(bytes) / Math.log(k));
    return parseFloat((bytes / Math.pow(k, i)).toFixed(2)) + ' ' + sizes[i];
  }

  private saveAndNavigateD(
    documentId: string | null,
    extractedData: { documentTitle?: string | null; sections: any[] },
  ): void {
    const title = extractedData.documentTitle || 'مستند بدون عنوان';
    const sections = extractedData.sections || [];

    const dynamicSchema = {
      templateId: 'dynamic',
      templateName: title,
      sections: sections.map((s) => ({
        title: s.title,
        fields: s.fields.map((f: any) => ({
          key: f.label,
          label: f.label,
          type: 'textarea',
        })),
      })),
    };

    const formData: Record<string, any> = {};
    sections.forEach((s) => {
      s.fields?.forEach((f: any) => {
        formData[f.label] = {
          label: f.label,
          value: Array.isArray(f.values) ? f.values.join('\n') : (f.values ?? ''),
        };
      });
    });

    localStorage.setItem(
      'document-preview',
      JSON.stringify({
        categoryId: this.selectedDocCatId(),
        documentId,
        templateId: 'dynamic',
        dynamicSchema,
        formData,
        customFields: [],
      }),
    );

    this.isLoading.set(false);
         this.router.navigate(['/lawyer/legal-copilot/document-preview'], { relativeTo: this.route});

  }

  private saveAndNavigate(
    documentId: string | null,
    data: any,
    sourceType: 'ocr' | 'select' = 'select',
  ): void {
    let payloadToSave: any;

    try {
      if (sourceType === 'ocr') {
        const title = data?.documentTitle || 'مستند بدون عنوان';
        const sections = Array.isArray(data?.sections) ? data.sections : [];

        const dynamicSchema = {
          templateId: 'dynamic',
          templateName: title,
          sections: sections.map((s: any) => {
            const fieldsArray = Array.isArray(s?.fields) ? s.fields : [];
            return {
              title: s?.title || '',
              fields: fieldsArray.map((f: any) => ({
                key: f?.label || '',
                label: f?.label || '',
                type: 'textarea',
              })),
            };
          }),
        };

        const formData: Record<string, any> = {};
        sections.forEach((s: any) => {
          const fieldsArray = Array.isArray(s?.fields) ? s.fields : [];
          fieldsArray.forEach((f: any) => {
            if (f?.label) {
              let extractedValue = '';
              if (Array.isArray(f?.values) && f.values.length > 0) {
                extractedValue = f.values.join('\n');
              } else if (f?.value) {
                extractedValue = String(f.value);
              }

              formData[f.label] = {
                label: f.label,
                value: extractedValue,
              };
            }
          });
        });

        payloadToSave = {
          categoryId: this.selectedDocCatId(),
          documentId,
          templateId: 'dynamic',
          dynamicSchema,
          formData,
          customFields: data?.customFields || [],
        };
      } else {
        payloadToSave = {
          categoryId: this.selectedDocCatId(),
          documentId,
          ...data,
          customFields: data?.customFields || [],
        };
      }

      const stringifiedPayload = JSON.stringify(payloadToSave);

      if (!stringifiedPayload || stringifiedPayload === '{}') {
        throw new Error('Payload فاضي أو غير صالح');
      }

      localStorage.setItem('document-preview', stringifiedPayload);

      this.ngZone.run(() => {
        this.isLoading.set(false);
        this.cdr.detectChanges();
        this.router.navigate(['/lawyer/legal-copilot/document-preview'], { relativeTo: this.route});
 

      });
    } catch (error) {
      console.error('Error inside saveAndNavigate:', error);
      this.ngZone.run(() => {
        this.isLoading.set(false);
        this.cdr.detectChanges();
      });
    }
  }
}
