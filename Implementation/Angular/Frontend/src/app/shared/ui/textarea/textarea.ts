import { CommonModule } from '@angular/common';
import { Component, forwardRef, Input } from '@angular/core';
import { ControlValueAccessor, FormsModule, NG_VALUE_ACCESSOR } from '@angular/forms';

/**
 * حقل نص طويل - نفس نمط app-input بالظبط (ControlValueAccessor)
 * بس بـ <textarea> بدل <input>. مستخدم لأي حقل محتاج نص حر
 * أطول من سطر واحد (زي "وصف موضوع الدعوى").
 */
@Component({
  selector: 'app-textarea',
  imports: [CommonModule, FormsModule],
  providers: [
    {
      provide: NG_VALUE_ACCESSOR,
      useExisting: forwardRef(() => Textarea),
      multi: true,
    },
  ],
  templateUrl: './textarea.html',
  styleUrl: './textarea.css',
})
export class Textarea implements ControlValueAccessor {
  @Input() placeholder = '';
  @Input() rows = 4;
  @Input() hasError = false;

  value = '';
  disabled = false;

  onChange: (value: string) => void = () => {};
  onTouched: () => void = () => {};

  writeValue(val: string): void {
    this.value = val || '';
  }

  registerOnChange(fn: (value: string) => void): void {
    this.onChange = fn;
  }

  registerOnTouched(fn: () => void): void {
    this.onTouched = fn;
  }

  setDisabledState(isDisabled: boolean): void {
    this.disabled = isDisabled;
  }

  onValueChange(newValue: string): void {
    this.value = newValue;
    this.onChange(newValue);
  }
}
