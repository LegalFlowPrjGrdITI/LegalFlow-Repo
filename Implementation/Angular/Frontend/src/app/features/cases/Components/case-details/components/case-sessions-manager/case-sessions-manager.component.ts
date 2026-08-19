import {
  ChangeDetectionStrategy,
  Component,
  EventEmitter,
  Input,
  OnChanges,
  Output,
  inject,
} from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';

import { ToastService } from '../../../../../../shared/ui/toast/toast.service';
import {
  SessionDto,
  SessionService,
} from '../../../../services/session.service';

const SESSION_TYPE_LABEL: Record<number, string> = {
  1: 'جلسة محكمة',
  2: 'اجتماع عميل',
  3: 'استشارة',
  4: 'متابعة',
  5: 'أخرى',
};

const SESSION_STATUS_LABEL: Record<number, string> = {
  1: 'مجدولة',
  2: 'مكتملة',
  3: 'ملغاة',
  4: 'مؤجلة',
};

const SESSION_TYPE_BADGE: Record<number, string> = {
  1: 'badge--court',
  2: 'badge--meeting',
  3: 'badge--consult',
  4: 'badge--followup',
  5: 'badge--other',
};

const SESSION_STATUS_BADGE: Record<number, string> = {
  1: 'badge--scheduled',
  2: 'badge--completed',
  3: 'badge--cancelled',
  4: 'badge--postponed',
};

@Component({
  selector: 'app-case-sessions-manager',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './case-sessions-manager.component.html',
  styleUrl: './case-sessions-manager.component.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class CaseSessionsManagerComponent implements OnChanges {
  @Input({ required: true }) sessions: SessionDto[] = [];
  @Input({ required: true }) caseId: string = '';
  @Output() sessionsChanged = new EventEmitter<void>();

  private router = inject(Router);
  private sessionService = inject<SessionService>(SessionService);
  private toast = inject<ToastService>(ToastService);

  readonly typeLabels = SESSION_TYPE_LABEL;
  readonly statusLabels = SESSION_STATUS_LABEL;
  readonly typeBadgeClass = SESSION_TYPE_BADGE;
  readonly statusBadgeClass = SESSION_STATUS_BADGE;

  ngOnChanges(): void {}

  navigateToAdd(): void {
    this.router.navigate(['/lawyer/sessions/add'], {
      queryParams: {
        caseId: this.caseId,
        returnUrl: `/lawyer/cases/case-details/${this.caseId}`,
      },
    });
  }

  navigateToView(session: SessionDto): void {
    this.router.navigate(['/lawyer/sessions/details', session.id], {
      queryParams: { returnUrl: `/lawyer/cases/case-details/${this.caseId}` },
    });
  }

  navigateToEdit(session: SessionDto): void {
    this.router.navigate(['/lawyer/sessions/edit', session.id], {
      queryParams: {
        caseId: this.caseId,
        returnUrl: `/lawyer/cases/case-details/${this.caseId}`,
      },
    });
  }

  deleteSession(session: SessionDto): void {
    const confirmed = confirm(`هل تريد حذف الجلسة "${session.title}"؟`);
    if (!confirmed) return;

    this.sessionService.DeleteSession(session.id).subscribe({
      next: () => {
        this.sessionsChanged.emit();
        this.toast.show('تم حذف الجلسة بنجاح', 'success');
      },
      error: (err: unknown) => {
        console.error(err);
        this.toast.show('حدث خطأ أثناء حذف الجلسة', 'error');
      },
    });
  }

  formatSessionDate(dateStr: string): string {
    return new Date(dateStr).toLocaleDateString('ar-EG', {
      year: 'numeric',
      month: 'long',
      day: 'numeric',
    });
  }

  formatSessionTime(dateStr: string): string {
    return new Date(dateStr).toLocaleTimeString('ar-EG', {
      hour: '2-digit',
      minute: '2-digit',
    });
  }
}
