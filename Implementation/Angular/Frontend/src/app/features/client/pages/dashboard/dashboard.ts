import { Component, inject, OnInit, signal } from '@angular/core';
import { JwtService } from '../../../auth/services/JwtService';

@Component({
  selector: 'app-dashboard',
  imports: [],
  templateUrl: './dashboard.html',
  styleUrl: './dashboard.css',
})
export class Dashboard implements OnInit {
  ngOnInit(): void {
    this.clientName.set(this.jwtToken.getUserName() ?? 'عميل');
  }
  clientName = signal('');
  private readonly jwtToken = inject(JwtService);
  // بيانات المستخدم
  userName = 'مروة';

  // القضايا
  cases = [
    {
      title: 'نزاع إيجار - شقة الإسكندرية',
      id: 'LC-2026-0847',
      status: 'active', // active | closed
      stage: 'جلسة المرافعة',
      progress: 60,
      lastUpdate: 'منذ 3 أيام',
    },
    {
      title: 'استشارة عقد عمل',
      id: 'LC-2026-0512',
      status: 'closed',
      closedDate: '20 فبراير 2026',
    },
  ];

  // الموعد القادم
  upcomingAppointment = {
    title: 'جلسة محكمة',
    dateTime: '25 مارس 2026، الساعة 10:00 صباحاً',
    location: 'محكمة الإسكندرية الابتدائية - نزاع إيجار الإسكندرية',
  };

  // نصيحة قانونية
  legalTip = 'يحق للمستأجر رفض زيادة الإيجار دون إنذار مسبق حسب القانون المصري';

  onViewCaseDetails(caseId: string): void {
    console.log('عرض تفاصيل القضية:', caseId);
  }

  onAddToCalendar(): void {
    console.log('إضافة الموعد للتقويم');
  }

  onQuickAction(action: string): void {
    console.log('إجراء سريع:', action);
  }
}
