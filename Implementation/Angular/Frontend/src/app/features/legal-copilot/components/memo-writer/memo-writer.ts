import { CommonModule } from '@angular/common';
import { Component, inject, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { NgIcon, provideIcons } from '@ng-icons/core';
import { lucideArrowLeft, lucideArrowRight } from '@ng-icons/lucide';
import { Button } from '../../../../shared/ui/button/button';
import { Stepper } from '../../../../shared/ui/stepper/stepper';
import { ToastService } from '../../../../shared/ui/toast/toast.service';
import { DocumentTemplateSchema } from '../../models/template-field.model';
import { DocumentService } from '../../services/document-service';
import { getTemplateSchema } from '../../templates/template-registry';
import { DynamicFormRenderer } from '../dynamic-form/dynamic-form-render/dynamic-form-render';

@Component({
  selector: 'app-memo-writer',
  standalone: true,
  imports: [CommonModule, DynamicFormRenderer, Stepper, Button, NgIcon],
  providers: [provideIcons({ lucideArrowRight, lucideArrowLeft })],
  templateUrl: './memo-writer.html',
  styleUrl: './memo-writer.css',
})
export class MemoWriter implements OnInit {
  schema: DocumentTemplateSchema | undefined;
  isLoading = false;

  private readonly _ragService = inject(DocumentService);

  readonly wizardSteps = ['اختيار نوع المستند', 'إدخال البيانات', 'المراجعة والمعاينة', 'التصدير'];

  readonly currentStep = 2;
  categoryId: string | null = null;

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private toast: ToastService,
  ) {}

  ngOnInit(): void {
    const templateId = this.route.snapshot.paramMap.get('templateId');
    this.schema = templateId ? getTemplateSchema(templateId) : undefined;

    // 2. Fetch categoryId from URL query params
    this.categoryId = this.route.snapshot.queryParamMap.get('categoryId');
  }

  goBack(): void {
    // this.router.navigate(['/lawyer/documents']);
    this.router.navigate(['/lawyer/documents'], { relativeTo: this.route });
  }

  onSubmit(rendererRef: DynamicFormRenderer): void {
    const isValid = rendererRef.validateAndFocus();

    if (!isValid) {
      this.toast.show('في حقول ناقصة أو غير صحيحة، برجاء المراجعة قبل المتابعة.', 'error');
      return;
    }
    this.isLoading = true;
    const formData = rendererRef.getFormValue();

    const previewData = {
      categoryId: this.categoryId,
      templateId: rendererRef.schema.templateId,
      formData: rendererRef.getFormValue().data,
    };

    localStorage.setItem('document-preview', JSON.stringify(previewData));

    this.router.navigate(
      ['/lawyer/legal-copilot/document-preview', rendererRef.schema.templateId],
      { relativeTo: this.route },
    );

    this.isLoading = false;
  }
}
