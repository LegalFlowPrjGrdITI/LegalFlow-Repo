import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { SessionService } from '../../services/session.service';
import { SessionDetailsResponse, SessionType, SessionStatus } from '../../models/session.model';
import { Button } from '../../../../shared/ui/button/button';

@Component({
  selector: 'app-session-details',
  standalone: true,
  imports: [CommonModule, RouterLink, Button],
  templateUrl: './session-details.html',
  styleUrl: './session-details.css',
})
export class SessionDetails implements OnInit {
  session: SessionDetailsResponse | null = null;
  loading = false;
  errorMessage = '';

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private sessionService: SessionService,
    private cdr: ChangeDetectorRef,
  ) {}

  ngOnInit(): void {
    const id = this.route.snapshot.paramMap.get('id');
    if (id) {
      this.loadSession(id);
    }
  }

  loadSession(id: string): void {
    this.loading = true;

    this.sessionService.getById(id).subscribe({
      next: (res: any) => {
        this.session = res.data ?? res;

        this.loading = false;

        this.cdr.detectChanges();
      },

      error: (err) => {
        console.error(err);

        this.errorMessage = 'حدث خطأ أثناء تحميل بيانات الجلسة';

        this.loading = false;

        this.cdr.detectChanges();
      },
    });
  }

  getTypeLabel(type: SessionType): string {
    const map: Record<number, string> = {
      1: 'جلسة محكمة',
      2: 'اجتماع عميل',
      3: 'استشارة',
      4: 'متابعة',
      5: 'أخرى',
    };
    return map[type] ?? 'غير محدد';
  }

  getTypeClass(type: SessionType): string {
    const map: Record<number, string> = {
      1: 'badge--court',
      2: 'badge--meeting',
      3: 'badge--consult',
      4: 'badge--followup',
      5: 'badge--other',
    };
    return map[type] ?? 'badge--other';
  }

  getStatusLabel(status: SessionStatus): string {
    const map: Record<number, string> = {
      1: 'مجدولة',
      2: 'مكتملة',
      3: 'ملغاة',
      4: 'مؤجلة',
    };
    return map[status] ?? 'غير محدد';
  }

  getStatusClass(status: SessionStatus): string {
    const map: Record<number, string> = {
      1: 'badge--scheduled',
      2: 'badge--completed',
      3: 'badge--cancelled',
      4: 'badge--postponed',
    };
    return map[status] ?? 'badge--other';
  }

  formatDate(dateStr: string): string {
    return new Date(dateStr).toLocaleDateString('ar-EG', {
      weekday: 'long',
      year: 'numeric',
      month: 'long',
      day: 'numeric',
    });
  }

  formatTime(dateStr: string): string {
    return new Date(dateStr).toLocaleTimeString('ar-EG', {
      hour: '2-digit',
      minute: '2-digit',
    });
  }

  goBack(): void {
    this.router.navigate(['/lawyer/sessions/calendar']);
  }

  goEdit(): void {
    if (this.session) {
      this.router.navigate(['/lawyer/sessions/edit', this.session.id]);
    }
  }
  isSending = false;

  sendReminder(): void {
    this.isSending = true;

    this.sessionService.sendSessionReminders().subscribe({
      next: (res) => {
        this.isSending = false;
        alert(res?.message || 'تم إرسال التذكير بنجاح!');
      },
      error: (err) => {
        this.isSending = false;
        console.error('Error sending reminder', err);
      },
    });
  }
}
