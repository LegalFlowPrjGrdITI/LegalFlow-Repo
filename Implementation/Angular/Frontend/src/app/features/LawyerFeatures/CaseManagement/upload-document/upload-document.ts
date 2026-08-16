import { CommonModule } from '@angular/common';
import { Component, inject, OnInit, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { NgIcon, provideIcons } from '@ng-icons/core';
import {
  lucideCircleAlert,
  lucideDownload,
  lucideEye,
  lucideFileText,
  lucidePlus,
  lucideRefreshCw,
  lucideTrash2,
  lucideUpload,
  lucideX,
} from '@ng-icons/lucide';
import { CaseService } from '../../../cases/services/case.service';
import { LawyerCaseDTO } from './../../../cases/models/lawyer.case.dto';

import { ActivatedRoute, Router } from '@angular/router';
import { Button } from '../../../../shared/ui/button/button';
import { ToastService } from '../../../../shared/ui/toast/toast.service';
import { DocumentCategoryDTO } from '../Models/documentCategory.dto';
import { DocumentUploadService } from '../Services/document.upload.service';
import { DocumentCategoryService } from '../Services/documentCategory.service';

@Component({
  selector: 'app-document-upload',
  standalone: true,
  imports: [CommonModule, FormsModule, NgIcon, Button],
  providers: [
    provideIcons({
      lucideTrash2,
      lucideEye,
      lucideFileText,
      lucideRefreshCw,
      lucideCircleAlert,
      lucidePlus,
      lucideX,
      lucideDownload,
      lucideUpload,
    }),
  ],
  templateUrl: './upload-document.html',
  styleUrl: './upload-document.css',
})
export class DocumentUpload implements OnInit {
  private router = inject(Router);
  private route = inject(ActivatedRoute);

  docService = inject(DocumentUploadService);
  docCategoryService = inject(DocumentCategoryService);
  _casesService = inject(CaseService);
  toastService = inject(ToastService);

  isDragging = false;
  newTagInputs: { [key: string]: string } = {};

  isloadingCancel = signal(false);
  isloadingUploadAll = signal(false);

  documentCategories = signal<DocumentCategoryDTO[]>([]);
  cases = signal<LawyerCaseDTO[]>([]);

  ngOnInit() {
    this.loadDocumentCategories();
    this.loadCases();
  }

  // ----------------------------- Load Lawyer Cases -----------------------------
  loadCases() {
    this._casesService.getDashboard(1, 1000).subscribe({
      next: (response) => {
        if (response.succeeded) {
          this.cases.set(
            response.data.map((c) => ({
              id: c.id,
              title: c.title,
              clientName: c.clientName ?? '',
            })),
          );
        } else {
          console.error(response.messages);
        }
      },
      error: (error) => {
        console.error('Error loading cases:', error);
      },
    });
  }
  // ----------------------------- Load document Categories -----------------------------
  loadDocumentCategories() {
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

  // Drag and Drop Handling
  onDragOver(event: DragEvent) {
    event.preventDefault();
    this.isDragging = true;
  }

  onDragLeave(event: DragEvent) {
    event.preventDefault();
    this.isDragging = false;
  }

  onDrop(event: DragEvent) {
    event.preventDefault();
    this.isDragging = false;
    if (event.dataTransfer?.files) {
      this.docService.addFiles(event.dataTransfer.files);
    }
  }

  onFileSelect(event: Event) {
    const input = event.target as HTMLInputElement;
    if (input.files?.length) {
      this.docService.addFiles(input.files);
    }
  }

 uploadAll() {
    if (this.docService.documents().length === 0) {
      this.toastService.show('يرجى اختيار ملف واحد على الأقل للرفع.', 'error');
      return;
    }

    this.isloadingUploadAll.set(true);
    this.docService.clearError();

    this.docService.uploadDocumentsToApi().subscribe({
      next: (response) => {
        if (response.succeeded) {
          this.docService.clearError();
          this.docService.documents.set([]);
          this.toastService.show(response.message || 'تم رفع جميع المستندات بنجاح!', 'success');
        } else {
          // التعامل مع الرد المبني على Response<T> بـ Status 200 ولكن succeeded = false
          const msg = response.message || 'تعذر رفع المستندات.';
          this.docService.errorBanner.set(msg);
          this.toastService.show(msg, 'error', 5000);
        }
      },
      error: (err: Error) => {
        // استلام الرسالة المستخرجة من الـ FileUploadBehavior (سواء كانت تجاور حجم الملف أو غيرها)
        const errorMessage = err.message || 'حدث خطأ أثناء رفع المستندات.';

        this.docService.errorBanner.set(errorMessage);
        this.toastService.show(errorMessage, 'error', 6000);
        this.isloadingUploadAll.set(false);
      },
      complete: () => {
        this.isloadingUploadAll.set(false);
      },
    });
  }
  cancelAll() {
    // Reset or navigate back
    console.log('Action cancelled');
  }

  goBack(): void {
    this.router.navigate(['../'], { relativeTo: this.route });
  }
}
