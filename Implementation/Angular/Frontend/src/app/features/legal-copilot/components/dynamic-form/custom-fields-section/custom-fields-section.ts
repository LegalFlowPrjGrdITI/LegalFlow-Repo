import { CommonModule } from '@angular/common';
import { Component, EventEmitter, Output } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { NgIcon, provideIcons } from '@ng-icons/core';
import { lucidePlus, lucideTrash2 } from '@ng-icons/lucide';
import { InputComponent } from '../../../../../shared/ui/input-component/input-component';
import { Textarea } from '../../../../../shared/ui/textarea/textarea';
import { Button } from '../../../../../shared/ui/button/button';

export interface CustomField {
  id: string;
  label: string;
  type?: 'text' | 'textarea' ;
  value: string;
}


@Component({
  selector: 'app-custom-fields-section',
  imports: [CommonModule, FormsModule, InputComponent, Textarea, Button, NgIcon],
  providers: [provideIcons({ lucidePlus, lucideTrash2 })],
  templateUrl: './custom-fields-section.html',
  styleUrl: './custom-fields-section.css',
})
export class CustomFieldsSection {
  @Output() fieldsChange = new EventEmitter<CustomField[]>();

  fields: CustomField[] = [];
  isAdding = false;

  newLabel = '';
  newType: 'text' | 'textarea' = 'text';

  startAdding(): void {
    this.isAdding = true;
    this.newLabel = '';
    this.newType = 'text';
  }

  confirmAdd(): void {
    if (!this.newLabel.trim()) return;
    this.fields.push({
      id: crypto.randomUUID(),
      label: this.newLabel.trim(),
      type: this.newType,
      value: '',
    });
    this.isAdding = false;
    this.emitChange();
  }

  cancelAdd(): void {
    this.isAdding = false;
  }

  updateValue(field: CustomField, value: string): void {
    field.value = value;
    this.emitChange();
  }

  removeField(id: string): void {
    this.fields = this.fields.filter((f) => f.id !== id);
    this.emitChange();
  }

  private emitChange(): void {
    this.fieldsChange.emit(this.fields);
  }
}