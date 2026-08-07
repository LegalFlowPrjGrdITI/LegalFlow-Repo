import { WizardStep } from './../../cases/models/wizard-step.';
import { CommonModule } from '@angular/common';
import { Component, Input } from '@angular/core';
// import { WizardStep } from '../../models/wizard-step';

@Component({
  selector: 'app-ui-stepper',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './ui-stepper.html',
  styleUrl: './ui-stepper.css'
})
export class UiStepperComponent {

  @Input({ required: true })
  steps: WizardStep[] = [];

  @Input()
  currentStep = 0;

}