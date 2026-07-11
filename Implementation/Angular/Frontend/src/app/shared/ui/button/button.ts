import { Component, Input, Output, EventEmitter } from '@angular/core';
import { CommonModule } from '@angular/common';
@Component({
  selector: 'app-button',
  imports: [CommonModule],
  templateUrl: './button.html',
  styleUrl: './button.css',
})
export class Button {
  @Input() variant: 'primary' | 'teal' | 'outline' | 'text'| 'gold'  = 'primary';
  @Input() disabled = false;
  @Input() type: 'button' | 'submit' = 'button';

  @Output() onClick = new EventEmitter<MouseEvent>();

  getButtonClass(): string {
    return `btn btn-${this.variant}`;
  }
}
