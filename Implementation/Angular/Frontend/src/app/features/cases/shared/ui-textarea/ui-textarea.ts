import { CommonModule } from '@angular/common';
import { Component, Input } from '@angular/core';
import { FormControl, ReactiveFormsModule } from '@angular/forms';

@Component({
  selector: 'app-ui-textarea',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule
  ],
  templateUrl: './ui-textarea.html',
  styleUrl: './ui-textarea.css'
})
export class UiTextareaComponent {

  @Input({ required: true })
  control!: FormControl;

  @Input()
  label = '';

  @Input()
  placeholder = '';

  @Input()
  required = false;

  @Input()
  rows = 4;

  @Input()
  readonly = false;

  @Input()
  hint = '';

  @Input()
  maxLength?: number;

}