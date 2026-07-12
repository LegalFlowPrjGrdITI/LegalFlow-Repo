import { CommonModule } from '@angular/common';
import { Component, forwardRef, Input } from '@angular/core';
import { ControlValueAccessor, FormsModule, NG_VALUE_ACCESSOR } from '@angular/forms';
import { InputComponent } from '../../../../../../shared/ui/input-component/input-component';
import { Button } from '../../../../../../shared/ui/button/button';
import { NgIcon, provideIcons } from "@ng-icons/core";
import { lucideTrash2 } from '@ng-icons/lucide';


@Component({
  selector: 'app-dynamic-list-field',
  imports: [CommonModule, FormsModule, InputComponent, Button, NgIcon],
  providers: [
     provideIcons({
      lucideTrash2
    }),
    {
      provide: NG_VALUE_ACCESSOR,
      useExisting: forwardRef(() => DynamicListField),
      multi: true,
    },
  ],
  templateUrl: './dynamic-list-field.html',
  styleUrl: './dynamic-list-field.css',
})
export class DynamicListField implements ControlValueAccessor {
  @Input() addButtonLabel = 'إضافة عنصر جديد';
  @Input() itemPlaceholder = 'اكتب هنا...';

  items: string[] = [''];
  disabled = false;

  onChange: (value: string[]) => void = () => {};
  onTouched: () => void = () => {};

  writeValue(val: string[]): void {
    this.items = val && val.length ? val : [''];
  }

  registerOnChange(fn: (value: string[]) => void): void {
    this.onChange = fn;
  }

  registerOnTouched(fn: () => void): void {
    this.onTouched = fn;
  }

  setDisabledState(isDisabled: boolean): void {
    this.disabled = isDisabled;
  }

  updateItem(index: number, value: string): void {
    this.items[index] = value;
    this.emitChange();
  }

  addItem(): void {
    this.items.push('');
    this.emitChange();
  }

  removeItem(index: number): void {
    if (this.items.length === 1) {
      this.items[0] = '';
    } else {
      this.items.splice(index, 1);
    }
    this.emitChange();
  }

  private emitChange(): void {
    this.onChange(this.items);
    this.onTouched();
  }
}
