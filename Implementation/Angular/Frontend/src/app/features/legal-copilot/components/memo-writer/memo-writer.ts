import { CommonModule } from '@angular/common';
import { Component, inject, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { NgIcon, provideIcons } from '@ng-icons/core';
import { lucideArrowLeft, lucideArrowRight } from '@ng-icons/lucide';
import { Button } from '../../../../shared/ui/button/button';
import { ToastService } from '../../../../shared/ui/toast/toast.service';

import { Stepper } from '../../../../shared/ui/stepper/stepper';
import { ImproveDocuemntSectionsRequestDTO } from '../../models/employee-contract-dto';

import { DocumentTemplateSchema } from '../../models/template-field.model';
import { RagService } from '../../services/rag-service';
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

  private readonly _ragService = inject(RagService);

  readonly wizardSteps = ['اختيار نوع المستند', 'إدخال البيانات', 'المراجعة والمعاينة', 'التصدير'];

  readonly currentStep = 2;


  constructor(private route: ActivatedRoute, private router: Router, private toast: ToastService) {}


  ngOnInit(): void {
    const templateId = this.route.snapshot.paramMap.get('templateId');
    this.schema = templateId ? getTemplateSchema(templateId) : undefined;
    
  }

  goBack(): void {
    // this.router.navigate(['/legal-copilot/select-template']);
    this.router.navigate(['/documents']);
  }


  onSubmit(rendererRef: DynamicFormRenderer): void {

    const isValid = rendererRef.validateAndFocus();
    if (!isValid) {
      this.toast.show('في حقول ناقصة أو غير صحيحة، برجاء المراجعة قبل المتابعة.', 'error');
      return;
    }
    this.isLoading = true;
    const formData = rendererRef.getFormValue();
    console.log('Form data ready to send via memo.service.ts:', formData);

   

    const request: ImproveDocuemntSectionsRequestDTO = {
      sections: rendererRef.schema.sections.map((section) => ({
        title: section.title,
        fields: section.fields.map((field) => ({
          key: field.key,
          value: Array.isArray(formData.data[field.key])
            ? (formData.data[field.key] as string[]).join(', ')
            : String(formData.data[field.key] ?? ''),
        })),
      })),
      filters: [
        {
          key: 'documentId',
          value: 'c7aa8e6f-6573-4aac-9a89-e88a6df55355',
        },
      ],
      topKPerSection: 5,
    };
    // if (!request) localStorage.setItem('DocumentData', JSON.stringify(request));

    // console.log('Form data ready to send via memo.service.ts:', formData);
    // console.log('Form data ready to  rendererRefs:', rendererRef);

    // this._ragService.improveDocumentSections(request).subscribe({
    //   next: (res) => {
    //     console.log('result of improve sections : ', res);
      // this.isLoading = false;
    //   },
    //   error: (err) => {
    //     console.log(err);
    //   },
    // });

    const previewData = {
      templateId: rendererRef.schema.templateId,
      formData: rendererRef.getFormValue().data,
    };

    sessionStorage.setItem('document-preview', JSON.stringify(previewData));
    this.router.navigate(['/legal-copilot/document-preview', rendererRef.schema.templateId]);
        this.isLoading = false;

  }

  }
