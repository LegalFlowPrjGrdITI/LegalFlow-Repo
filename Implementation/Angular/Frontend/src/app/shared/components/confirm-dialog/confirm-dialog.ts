import { Component, EventEmitter, Input, Output } from '@angular/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-confirm-dialog',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './confirm-dialog.html',
  styleUrl: './confirm-dialog.css'
})
export class ConfirmDialog {

  @Input() visible = false;
  @Input() title = 'تأكيد الحذف';
  @Input() message = 'هل أنت متأكد من هذا الإجراء؟';
  @Input() confirmText = 'حذف';
  @Input() cancelText = 'إلغاء';

  @Output() confirm = new EventEmitter<void>();
  @Output() cancel = new EventEmitter<void>();

  onConfirm() {
    this.confirm.emit();
  }

  onCancel() {
    this.cancel.emit();
  }

  onOverlayClick() {
    this.cancel.emit();
  }

  stopPropagation(event: Event) {
    event.stopPropagation();
  }
}