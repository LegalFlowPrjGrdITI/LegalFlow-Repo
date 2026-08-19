import { CommonModule } from '@angular/common';
import { ChangeDetectorRef, Component, OnInit, signal } from '@angular/core';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { Button } from '../../../../shared/ui/button/button';
import { ToastService } from '../../../../shared/ui/toast/toast.service';
import { SessionDetailsResponse, SessionStatus, SessionType } from '../../models/session.model';
import { SessionService } from '../../services/session.service';
// استيراد أيقونات Lucide
import {
  AlertTriangle,
  ArrowRight,
  Bell,
  Calendar,
  ClipboardList,
  Clock,
  FileText,
  Info,
  LucideAngularModule,
  MapPin,
  Pencil,
  Scale,
} from 'lucide-angular';

@Component({
  selector: 'app-session-details',
  standalone: true,
  imports: [
    CommonModule,
    RouterLink,
    Button,
    LucideAngularModule, // إضافة الموديول هنا
  ],
  templateUrl: './session-details.html',
  styleUrl: './session-details.css',
})
export class SessionDetails implements OnInit {
  // تعريف الأيقونات لاستخدامها في القالب
  readonly icons = {
    bell: Bell,
    alert: AlertTriangle,
    clipboard: ClipboardList,
    calendar: Calendar,
    clock: Clock,
    mapPin: MapPin,
    fileText: FileText,
    scale: Scale,
    info: Info,
    arrowRight: ArrowRight,
    pencil: Pencil,
  };

  session: SessionDetailsResponse | null = null;
  loading = signal(false);
  errorMessage = '';
  isSending = signal(false);

  constructor(
    private _toast: ToastService,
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
    this.loading.set(true);

    this.sessionService.getById(id).subscribe({
      next: (res: any) => {
        this.session = res.data ?? res;
        this.loading.set(false);
        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error(err);
        this.errorMessage = 'حدث خطأ أثناء تحميل بيانات الجلسة';
        this.loading.set(false);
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
    const returnUrl = this.route.snapshot.queryParamMap.get('returnUrl');
    if (returnUrl) {
      this.router.navigateByUrl(returnUrl);
    } else {
      this.router.navigate(['/lawyer/sessions']);
    }
  }

  goEdit(): void {
    if (this.session) {
      const returnUrl = this.route.snapshot.queryParamMap.get('returnUrl');
      this.router.navigate(['/lawyer/sessions/edit', this.session.id], {
        queryParams: returnUrl ? { returnUrl } : undefined,
      });
    }
  }

  sendReminder(): void {
    this.isSending.set(true);

    this.sessionService.sendSessionReminders().subscribe({
      next: (res) => {
        this.isSending.set(false);
        this._toast.show('تم إرسال التذكير بنجاح!', 'success');
      },
      error: (err) => {
        this.isSending.set(false);
        console.error('Error sending reminder', err);
      },
    });
  }
}
