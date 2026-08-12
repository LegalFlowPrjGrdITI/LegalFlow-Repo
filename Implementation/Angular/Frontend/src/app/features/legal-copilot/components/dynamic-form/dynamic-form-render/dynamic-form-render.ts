import { CommonModule } from '@angular/common';
import { Component, EventEmitter, Input, OnInit, Output } from '@angular/core';
import {
  AbstractControl,
  FormControl,
  FormGroup,
  ReactiveFormsModule,
  ValidationErrors,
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
  TemplateFieldValidation,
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

  @Input() fields: CustomField[] = [];
  @Output() fieldsChange = new EventEmitter<CustomField[]>();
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
    const storage = localStorage.getItem('document-preview');

    if (storage) {
      const preview = JSON.parse(storage);

      Object.keys(preview.formData).forEach((key) => {
        if (this.form.contains(key)) {
          this.form.get(key)?.setValue(preview.formData[key].value);
        }
      });
    }
  }

  // fileValidator(validation: TemplateFieldValidation): ValidatorFn {
  //   return (control: AbstractControl): ValidationErrors | null => {
  //     const file = control.value as File[];
  //     if (!file) return null;

  //     const errors: ValidationErrors = {};

  //     if (validation.allowedExtensions) {
  //       const fileExtension = file.name.split('.').pop()?.toLowerCase() || '';
  //       if (!validation.allowedExtensions.includes(fileExtension)) {
  //         errors['invalidExtension'] = { allowed: validation.allowedExtensions.join(', ') };
  //       }
  //     }

  //     if (validation.maxFileSizeMB) {
  //       const fileSizeMB = file.size / (1024 * 1024);
  //       if (fileSizeMB > validation.maxFileSizeMB) {
  //         errors['fileTooLarge'] = { max: validation.maxFileSizeMB, actual: fileSizeMB };
  //       }
  //     }

  //     return Object.keys(errors).length > 0 ? errors : null;
  //   };
  // }
fileValidator(validation: TemplateFieldValidation): ValidatorFn {
  return (control: AbstractControl): ValidationErrors | null => {
    const value = control.value;

    // 👇 1. حزام أمان: لو الحقل فاضي أو مش مصفوفة، اخرج فوراً ومن غير أخطاء
    if (!value || !Array.isArray(value) || value.length === 0) {
      return null; 
    }

    const errors: ValidationErrors = {};

    // 2. اللوب الآمنة على الملفات
    for (const file of value) {
      // 👇 2. تأكيد إضافي إن الكائن هو ملف فعلاً وله اسم قبل ما نعمل split
      if (!file || !file.name) {
        continue;
      }

      // أ) التأكد من الامتداد
      if (validation.allowedExtensions) {
        const fileExtension = file.name.split('.').pop()?.toLowerCase() || '';
        if (!validation.allowedExtensions.includes(fileExtension)) {
          errors['invalidExtension'] = { allowed: validation.allowedExtensions.join(', ') };
          break; 
        }
      }

      // ب) التأكد من الحجم
      if (validation.maxFileSizeMB) {
        const fileSizeMB = file.size / (1024 * 1024);
        if (fileSizeMB > validation.maxFileSizeMB) {
          errors['fileTooLarge'] = { max: validation.maxFileSizeMB, actual: fileSizeMB };
          break;
        }
      }
    }

    return Object.keys(errors).length > 0 ? errors : null;
  };
}
  private buildValidators(field: TemplateFieldSchema): ValidatorFn[] {
    const validators: ValidatorFn[] = [];
    if (field.required) validators.push(Validators.required);

    const v = field.validation;
    if (v?.minLength && field.type !== 'dynamic-list')
    validators.push(Validators.minLength(v.minLength));

  if (v?.maxLength && field.type !== 'dynamic-list')
    validators.push(Validators.maxLength(v.maxLength));

    if (v?.minLength) validators.push(Validators.minLength(v.minLength));
    if (v?.maxLength) validators.push(Validators.maxLength(v.maxLength));
    if (v?.min !== undefined) validators.push(Validators.min(v.min));
    if (v?.max !== undefined) validators.push(Validators.max(v.max));
    if (v?.pattern) validators.push(Validators.pattern(v.pattern));
    if (field.type === 'file' && field.validation) {
      validators.push(this.fileValidator(field.validation));
    }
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
    if (control.errors['invalidExtension']) {
      return `صيغة الملف غير مدعومة. الصيغ المسموحة: ${control.errors['invalidExtension'].allowed}`;
    }
    if (control.errors['fileTooLarge']) {
      return `حجم الملف كبير جداً. الحد الأقصى المسموح به هو ${control.errors['fileTooLarge'].max} ميجابايت`;
    }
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
  onFormFileSelected(files: File[], controlName: string) {
  const control = this.form.get(controlName);
  if (control) {
    control.setValue(files.length > 0 ? files : null); 
    control.markAsDirty();
    control.markAsTouched();
    control.updateValueAndValidity({ emitEvent: true });

  }
}
}
