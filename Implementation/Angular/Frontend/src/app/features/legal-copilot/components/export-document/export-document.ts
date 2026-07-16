import { CommonModule } from '@angular/common';
import { Component, inject, OnInit } from '@angular/core';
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
import { DocumentTemplateSchema } from '../../models/template-field.model';
import { RagService } from '../../services/rag-service';
import { getTemplateSchema } from '../../templates/template-registry';
import { DynamicFormRenderer } from '../dynamic-form/dynamic-form-render/dynamic-form-render';

@Component({
  selector: 'app-export-document',
  standalone: true,

  imports: [CommonModule, FormsModule, DynamicFormRenderer, Stepper, Button, NgIcon],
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

  schema: DocumentTemplateSchema | undefined;

  private readonly _ragService = inject(RagService);

  readonly wizardSteps = ['اختيار نوع المستند', 'إدخال البيانات', 'المراجعة والمعاينة', 'التصدير'];

  readonly currentStep = 4;

  formData!: Record<string, any>;

  wordCount = 0;
  pageCount = 1;
  today = new Date();
  ngOnInit(): void {
    const storage = localStorage.getItem('document-preview');

    if (!storage) return;

    const data = JSON.parse(storage);

    this.schema = getTemplateSchema(data.templateId);

    this.formData = data.formData;

    this.calculateStatistics();
  }

  private calculateStatistics(): void {
    const text = Object.values(this.formData).flat().join(' ');

    this.wordCount = text.trim().split(/\s+/).filter(Boolean).length;

    // تقدير بسيط
    this.pageCount = Math.max(1, Math.ceil(this.wordCount / 500));
  }

  // ==========================================
  // Document Information
  // ==========================================

  document = {
    title: 'مذكرة دفاع',
    createdAt: '15 مارس 2024',
    words: 1247,
    pages: 3,
  };

  // ==========================================
  // Options
  // ==========================================

  saveInLibrary = false;

  linkToCase = false;

  sendCopy = false;

  caseName = 'القضية رقم 123/2024 - أحمد محمد علي';

  // Actions

  downloadPdf(): void {
    console.log('Download PDF');

    // TODO
    // this.documentService.downloadPdf(id);
  }

  downloadWord(): void {
    console.log('Download Word');

    // TODO
    // this.documentService.downloadWord(id);
  }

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
