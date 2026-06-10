import { CommonModule } from '@angular/common';
import { Component, EventEmitter, forwardRef, Input, Output } from '@angular/core';
import { ControlValueAccessor, FormsModule, NG_VALUE_ACCESSOR, NgModel } from '@angular/forms';
import { provideIcons, NgIcon } from '@ng-icons/core';
import { lucideSearch } from '@ng-icons/lucide';

@Component({
  selector: 'app-input',
  imports: [CommonModule, FormsModule, NgIcon],
  providers: [
    {
      provide: NG_VALUE_ACCESSOR,
      useExisting: forwardRef(() => InputComponent),
      multi: true
    },
    provideIcons({lucideSearch})
  ],
  templateUrl: './input-component.html',
  styleUrl: './input-component.css',
})
export class InputComponent implements ControlValueAccessor  {
  @Input() placeholder = 'Enter text...';
  @Input() type = 'text';
  @Input() hasError = false;
  @Input() isSearch = false;

  value = '';
  disabled = false;

  onChange: any = () => {};
  onTouched: any = () => {};

   writeValue(val: any): void {
    this.value = val || '';
  }

  registerOnChange(fn: any): void {
    this.onChange = fn;
  }

  registerOnTouched(fn: any): void {
    this.onTouched = fn;
  }

  setDisabledState(isDisabled: boolean): void {
    this.disabled = isDisabled;
  }

  onInputValueChange(newValue: string) {
    this.value = newValue;
    this.onChange(newValue); 
  }

}