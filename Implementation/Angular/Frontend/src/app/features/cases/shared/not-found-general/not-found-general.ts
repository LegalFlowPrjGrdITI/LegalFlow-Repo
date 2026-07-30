import { CommonModule } from '@angular/common';
import { Component, Input, Output, EventEmitter } from '@angular/core';

@Component({
  selector: 'app-not-found',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './not-found-general.html',
  styleUrl: './not-found-general.css'
})
export class NotFoundComponent {

  @Input() title = 'العنصر غير موجود';
  @Input() message = 'تعذر العثور على العنصر المطلوب — قد يكون قد حُذف أو أن الرابط غير صحيح.';
  @Input() buttonLabel = 'العودة';

  @Output() action = new EventEmitter<void>();

  onButtonClick(): void {
    this.action.emit();
  }
}