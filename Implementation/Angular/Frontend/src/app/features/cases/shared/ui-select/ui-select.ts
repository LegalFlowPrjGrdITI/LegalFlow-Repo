import { SelectOption } from './../../cases/models/select-option';
import { CommonModule } from '@angular/common';
import { Component, Input } from '@angular/core';
import { FormControl, ReactiveFormsModule } from '@angular/forms';

@Component({
  selector: 'app-ui-select',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule
  ],
  templateUrl: './ui-select.html',
  styleUrl: './ui-select.css'
})
export class UiSelectComponent {

  @Input({ required: true })
  control!: FormControl;

  @Input()
  label = '';

  @Input()
  placeholder = 'اختر';

  @Input()
  required = false;

  @Input()
  options: SelectOption[] = [];

}