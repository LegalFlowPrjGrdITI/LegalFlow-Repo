import { CommonModule } from '@angular/common';
import { Button } from '../button/button'; // اضبط المسار حسب مكان مكون الـ Button لديك
import { Component, Input, Output,EventEmitter } from '@angular/core';

@Component({
  selector: 'app-confirm-modal',
  standalone: true,
  imports: [CommonModule, Button],
  templateUrl: './confirm-modal.html',
  styleUrls: ['./confirm-modal.css'],
})
export class ConfirmModal {
  @Input() isOpen: boolean = false;
  @Input() title: string = 'تأكيد الإجراء';
  @Input() message: string = 'هل أنت تأكد من الاستمرار؟';
  @Input() confirmText: string = 'تأكيد';
  @Input() cancelText: string = 'إلغاء';
  @Input() confirmVariant: 'danger' | 'teal' | 'gold' = 'danger';

  @Output() confirmed = new EventEmitter<void>();
  @Output() cancelled = new EventEmitter<void>();

  onConfirm() {
    this.confirmed.emit();
  }

  onCancel() {
    this.cancelled.emit();
  }
}
