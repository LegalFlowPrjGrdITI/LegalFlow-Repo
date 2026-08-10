import { CommonModule } from '@angular/common';
import { Component, Input } from '@angular/core';
import { FormControl, ReactiveFormsModule } from '@angular/forms';

@Component({
  selector: 'app-ui-input',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule
  ],
  templateUrl: './ui-input.html',
  styleUrl: './ui-input.css'
})
export class UiInputComponent {

  @Input({ required: true })
  control!: FormControl;

  @Input()
  label = '';

  @Input()
  placeholder = '';

  @Input()
  type: 'text' | 'email' | 'password' | 'number' | 'tel' |'time' = 'text';

  @Input()
  readonly = false;

  @Input()
  disabled = false;

  @Input()
  required = false;

  @Input()
  hint = '';

  @Input()
  maxLength?: number;

//   <app-ui-input
//     label="عنوان القضية"
//     placeholder="أدخل عنوان القضية"
//     [required]="true"
//     [control]="form.controls.title">
// </app-ui-input>
}