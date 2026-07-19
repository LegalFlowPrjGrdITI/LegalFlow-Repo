import { CommonModule } from '@angular/common';
import { Component, Input } from '@angular/core';
import { FormGroup } from '@angular/forms';

@Component({
  selector: 'app-ui-case-summary-card',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './ui-summary-card.html',
  styleUrl: './ui-summary-card.css'
})
export class UiCaseSummaryCardComponent {

  @Input({ required: true })
  basicForm!: FormGroup;

  @Input({ required: true })
  clientForm!: FormGroup;

  @Input()
  currentStepTitle = '';

}