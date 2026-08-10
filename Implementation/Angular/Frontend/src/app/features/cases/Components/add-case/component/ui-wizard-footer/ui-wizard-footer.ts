import { CommonModule } from '@angular/common';
import { Component, EventEmitter, Input, Output } from '@angular/core';

@Component({
  selector: 'app-ui-wizard-footer',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './ui-wizard-footer.html',
  styleUrl: './ui-wizard-footer.css'
})
export class UiWizardFooterComponent {

  @Input() firstStep = false;

  @Input() lastStep = false;

  @Output() previous = new EventEmitter<void>();

  @Output() next = new EventEmitter<void>();

  @Output() saveDraft = new EventEmitter<void>();

  @Output() cancel = new EventEmitter<void>();

  // ADD to the @Input list (wherever `lastStep`/`firstStep` are declared)
  @Input() isEditMode = false;

  @Input() isSubmitting = false;

}