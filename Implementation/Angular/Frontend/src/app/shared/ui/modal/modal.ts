import { Component, EventEmitter, Input, Output } from '@angular/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-modal',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './modal.html',
  styleUrl: './modal.css',
})
export class Modal {
   @Input() open = false;

  @Input() closeOnBackdrop = true;

  @Output() closed = new EventEmitter<void>();

  close() {
    this.closed.emit();
  }

  backdropClick() {
    if (this.closeOnBackdrop) {
      this.close();
    }
  }
}
