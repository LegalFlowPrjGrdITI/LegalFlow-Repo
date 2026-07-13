import { CommonModule } from '@angular/common';
import { Component, EventEmitter, Input, Output } from '@angular/core';
import { Button } from '../button/button';

@Component({
  selector: 'app-card',
  standalone: true,
  imports: [CommonModule, Button],
  templateUrl: './card.html',
  styleUrl: './card.css',
})
export class Card {
  @Input() widthPercent = '';

  @Input() icon = '';

  @Input() title = '';

  @Input() body = '';

  @Input() action = '';

  @Input() close = 'Close';

  @Input() showAction = false;

  @Input() showClose = false;

  @Output() actionClick = new EventEmitter<void>();

  @Output() closeClick = new EventEmitter<void>();

  get getWidth() {
    return this.widthPercent + '%';
  }
}
