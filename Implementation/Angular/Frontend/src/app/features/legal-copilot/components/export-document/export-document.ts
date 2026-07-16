import { CommonModule } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { Component, inject, OnInit, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { NgIcon, provideIcons } from '@ng-icons/core';
import {
  lucideArrowLeft,
  lucideArrowRight,
  lucideCircleCheckBig,
  lucideFilePenLine,
  lucideFileText,
} from '@ng-icons/lucide';
import { Button } from '../../../../shared/ui/button/button';
import { Stepper } from '../../../../shared/ui/stepper/stepper';
import { ExportDocumentRequest } from '../../models/document-export';
import { DocumentTemplateSchema } from '../../models/template-field.model';
import { DocumentService } from '../../services/document-service';
import { getTemplateSchema } from '../../templates/template-registry';

@Component({
  selector: 'app-export-document',
  standalone: true,

  imports: [CommonModule, FormsModule, Stepper, NgIcon, Button],
  providers: [
    provideIcons({
      lucideFileText,
      lucideFilePenLine,
      lucideCircleCheckBig,
      lucideArrowRight,
      lucideArrowLeft,
    }),
  ],

  templateUrl: './export-document.html',
  styleUrl: './export-document.css',
})
export class ExportDocument implements OnInit {
  constructor(private router: Router) {}

  private readonly _documentService = inject(DocumentService);
  isloading = signal<boolean>(false);

  schema: DocumentTemplateSchema | undefined;

  private readonly _ragService = inject(DocumentService);

  readonly wizardSteps = ['اختيار نوع المستند', 'إدخال البيانات', 'المراجعة والمعاينة', 'التصدير'];

  readonly currentStep = 4;

  formData!: Record<string, any>;

  wordCount = 0;
  pageCount = 1;
  today = new Date();
  ngOnInit(): void {
    const storage = localStorage.getItem('document-preview');

    if (!storage) {
      this.router.navigate(['/legal-copilot/select-template']);
      return;
    }
    const data = JSON.parse(storage);
    this.schema = getTemplateSchema(data.templateId);
    this.formData = Object.fromEntries(
      Object.entries(data.formData).map(([key, field]: any) => [key, field.value]),
    );
  }

  // ==========================================
  // Document Information

  document = {
    title: 'مذكرة دفاع',
    createdAt: '15 مارس 2024',
    words: 1247,
    pages: 3,
  };

  // ==========================================
  // Options

  saveInLibrary = false;

  linkToCase = false;

  sendCopy = false;

  caseName = 'القضية رقم 123/2024 - أحمد محمد علي';

  // ----------------- start  Actions

  downloadPdf(): void {
    this.isloading.set(true);

    this.export('pdf');
  }
  downloadWord(): void {
    this.isloading.set(true);

    this.export('docx');
  }

  export(format: 'pdf' | 'docx'): void {
    const request = this.buildExportRequest(format);
    console.log('export 1');
    console.log('request : ', request);
    if (request) {
      console.log('export 1 2');

      this._documentService.export(request).subscribe({
        next: (blob) => {
          const url = URL.createObjectURL(blob);

          const link = document.createElement('a');
          link.href = url;
          link.download = `${this.schema?.templateName}.${format}`;

          link.click();
          this.isloading.set(false);

          URL.revokeObjectURL(url);
          console.log('export 2');
        },
        error: async (err: HttpErrorResponse) => {
          if (err.error instanceof Blob) {
            const text = await err.error.text();
            console.log(JSON.parse(text));
          } else {
            console.log(err.error);
          }
          this.isloading.set(false);
        },
      });
    }
    console.log('export 3');
  }

  private buildExportRequest(format: 'pdf' | 'docx') {
    if (!this.schema) {
      this.isloading.set(false);
      return;
    }
    const req: ExportDocumentRequest = {
      documentTitle: this.schema.templateName,
      sections: this.schema.sections.map((section) => ({
        title: section.title,
        fields: section.fields.map((field) => ({
          label: field.label,
          values: Array.isArray(this.formData[field.key])
            ? this.formData[field.key].map(String)
            : [String(this.formData[field.key] ?? '')],
        })),
      })),
      format,
    };
    return req;
  }
  // ----------------- End  Actions

  createNewDocument(): void {
    this.router.navigate(['/documents']);
  }

  goDashboard(): void {
    // Example:
    this.router.navigate(['/dashboard']);
  }
  goBack(): void {
    this.router.navigate(['/legal-copilot/document-preview/employment-contract']);
  }
}
