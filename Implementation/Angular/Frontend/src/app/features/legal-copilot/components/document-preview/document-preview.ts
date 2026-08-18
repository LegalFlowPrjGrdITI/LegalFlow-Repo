import { CommonModule } from '@angular/common';
import { Component, inject, OnInit, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { NgIcon, provideIcons } from '@ng-icons/core';
import { lucideArrowLeft, lucideArrowRight, lucideBookOpen, lucideCheck } from '@ng-icons/lucide';
import { MarkdownComponent } from 'ngx-markdown';
import { Button } from '../../../../shared/ui/button/button';
import { EmptyStateComponent } from '../../../../shared/ui/empty-state/empty-state';
import { InputComponent } from '../../../../shared/ui/input-component/input-component';
import { ModalComponent } from '../../../../shared/ui/modal/modal';
import { Stepper } from '../../../../shared/ui/stepper/stepper';
import { Textarea } from '../../../../shared/ui/textarea/textarea';
import { DocumentPreviewModel } from '../../models/document-preview';
import {
  DocumentImprovementResponseDTO,
  ImproveDocuemntSectionsRequestDTO,
} from '../../models/employee-contract-dto';
import { DocumentTemplateSchema } from '../../models/template-field.model';
import { DocumentService } from '../../services/document-service';
import { getTemplateSchema } from '../../templates/template-registry';
import { CustomFieldsSection } from '../dynamic-form/custom-fields-section/custom-fields-section';

interface AiSuggestion {
  id: number;
  title: string;
  description: string;
}
export interface CustomField {
  id: string;
  label: string;
  type?: 'text' | 'textarea';
  value: string;
}

@Component({
  selector: 'app-document-preview',
  standalone: true,
  imports: [
    CommonModule,
    Stepper,
    Button,
    NgIcon,
    ModalComponent,
    EmptyStateComponent,
    FormsModule,
    InputComponent,
    Textarea,
    CustomFieldsSection,
    MarkdownComponent,
  ],
  providers: [provideIcons({ lucideCheck, lucideBookOpen, lucideArrowRight, lucideArrowLeft })],

  templateUrl: './document-preview.html',
  styleUrls: ['./document-preview.css'],
})
export class DocumentPreview implements OnInit {
  private readonly _ragService = inject(DocumentService);
  documentId = signal<string | null>(null);
  readonly wizardSteps = ['اختيار نوع المستند', 'إدخال البيانات', 'المراجعة والمعاينة', 'التصدير'];
  private readonly route = inject(ActivatedRoute);

  selectedCategoryId: string | null = null;

  readonly currentStep = 3;
  customFields: CustomField[] = [];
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
      this.router.navigate(['/lawyer/legal-copilot/select-template'],{relativeTo:this.route});
      return;
    }

    const data = JSON.parse(storage);
    this.selectedCategoryId = data.categoryId ?? null;

    console.log(' selectedCategoryId : ', this.selectedCategoryId);
    if (!data.customFields || !Array.isArray(data.customFields)) {
      data.customFields = [];
      localStorage.setItem('document-preview', JSON.stringify(data));
    }

    this.customFields = data.customFields;
    this.documentId.set(data.documentId ?? null);
    // this.schema = getTemplateSchema(data.templateId);
    this.schema =
      data.templateId === 'dynamic' ? data.dynamicSchema : getTemplateSchema(data.templateId);

    this.formData = {};
    if (data.formData) {
      Object.entries(data.formData).forEach(([key, field]: [string, any]) => {
        this.formData[key] =
          typeof field === 'object' && field !== null && 'value' in field ? field.value : field;
      });
    }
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
  // getFieldValue(key: string): any {
  //   return this.formData?.[key]?.value;
  // }

  getFieldLabel(key: string): string {
    return this.formData?.[key]?.label ?? '';
  }

  isArrayValue(key: string): boolean {
    return Array.isArray(this.getFieldValue(key));
  }

  suggestions: AiSuggestion[] = [
    {
      id: 1,
      title: 'إعادة تحسين المستند',
      description:
        'إعادة تحليل المستند وتحسين الصياغة القانونية، مع تعزيز الحجج وإضافة المواد القانونية ذات الصلة عند الحاجة.',
    },
  ];

  // ---------------------------------- Start of Actions:
  editData(): void {
    if (!this.isLoading()) {
      this.router.navigate(['/lawyer/legal-copilot/memo-writer', this.schema?.templateId],{relativeTo:this.route});
    }
  }

  exportDocument(): void {
    if (!this.schema) return;

    this.isLoading.set(true);

    const sections = this.schema.sections.map((section) => ({
      title: section.title,
      fields: section.fields.map((field) => {
        const rawVal = this.formData[field.key];
        let finalValues: string[] = [];

        if (Array.isArray(rawVal)) {
          finalValues = rawVal.map((item) =>
            typeof item === 'object' ? (item?.value ?? '') : String(item),
          );
        } else if (typeof rawVal === 'object' && rawVal !== null) {
          finalValues = [rawVal.value ?? ''];
        } else {
          finalValues = [String(rawVal ?? '')];
        }

        return {
          label: field.label,
          values: finalValues,
        };
      }),
    }));
    if (this.customFields && this.customFields.length > 0) {
      sections.push({
        title: 'بنود إضافية',
        fields: this.customFields
          .filter((cf) => cf.label.trim() !== '')
          .map((cf) => ({
            label: cf.label,
            values: [cf.value ?? ''],
          })),
      });
    }
    this._ragService.generateDocument(this.schema.templateName, sections).subscribe({
      next: (res) => {
        if (!res.succeeded) {
          console.log(res.message);
          this.isLoading.set(false);
          return;
        }
        console.log('improve sections : ', res);
        const storage = JSON.parse(localStorage.getItem('document-preview')!);

        storage.documentId = res.data;

        localStorage.setItem('document-preview', JSON.stringify(storage));

        this.isLoading.set(false);

        this.router.navigate(['/lawyer/legal-copilot/document-export'],{relativeTo:this.route});
      },
      error: (err) => {
        console.error(err);
        this.isLoading.set(false);
      },
    });
  }

  goBack(): void {
    if (!this.isLoading())
      this.router.navigate(['/lawyer/legal-copilot/memo-writer', this.schema?.templateId],{relativeTo:this.route});
  }
  // ---------------------------------- End of Actions:

  suggestionFiled = signal(new Map<string, any>());
  isLegalSourceOpen = false;

  selectedSupportingChunks: string[] = [];

  isLoading = signal<boolean>(false);

  // call api to improve document
  applySuggestion(item: AiSuggestion): void {
    this.isLoading.set(true);

    const request = this.buildRequest();
    localStorage.setItem('DocumentData', JSON.stringify(request));
    if (request) {
      this._ragService.improveDocumentSections(request).subscribe({
        next: (res) => {
          console.log('improve sections : ', res);

          if (!res.succeeded || !res.data) {
            console.error(res.message);
            this.isLoading.set(false);
            return;
          }

          this.fillFieldsForSuggestions(res.data);
          this.isLoading.set(false);
        },
        error: (err) => {
          console.error(err);
          this.isLoading.set(false);
        },
        complete: () => {
          this.isLoading.set(false);
        },
      });
    }
  }

  // BUILD request for suggestion to improve document
  private buildRequest() {
    if (!this.schema) {
      return null;
    }
    const currentDocId = this.documentId();
    const storage = JSON.parse(localStorage.getItem('document-preview')!);
    const request: ImproveDocuemntSectionsRequestDTO = {
      categroyId: storage.categoryId,
      sections: this.schema.sections.map((section) => ({
        title: section.title,
        fields: section.fields.map((field) => ({
          key: field.key,
          value: Array.isArray(this.formData[field.key])
            ? this.formData[field.key].join(', ')
            : String(this.formData[field.key] ?? ''),
        })),
      })),
      filters: currentDocId
        ? [
            {
              key: 'documentId',
              value: storage.documentId,
            },
          ]
        : [],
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
  private updatePreviewStorage(): void {
    const storage = localStorage.getItem('document-preview');

    if (!storage || !this.schema) return;

    const preview = JSON.parse(storage);

    this.schema.sections.forEach((section) => {
      section.fields.forEach((field) => {
        if (preview.formData && preview.formData[field.key]) {
          if (
            typeof preview.formData[field.key] === 'object' &&
            preview.formData[field.key] !== null
          ) {
            preview.formData[field.key].value = this.formData[field.key];
          } else {
            preview.formData[field.key] = {
              label: field.label,
              value: this.formData[field.key],
            };
          }
        }
      });
    });

    localStorage.setItem('document-preview', JSON.stringify(preview));
    console.log('after save', JSON.parse(localStorage.getItem('document-preview')!));
  }
  private updateDocumentDataStorage(): void {
    const storage = localStorage.getItem('DocumentData');

    if (!storage || !this.schema) return;

    const request = JSON.parse(storage);

    request.sections.forEach((section: any) => {
      section.fields.forEach((field: any) => {
        if (Array.isArray(this.formData[field.key])) {
          field.value = this.formData[field.key].join(', ');
        } else {
          field.value = this.formData[field.key];
        }
      });
    });

    localStorage.setItem('DocumentData', JSON.stringify(request));
  }
  acceptSuggestion(key: string): void {
    const suggestion = this.suggestionFiled().get(key);

    if (!suggestion) {
      return;
    }
    // this.formData[key] = suggestion.suggestedText;
    if (Array.isArray(this.formData[key])) {
      this.formData[key] = [suggestion.suggestedText];
    } else {
      this.formData[key] = suggestion.suggestedText;
    }
    console.log('formData after update', this.formData);
    this.updatePreviewStorage();
    this.updateDocumentDataStorage();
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
  onFieldEdited(): void {
    this.calculateStatistics();
  }
  getFieldValue(key: string): string {
    const item = this.formData[key];
    if (!item) return '';
    return typeof item === 'object' ? (item.value ?? '') : item;
  }

  setFieldValue(key: string, newValue: string): void {
    if (typeof this.formData[key] === 'object' && this.formData[key] !== null) {
      this.formData[key].value = newValue;
    } else {
      this.formData[key] = newValue;
    }
    this.onFieldEdited();
  }
  isStandardInput(fieldType: string): boolean {
    const specialTypes = ['dynamic-list', 'dynamic-group-list', 'file', 'textarea'];
    return !specialTypes.includes(fieldType);
  }
  onCustomFieldsChange(fields: CustomField[]): void {
    this.customFields = fields;
    const storage = localStorage.getItem('document-preview');
    if (storage) {
      const data = JSON.parse(storage);
      data.customFields = this.customFields;
      localStorage.setItem('document-preview', JSON.stringify(data));
    }
  }
  getFinalPayload() {
    const extraData = this.customFields.reduce(
      (acc, field) => {
        if (field.label && field.value) {
          acc[`custom_${field.id}`] = {
            label: field.label,
            value: field.value,
          };
        }
        return acc;
      },
      {} as Record<string, any>,
    );

    return {
      ...this.formData,
      customFields: extraData,
    };
  }
}
