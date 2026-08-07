import { CommonModule } from '@angular/common';
import { Component, Input } from '@angular/core';
import { FormControl, ReactiveFormsModule } from '@angular/forms';

@Component({
  selector: 'app-ui-checkbox',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule
  ],
  templateUrl: './ui-checkbox.html',
  styleUrl: './ui-checkbox.css'
})
export class UiCheckboxComponent {

  @Input({ required: true })
  control!: FormControl<boolean | null>;

  @Input()
  label = '';

  @Input()
  hint = '';

  @Input()
  id = `checkbox-${Math.random().toString(36).substring(2, 9)}`;

  @Input()
  disabled = false;

}