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
import { Router } from '@angular/router';
import { NgIconComponent, provideIcons } from '@ng-icons/core';
import { lucideFileText, lucideSearch, lucideTrash2, lucideUpload } from '@ng-icons/lucide';
import {
  DocumentListItem,
  DocumentService,
} from '../../../LawyerFeatures/documents/services/document.service';

interface UploadedFileItem {
  file: File;
  icon: string;
}

@Component({
  selector: 'app-select-draft',
  standalone: true,
  imports: [CommonModule, FormsModule, NgIconComponent],
  providers: [provideIcons({ lucideUpload, lucideTrash2, lucideFileText, lucideSearch })],
  templateUrl: './select-draft.html',
  styleUrl: './select-draft.css',
})
export class SelectDraft implements OnInit {
  constructor(
    private ngZone: NgZone,
    private cdr: ChangeDetectorRef,
  ) {}
  private readonly _documentService = inject(DocumentService);
  private readonly router = inject(Router);
  private readonly elementRef = inject(ElementRef);

  myDocuments = signal<DocumentListItem[]>([]);
  isLoading = signal(false);

  isDragOver = false;
  uploadedFiles: UploadedFileItem[] = [];
  hint = 'PDF, DOCX, PNG, JPG (الحد الأقصى 10MB)';

  searchQuery = signal('');
  isDropdownOpen = signal(false);
  selectedDocId = signal<string>('');

  filteredDocuments = computed(() => {
    const query = this.searchQuery().trim().toLowerCase();
    if (!query) return this.myDocuments();

    return this.myDocuments().filter((doc) =>
      (doc.fileName || 'مستند بدون عنوان').toLowerCase().includes(query),
    );
  });

  ngOnInit(): void {
    this._documentService.getMyDocuments().subscribe((res) => {
      if (res.succeeded) this.myDocuments.set(res.data);
    });
  }

  @HostListener('document:click', ['$event'])
  onDocumentClick(event: Event): void {
    if (!this.elementRef.nativeElement.contains(event.target)) {
      this.isDropdownOpen.set(false);
    }
  }

  onSelectChange(docId: string): void {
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
      error: () => this.isLoading.set(false),
    });
  }

  onDragOver(event: DragEvent): void {
    event.preventDefault();
    event.stopPropagation();
    this.isDragOver = true;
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

    const files = event.dataTransfer?.files;
    if (files && files.length > 0) {
      this.handleFile(files[0]);
    }
  }

  triggerFileInput(fileInput: HTMLInputElement): void {
    fileInput.click();
  }

  onFileSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    if (!input.files || input.files.length === 0) {
      return;
    }
    const file = input.files[0];

    if (this.isLoading()) {
      return;
    }

    input.value = '';

    this.handleFile(file);
  }

  uploadAndRedirect(file: File): void {
    this.isLoading.set(true);

    this._documentService.extractDocument(file).subscribe({
      next: (res) => {
        if (!res.succeeded || !res.data) {
          this.isLoading.set(false);
          return;
        }

        const extractedData = res.data;
        const title = extractedData.documentTitle || 'مستند بدون عنوان';
        const sections = extractedData.sections || [];

        const dynamicSchema = {
          templateId: 'dynamic',
          templateName: title,
          sections: sections.map((s: any) => ({
            title: s.title,
            fields: s.fields.map((f: any) => ({
              key: f.label,
              label: f.label,
              type: 'textarea',
            })),
          })),
        };

        const formData: Record<string, any> = {};
        sections.forEach((s: any) => {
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
            documentId: null,
            templateId: 'dynamic',
            dynamicSchema,
            formData,
          }),
        );

        this.isLoading.set(false);

        this.router.navigate(['/lawyer/legal-copilot/document-preview']);
      },
      error: (err) => {
        console.error({ err });
        this.isLoading.set(false);
      },
    });
  }

  // private handleFile(file: File): void {
  //   this.uploadedFiles = [{ file, icon: 'lucideFileText' }];
  //   this.isLoading.set(true);
  //   this._documentService.extractDocument(file).subscribe({
  //     next: (res) => {
  //       if (!res.succeeded) {
  //         this.isLoading.set(false);
  //         return;
  //       }
  //       this.saveAndNavigate(null, res.data);
  //     },
  //     error: () => this.isLoading.set(false),
  //   });
  // }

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
        console.log('0. OCR Response Received:', res);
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
    extractedData: { documentTitle?: string | null; sections: any[] }, // 👈 إضافة null هنا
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
        documentId,
        templateId: 'dynamic',
        dynamicSchema,
        formData,
        customFields: [],
      }),
    );

    this.isLoading.set(false);
    this.router.navigate(['/legal-copilot/document-preview']);
  }
  // private saveAndNavigate(
  //   documentId: string | null,
  //   data: any,
  //   sourceType: 'ocr' | 'select' = 'select',
  // ): void {
  //   try {
  //     let payloadToSave: any;

  //     if (sourceType === 'ocr') {
  //       const title = data?.documentTitle || 'مستند بدون عنوان';
  //       const sections = Array.isArray(data?.sections) ? data.sections : [];

  //       const dynamicSchema = {
  //         templateId: 'dynamic',
  //         templateName: title,
  //         sections: sections.map((s: any) => {
  //           const fieldsArray = Array.isArray(s?.fields) ? s.fields : [];
  //           return {
  //             title: s?.title || '',
  //             fields: fieldsArray.map((f: any) => ({
  //               key: f?.label || '',
  //               label: f?.label || '',
  //               type: 'textarea',
  //             })),
  //           };
  //         }),
  //       };

  //       const formData: Record<string, any> = {};
  //       sections.forEach((s: any) => {
  //         const fieldsArray = Array.isArray(s?.fields) ? s.fields : [];
  //         fieldsArray.forEach((f: any) => {
  //           if (f?.label) {
  //             let extractedValue = '';
  //             if (Array.isArray(f?.values) && f.values.length > 0) {
  //               extractedValue = f.values.join('\n');
  //             } else if (f?.value) {
  //               extractedValue = String(f.value);
  //             }

  //             formData[f.label] = {
  //               label: f.label,
  //               value: extractedValue,
  //             };
  //           }
  //         });
  //       });

  //       payloadToSave = {
  //         documentId,
  //         templateId: 'dynamic',
  //         dynamicSchema,
  //         formData,
  //         customFields: data?.customFields || [],
  //       };
  //     } else {
  //       payloadToSave = {
  //         documentId,
  //         ...data,
  //         customFields: data?.customFields || [],
  //       };
  //     }
  //     const stringifiedPayload = JSON.stringify(payloadToSave);
  //     // localStorage.setItem('document-preview', payloadToSave);
  //     localStorage.setItem('document-preview', stringifiedPayload);
  //   } catch (error) {
  //     console.error(' Error inside saveAndNavigate:', error);
  //   } finally {
  //     this.ngZone.run(() => {
  //       this.isLoading.set(false);
  //       this.cdr.detectChanges();

  //       this.router.navigate(['/lawyer/legal-copilot/document-preview']).then((success) => {});
  //     });
  //   }
  // }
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
          documentId,
          templateId: 'dynamic',
          dynamicSchema,
          formData,
          customFields: data?.customFields || [],
        };
      } else {
        payloadToSave = {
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
        this.router.navigate(['/lawyer/legal-copilot/document-preview']);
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
