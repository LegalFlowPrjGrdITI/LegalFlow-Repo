import { GroupSubField } from './../../../../models/template-field.model';
import { CommonModule } from '@angular/common';
import { Component, forwardRef, Input } from '@angular/core';
import { ControlValueAccessor, FormsModule, NG_VALUE_ACCESSOR } from '@angular/forms';
import { NgIcon, provideIcons } from '@ng-icons/core';
import { lucideTrash2, lucidePlus } from '@ng-icons/lucide';
import { InputComponent } from '../../../../../../shared/ui/input-component/input-component';
import { Textarea } from '../../../../../../shared/ui/textarea/textarea';
import { Button } from '../../../../../../shared/ui/button/button';
// import { GroupSubField } from '../../../models/template-field.model';

@Component({
  selector: 'app-dynamic-group-list-field',
  standalone: true,
  imports: [CommonModule, FormsModule, InputComponent, Textarea, Button, NgIcon],
  providers: [
    provideIcons({ lucideTrash2, lucidePlus }),
    {
      provide: NG_VALUE_ACCESSOR,
      useExisting: forwardRef(() => DynamicGroupListField),
      multi: true,
    },
  ],
  templateUrl: './dynamic-group-list-field.html',
  styleUrl: './dynamic-group-list-field.css',
})
export class DynamicGroupListField implements ControlValueAccessor {
  @Input() groupFields: GroupSubField[] = [];
  
  @Input() addButtonLabel = 'إضافة عنصر آخر';
   
  items: Record<string, string>[] = [];
  disabled = false;

  onChange: (value: Record<string, string>[]) => void = () => {};
  onTouched: () => void = () => {};

  writeValue(val: Record<string, string>[]): void {
    this.items = val && val.length ? val : [this.emptyRow()];
  }

  registerOnChange(fn: (value: Record<string, string>[]) => void): void {
    this.onChange = fn;
  }

  registerOnTouched(fn: () => void): void {
    this.onTouched = fn;
  }

  setDisabledState(isDisabled: boolean): void {
    this.disabled = isDisabled;
  }

  updateField(index: number, key: string, value: string): void {
    this.items[index] = { ...this.items[index], [key]: value };
    this.emitChange();
  }

  addItem(): void {
    this.items.push(this.emptyRow());
    this.emitChange();
  }

  removeItem(index: number): void {
    if (this.items.length === 1) {
      this.items[0] = this.emptyRow();
    } else {
      this.items.splice(index, 1);
    }
    this.emitChange();
  }

  private emptyRow(): Record<string, string> {
    const row: Record<string, string> = {};
    for (const f of this.groupFields) row[f.key] = '';
    return row;
  }

  private emitChange(): void {
    this.onChange(this.items);
    this.onTouched();
  }
}