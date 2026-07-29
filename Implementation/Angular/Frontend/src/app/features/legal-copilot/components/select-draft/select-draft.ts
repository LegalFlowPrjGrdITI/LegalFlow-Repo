import { CommonModule } from '@angular/common';
import { Component, inject, OnInit, signal } from '@angular/core';
import { Router } from '@angular/router';
import { DocumentListItem, DocumentService } from '../../../documents/services/document.service';

@Component({
  selector: 'app-select-draft',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './select-draft.html',
  styleUrl: './select-draft.css',
})
export class SelectDraft implements OnInit {
  private readonly _documentService = inject(DocumentService);
  private readonly router = inject(Router);

  myDocuments = signal<DocumentListItem[]>([]);
  isLoading = signal(false);

  ngOnInit(): void {
    this._documentService.getMyDocuments().subscribe((res) => {
      if (res.succeeded) this.myDocuments.set(res.data);
    });
  }

  /** اختيار مسودة محفوظة قبل كده */
  selectDocument(documentId: string): void {
    this.isLoading.set(true);
    this._documentService.getDocumentJson(documentId).subscribe({
      next: (res) => {
        if (!res.succeeded) {
          this.isLoading.set(false);
          return;
        }
        this.saveAndNavigate(documentId, res.data.documentTitle ?? 'مستند بدون عنوان', res.data.sections);
      },
      error: () => this.isLoading.set(false),
    });
  }

  
  onFileSelected(event: Event): void {
    const file = (event.target as HTMLInputElement).files?.[0];
    if (!file) return;

    this.isLoading.set(true);
    this._documentService.extractDocument(file).subscribe({
      next: (res) => {
        if (!res.succeeded) {
          this.isLoading.set(false);
          return;
        }
        // مفيش documentId لسه، لسه ملف جديد مش متحفظ
        this.saveAndNavigate(null, res.data.documentTitle ?? file.name, res.data.sections);
      },
      error: () => this.isLoading.set(false),
    });
  }

  private saveAndNavigate(documentId: string | null, title: string, sections: any[]): void {
    // نبني schema ديناميكي مؤقت من الأقسام الراجعة، عشان document-preview تعرف تعرضها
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
    sections.forEach((s) =>
      s.fields.forEach((f: any) => {
        formData[f.label] = { label: f.label, value: f.values?.join('\n') ?? '' };
      }),
    );

    localStorage.setItem(
      'document-preview',
      JSON.stringify({
        documentId,
        templateId: 'dynamic',
        dynamicSchema,
        formData,
      }),
    );

    this.isLoading.set(false);
    this.router.navigate(['/legal-copilot/document-preview']);
  }
}