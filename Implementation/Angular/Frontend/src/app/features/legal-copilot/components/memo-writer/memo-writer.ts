import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { NgIcon, provideIcons } from '@ng-icons/core';
import { lucideArrowRight, lucideArrowLeft } from '@ng-icons/lucide';
import { Stepper } from '../../../../shared/ui/stepper/stepper';
import { Button } from '../../../../shared/ui/button/button';
import { getTemplateSchema } from '../../templates/template-registry';
import { DocumentTemplateSchema } from '../../models/template-field.model';
import { DynamicFormRenderer } from '../dynamic-form/dynamic-form-render/dynamic-form-render';

@Component({
  selector: 'app-memo-writer',
  imports: [CommonModule, DynamicFormRenderer, Stepper, Button, NgIcon],
  providers: [provideIcons({ lucideArrowRight, lucideArrowLeft })],
  templateUrl: './memo-writer.html',
  styleUrl: './memo-writer.css',
})
export class MemoWriter implements OnInit {
  schema: DocumentTemplateSchema | undefined;

  readonly wizardSteps = ['اختيار نوع المستند', 'إدخال البيانات', 'المراجعة والمعاينة', 'التصدير'];
  readonly currentStep = 2;

  constructor(private route: ActivatedRoute, private router: Router) {}

  ngOnInit(): void {
    const templateId = this.route.snapshot.paramMap.get('templateId');
    this.schema = templateId ? getTemplateSchema(templateId) : undefined;
  }

  goBack(): void {
    this.router.navigate(['/legal-copilot/select-template']);
  }

  onSubmit(rendererRef: DynamicFormRenderer): void {
    const formData = JSON.stringify(rendererRef.getFormValue());
    console.log('Form data ready to send via memo.service.ts:', formData);
    }
}