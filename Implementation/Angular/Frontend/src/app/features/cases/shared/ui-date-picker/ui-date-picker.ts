import { CommonModule } from '@angular/common';
import { Component, Input } from '@angular/core';
import { FormControl, ReactiveFormsModule } from '@angular/forms';

@Component({
  selector: 'app-ui-date-picker',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule
  ],
  templateUrl: './ui-date-picker.html',
  styleUrl: './ui-date-picker.css'
})
export class UiDatePickerComponent {

  @Input({ required: true })
  control!: FormControl;

  @Input()
  label = '';

  @Input()
  placeholder = '';

  @Input()
  required = false;

  @Input()
  readonly = false;

  @Input()
  min?: string;

  @Input()
  max?: string;

}