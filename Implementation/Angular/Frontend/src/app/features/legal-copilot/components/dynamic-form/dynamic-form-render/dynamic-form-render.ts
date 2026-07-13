// import { DynamicGroupListField } from './../../fields/dynamic-group-list-field/dynamic-group-list-field';
import { CommonModule } from '@angular/common';
import { Component, Input, OnInit } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { NgIcon, provideIcons } from '@ng-icons/core';
import {
  lucideBriefcase,
  lucideUsers,
  lucideFileText,
  lucideList,
  lucideGavel,
  lucideTarget,
  lucidePaperclip,
  lucidePlus,
} from '@ng-icons/lucide';
import { DocumentTemplateSchema, TemplateFieldType } from '../../../models/template-field.model';
import { InputComponent } from '../../../../../shared/ui/input-component/input-component';
import { Textarea } from '../../../../../shared/ui/textarea/textarea';
import { FileUpload } from '../../../../../shared/ui/file-upload/file-upload';
import { DynamicListField } from '../fields/dynamic-list-field/dynamic-list-field';
import { CustomField, CustomFieldsSection } from '../custom-fields-section/custom-fields-section';
import { DynamicGroupListField } from '../fields/dynamic-group-list-field/dynamic-group-list-field';

@Component({
  selector: 'app-dynamic-form-renderer',
  imports: [
    CommonModule,
    ReactiveFormsModule,
    DynamicGroupListField, // NEW
 
    InputComponent,
    Textarea,
    FileUpload,
    DynamicListField,
    CustomFieldsSection,
    NgIcon,
  ],
  providers: [
    provideIcons({
      lucideBriefcase,
      lucideUsers,
      lucideFileText,
      lucideList,
      lucideGavel,
      lucideTarget,
      lucidePaperclip,
      lucidePlus,
    }),
  ],
  templateUrl: './dynamic-form-render.html',
  styleUrl: './dynamic-form-render.css',
})
export class DynamicFormRenderer implements OnInit {
  @Input({ required: true }) schema!: DocumentTemplateSchema;

  form = new FormGroup({});
  customFields: CustomField[] = [];

  ngOnInit(): void {
    for (const section of this.schema.sections) {
      for (const field of section.fields) {
        const initialValue = 
                  field.type === 'dynamic-list' ? [''] :
                  field.type === 'dynamic-group-list' ? [] :   // NEW
                   '';
        
        this.form.addControl(
          field.key,
          new FormControl(initialValue, field.required ? Validators.required : [])
        );
      }
    }
  }

  onCustomFieldsChange(fields: CustomField[]): void {
    this.customFields = fields;
  }

  getFormValue(): { data: Record<string, unknown>; customFields: Omit<CustomField, 'id'>[] } {
    return {
      data: this.form.value,
      customFields: this.customFields.map(({ label, type, value }) => ({ label, type, value })),
    };
  }

  isFullWidthField(type: TemplateFieldType): boolean {
    return type === 'textarea' || type === 'dynamic-list' || type === 'file' ||type==="dynamic-group-list";
  }
  onFilesSelected(fieldKey: string, files: File[]): void {
  this.form.get(fieldKey)?.setValue(files);
}
}