import { CommonModule } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { Component, inject, OnInit, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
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
    private readonly route = inject(ActivatedRoute);
documentId!: string;
  private readonly _documentService = inject(DocumentService);
  isLoading = signal<boolean>(false);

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
      this.router.navigate(['/legal-copilot/select-template'],{relativeTo:this.route});

      return;
    }
    const data = JSON.parse(storage);
    this.schema = getTemplateSchema(data.templateId);
    this.documentId = data.documentId;
   
  }

  // ==========================================
 
  // ----------------- start  Actions
  downloadPdf(): void {
    const storage = JSON.parse(localStorage.getItem('document-preview')!);

    this._ragService.export(storage.documentId, 'pdf').subscribe((blob) => {
      const url = window.URL.createObjectURL(blob);

      const a = document.createElement('a');

      a.href = url;
      a.download = 'document.pdf';

      a.click();

      window.URL.revokeObjectURL(url);
    });
  }
  downloadWord(): void {
    const storage = JSON.parse(localStorage.getItem('document-preview')!);

    this._ragService.export(storage.documentId, 'docx').subscribe((blob) => {
      const url = window.URL.createObjectURL(blob);

      const a = document.createElement('a');

      a.href = url;
      a.download = 'document.docx';

      a.click();

      window.URL.revokeObjectURL(url);
    });
  }

  export(format: 'pdf' | 'docx') {
    this.isLoading.set(true);

    this._documentService.export(this.documentId, format).subscribe({
      next: (blob) => {
        const url = URL.createObjectURL(blob);

        const link = document.createElement('a');

        link.href = url;

        link.download = `${this.schema?.templateName}.${format}`;

        link.click();

        URL.revokeObjectURL(url);

        this.isLoading.set(false);
      },

      error: async (err: HttpErrorResponse) => {
        if (err.error instanceof Blob) {
          const text = await err.error.text();

          console.log(JSON.parse(text));
        }

        this.isLoading.set(false);
      },
    });
  }

  createNewDocument(): void {
    this.router.navigate(['/lawyer/documents'],{relativeTo:this.route});
  }

  goDashboard(): void {
    this.router.navigate(['/lawyer/dashboard'],{relativeTo:this.route});
  }
  goBack(): void {
    this.router.navigate(['/lawyer/legal-copilot/document-preview/employment-contract'],{relativeTo:this.route});
  }
}
