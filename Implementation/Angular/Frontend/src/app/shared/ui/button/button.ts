import { CommonModule } from '@angular/common';
import { Component, EventEmitter, Input, Output } from '@angular/core';
@Component({
  selector: 'app-button',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './button.html',
  styleUrl: './button.css',
})
export class Button {
  @Input() variant: 'primary' | 'teal' | 'outline' | 'text' = 'primary';
  @Input() disabled = false;
  @Input() type: 'button' | 'submit' = 'button';

  @Output() onClick = new EventEmitter<MouseEvent>();

  getButtonClass(): string {
    return `btn btn-${this.variant}`;
  }
}
