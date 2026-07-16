import { CommonModule } from '@angular/common';
import { Component, Input, OnInit } from '@angular/core';
import {
  FormControl,
  FormGroup,
  ReactiveFormsModule,
  ValidatorFn,
  Validators,
} from '@angular/forms';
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
import {
  DocumentTemplateSchema,
  TemplateFieldSchema,
  TemplateFieldType,
} from '../../../models/template-field.model';
import { InputComponent } from '../../../../../shared/ui/input-component/input-component';
import { Textarea } from '../../../../../shared/ui/textarea/textarea';
import { FileUpload } from '../../../../../shared/ui/file-upload/file-upload';
import { DynamicListField } from '../fields/dynamic-list-field/dynamic-list-field';
import { CustomField, CustomFieldsSection } from '../custom-fields-section/custom-fields-section';

@Component({
  selector: 'app-dynamic-form-renderer',
  imports: [
    CommonModule,
    ReactiveFormsModule,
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
  submitAttempted = false;

  ngOnInit(): void {
    for (const section of this.schema.sections) {
      for (const field of section.fields) {
        const initialValue =
          field.type === 'dynamic-list' ? [''] : field.type === 'dynamic-group-list' ? [] : '';

        this.form.addControl(field.key, new FormControl(initialValue, this.buildValidators(field)));
      }
    }
  }

  private buildValidators(field: TemplateFieldSchema): ValidatorFn[] {
    const validators: ValidatorFn[] = [];
    if (field.required) validators.push(Validators.required);

    const v = field.validation;
    if (v?.minLength) validators.push(Validators.minLength(v.minLength));
    if (v?.maxLength) validators.push(Validators.maxLength(v.maxLength));
    if (v?.min !== undefined) validators.push(Validators.min(v.min));
    if (v?.max !== undefined) validators.push(Validators.max(v.max));
    if (v?.pattern) validators.push(Validators.pattern(v.pattern));

    return validators;
  }

  isFieldInvalid(key: string): boolean {
    const control = this.form.get(key);
    return (
      !!control && control.invalid && (control.touched || control.dirty || this.submitAttempted)
    );
  }

  getFieldErrorMessage(field: TemplateFieldSchema): string {
    const control = this.form.get(field.key);
    if (!control?.errors) return '';

    if (control.errors['required']) return 'هذا الحقل مطلوب';
    if (control.errors['maxlength'])
      return `الحد الأقصى ${control.errors['maxlength'].requiredLength} حرف`;
    if (control.errors['minlength'])
      return `الحد الأدنى ${control.errors['minlength'].requiredLength} حرف`;
    if (control.errors['min'] !== undefined) return 'القيمة يجب أن تكون رقمًا موجبًا';
    if (control.errors['pattern']) return field.validation?.patternErrorMessage || 'صيغة غير صحيحة';
    return 'قيمة غير صالحة';
  }

  onCustomFieldsChange(fields: CustomField[]): void {
    this.customFields = fields;
  }

  getFormValue(): { data: Record<string, unknown>; customFields: Omit<CustomField, 'id'>[] } {
    const data: Record<string, any> = {};

    for (const section of this.schema.sections) {
      for (const field of section.fields) {
        data[field.key] = {
          label: field.label,
          value: this.form.get(field.key)?.value,
        };
      }
    }

    return {
      data,
      customFields: this.customFields.map(({ label, value }) => ({
        label,
        value,
      })),
    };
  }

  isFullWidthField(type: TemplateFieldType): boolean {
    return (
      type === 'textarea' ||
      type === 'dynamic-list' ||
      type === 'file' ||
      type === 'dynamic-group-list'
    );
  }

  onFilesSelected(fieldKey: string, files: File[]): void {
    this.form.get(fieldKey)?.setValue(files);
  }

  validateAndFocus(): boolean {
    this.submitAttempted = true;
    this.form.markAllAsTouched();
    this.form.updateValueAndValidity();
    if (this.form.invalid) {
      const firstInvalidElement = document.querySelector('.ng-invalid');
      setTimeout(() => {
        if (firstInvalidElement) {
          firstInvalidElement.scrollIntoView({ behavior: 'smooth', block: 'center' });
          const input = firstInvalidElement.querySelector('input, textarea') as HTMLElement;
          if (input) input.focus();
        }
      }, 100);
      return false;
    }
    return true;
  }
}
