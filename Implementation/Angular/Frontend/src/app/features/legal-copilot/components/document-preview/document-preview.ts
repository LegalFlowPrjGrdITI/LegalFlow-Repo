import { CommonModule } from '@angular/common';
import { Component, inject, OnInit, signal } from '@angular/core';
import { Router } from '@angular/router';
import { NgIcon, provideIcons } from '@ng-icons/core';
import { lucideArrowLeft, lucideArrowRight, lucideBookOpen, lucideCheck } from '@ng-icons/lucide';
import { Button } from '../../../../shared/ui/button/button';
import { EmptyStateComponent } from '../../../../shared/ui/empty-state/empty-state';
import { ModalComponent } from '../../../../shared/ui/modal/modal';
import { Stepper } from '../../../../shared/ui/stepper/stepper';
import { DocumentPreviewModel } from '../../models/document-preview';
import {
  DocumentImprovementResponseDTO,
  ImproveDocuemntSectionsRequestDTO,
} from '../../models/employee-contract-dto';
import { DocumentTemplateSchema } from '../../models/template-field.model';
import { DocumentService } from '../../services/document-service';
import { getTemplateSchema } from '../../templates/template-registry';
interface AiSuggestion {
  id: number;
  title: string;
  description: string;
}

@Component({
  selector: 'app-document-preview',
  standalone: true,
  imports: [CommonModule, Stepper, Button, NgIcon, ModalComponent, EmptyStateComponent],
  providers: [provideIcons({ lucideCheck, lucideBookOpen, lucideArrowRight, lucideArrowLeft })],

  templateUrl: './document-preview.html',
  styleUrls: ['./document-preview.css'],
})
export class DocumentPreview implements OnInit {
  private readonly _ragService = inject(DocumentService);

  readonly wizardSteps = ['اختيار نوع المستند', 'إدخال البيانات', 'المراجعة والمعاينة', 'التصدير'];

  readonly currentStep = 3;

  schema: DocumentTemplateSchema | undefined;
  preview?: DocumentPreviewModel;
  formData!: Record<string, any>;

  wordCount = 0;
  pageCount = 1;
  today = new Date();
  constructor(private router: Router) {}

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

    this.calculateStatistics();
  }

  // ------------------------ calculateStatistics
  private calculateStatistics(): void {
    const text = Object.values(this.formData).flat().join(' ');

    this.wordCount = text.trim().split(/\s+/).filter(Boolean).length;

    this.pageCount = Math.max(1, Math.ceil(this.wordCount / 500));
  }

  isArray(value: unknown): value is any[] {
    return Array.isArray(value);
  }

  //------------------------------- helper to render data in html
  getFieldValue(key: string): any {
    return this.formData?.[key]?.value;
  }

  getFieldLabel(key: string): string {
    return this.formData?.[key]?.label ?? '';
  }

  isArrayValue(key: string): boolean {
    return Array.isArray(this.getFieldValue(key));
  }

  // AI Suggestions
  suggestions: AiSuggestion[] = [
    {
      id: 1,
      title: 'إعادة تحسين المستند',
      description:
        'إعادة تحليل المستند وتحسين الصياغة القانونية، مع تعزيز الحجج وإضافة المواد القانونية ذات الصلة عند الحاجة.',
    },

    // {
    //   id: 2,
    //   title: 'تعزيز الحجة',
    //   description: 'يمكن تقوية الحجة بإضافة سوابق قضائية مشابهة.',
    // },
    // {
    //   id: 3,
    // //   title: 'تحسين الصياغة',
    //   description: 'تحسين بعض الفقرات لتصبح أكثر وضوحاً واحترافية.',
    // },
    // {
    //   id: 4,
    //   title: 'إضافة طلب',
    //   description: 'اقتراح إضافة طلب احتياطي في نهاية المستند.',
    // },
  ];

  // ---------------------------------- Start of Actions:
  editData(): void {
    const previewData = {
      templateId: this.schema?.templateId,
      formData: this.formData,
    };
    localStorage.setItem('document-preview', JSON.stringify(previewData));
    if (!this.isloading())
      this.router.navigate(['/legal-copilot/memo-writer', this.schema?.templateId]);
  }

  exportDocument(): void {
    console.log('Export Document');
    if (!this.isloading()) this.router.navigate(['/legal-copilot/document-export']);
  }

  goBack(): void {
    if (!this.isloading())
      this.router.navigate(['/legal-copilot/memo-writer', this.schema?.templateId]);
  }
  // ---------------------------------- End of Actions:

  suggestionFiled = signal(new Map<string, any>());
  isLegalSourceOpen = false;

  selectedSupportingChunks: string[] = [];

  isloading = signal<boolean>(false);

  // call api to improve document
  applySuggestion(item: AiSuggestion): void {
    this.isloading.set(true);

    const request = this.buildRequest();
    console.log('request: ', request);
    localStorage.setItem('DocumentData', JSON.stringify(request));
    if (request) {
      this._ragService.improveDocumentSections(request).subscribe({
        next: (res) => {
          console.log('res : ', res);
          this.fillFieldsForSuggestions(res.data);
          this.isloading.set(false);
        },
        error: (err) => {
          console.error(err);
          this.isloading.set(false);
        },
        complete: () => {
          this.isloading.set(false);
        },
      });
    }
  }

  // BUILD request for suggestion to improve document
  private buildRequest() {
    if (!this.schema) {
      return null;
    }
    const request: ImproveDocuemntSectionsRequestDTO = {
      sections: this.schema.sections.map((section) => ({
        title: section.title,
        fields: section.fields.map((field) => ({
          key: field.key,
          value: Array.isArray(this.formData[field.key])
            ? this.formData[field.key].join(', ')
            : String(this.formData[field.key] ?? ''),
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
    return request;
  }

  // fill suggestion for field
  private fillFieldsForSuggestions(data: DocumentImprovementResponseDTO) {
    const map = new Map<string, any>();

    data.sections.forEach((section) => {
      section.fields.forEach((field) => {
        map.set(field.key, field);
      });
    });

    this.suggestionFiled.set(map);
  }

  hasSuggestion(key: string): boolean {
    return this.suggestionFiled().has(key);
  }
  getSuggestion(key: string) {
    return this.suggestionFiled().get(key);
  }
  acceptSuggestion(key: string): void {
    const suggestion = this.suggestionFiled().get(key);

    if (!suggestion) {
      return;
    }
    this.formData[key] = suggestion.suggestedText;

    this.suggestionFiled.update((map) => {
      const newMap = new Map(map);
      newMap.delete(key);
      return newMap;
    });
  }

  showLegalSource(key: string): void {
    const suggestion = this.suggestionFiled().get(key);

    if (!suggestion) {
      return;
    }

    this.selectedSupportingChunks = suggestion.supportingChunks;

    this.isLegalSourceOpen = true;
  }

  closeLegalSource(): void {
    this.isLegalSourceOpen = false;
    this.selectedSupportingChunks = [];
  }
}
