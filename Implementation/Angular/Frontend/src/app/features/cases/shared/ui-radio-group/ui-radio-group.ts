import { RadioOption } from '../../models/radio-option';
import { CommonModule } from '@angular/common';
import { Component, Input } from '@angular/core';
import { FormControl, ReactiveFormsModule } from '@angular/forms';

@Component({
  selector: 'app-ui-radio-group',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule
  ],
  templateUrl: './ui-radio-group.html',
  styleUrl: './ui-radio-group.css'
})
export class UiRadioGroupComponent {

  private static nextId = 0;
  uid = UiRadioGroupComponent.nextId++;

  @Input({ required: true })
  control!: FormControl;

  @Input()
  label = '';

  @Input()
  required = false;

  @Input()
  options: RadioOption[] = [];

  @Input()
  inline = true;

}