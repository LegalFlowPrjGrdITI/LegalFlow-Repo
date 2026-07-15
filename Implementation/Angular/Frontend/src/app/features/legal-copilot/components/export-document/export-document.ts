import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Component, inject, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { NgIcon, provideIcons } from '@ng-icons/core';
import { lucideArrowLeft, lucideArrowRight } from '@ng-icons/lucide';
import { Button } from '../../../../shared/ui/button/button';
import { Stepper } from '../../../../shared/ui/stepper/stepper';
import { DocumentPreviewModel } from '../../models/document-preview';
import { DocumentTemplateSchema } from '../../models/template-field.model';
import { RagService } from '../../services/rag-service';
import { DynamicFormRenderer } from '../dynamic-form/dynamic-form-render/dynamic-form-render';

@Component({
  selector: 'app-export-document',
  standalone: true,
 
  imports: [CommonModule,FormsModule, DynamicFormRenderer, Stepper, Button, NgIcon],
  providers: [provideIcons({ lucideArrowRight, lucideArrowLeft })],

  templateUrl: './export-document.html',
  styleUrl: './export-document.css',
})
export class ExportDocument {
 schema: DocumentTemplateSchema | undefined;

  private readonly _ragService = inject(RagService);

  readonly wizardSteps = ['اختيار نوع المستند', 'إدخال البيانات', 'المراجعة والمعاينة', 'التصدير'];

  readonly currentStep = 4;

  // ==========================================
  // Document Information
  // ==========================================

  document = {
    title: 'مذكرة دفاع',
    createdAt: '15 مارس 2024',
    words: 1247,
    pages: 3
  };

  // ==========================================
  // Options
  // ==========================================

  saveInLibrary = false;

  linkToCase = false;

  sendCopy = false;

  caseName = 'القضية رقم 123/2024 - أحمد محمد علي';

  // ==========================================
  // Actions
  // ==========================================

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

    console.log('Create New Document');

    // Example:
    // this.router.navigate(['/documents/create']);

  }

  goDashboard(): void {

    console.log('Dashboard');

    // Example:
    // this.router.navigate(['/dashboard']);

  }

}