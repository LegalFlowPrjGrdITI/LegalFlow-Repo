import { CommonModule } from '@angular/common';
import {
  Component,
  EventEmitter,
  HostListener,
  Input,
  Output,
} from '@angular/core';

@Component({
  selector: 'app-modal',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './modal.html',
  styleUrls: ['./modal.css'],
})
export class ModalComponent {
  @Input() open = false;

  @Input() closeOnBackdrop = true;

  @Input() closeOnEscape = true;

  @Output() closed = new EventEmitter<void>();

  close() {
    this.closed.emit();
  }

  backdropClick() {
    if (this.closeOnBackdrop) {
      this.close();
    }
  }

  @HostListener('document:keydown.escape')
  onEscape() {
    if (this.open && this.closeOnEscape) {
      this.close();
    }
  }
}