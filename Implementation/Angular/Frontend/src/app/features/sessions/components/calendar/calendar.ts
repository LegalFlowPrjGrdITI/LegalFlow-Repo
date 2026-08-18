import { CommonModule } from '@angular/common';
import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { SessionCalendarResponse, SessionType } from '../../models/session.model';
import { SessionService } from '../../services/session.service';
interface CalendarDay {
  date: Date;
  dayNumber: number;
  currentMonth: boolean;
  sessions: SessionCalendarResponse[];
  isToday: boolean;
}

@Component({
  selector: 'app-calendar',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './calendar.html',
  styleUrl: './calendar.css',
})
export class Calendar implements OnInit {
  currentDate = new Date();

  days: CalendarDay[] = [];

  sessions: SessionCalendarResponse[] = [];
  filteredSessions: SessionCalendarResponse[] = [];
  upcomingSessions: SessionCalendarResponse[] = [];
  pastSessions: SessionCalendarResponse[] = [];

  monthName = '';
  loading = false;

  readonly weekDays = ['السبت', 'الأحد', 'الاثنين', 'الثلاثاء', 'الأربعاء', 'الخميس', 'الجمعة'];

  filters = [
    { label: 'جلسات محكمة', type: SessionType.CourtSession, checked: true },
    { label: 'اجتماعات', type: SessionType.ClientMeeting, checked: true },
    { label: 'استشارات', type: SessionType.Consultation, checked: true },
    { label: 'متابعة', type: SessionType.FollowUp, checked: true },
    { label: 'أخرى', type: SessionType.Other, checked: true },
  ];

  selectedTypes: number[] = this.filters.map((f) => f.type);

  constructor(
    private sessionService: SessionService,
    private router: Router,
    private route: ActivatedRoute,
    private cd: ChangeDetectorRef,
  ) {}

  ngOnInit(): void {
    this.loadSessions();
  }

  loadSessions(): void {
    this.loading = true;
    this.sessionService.getCalendarSessions().subscribe({
      next: (res: any) => {
        console.log("res : ",res)
        this.sessions = res.data ?? [];

        this.applyFilters();

        this.loading = false;
        
        this.cd.detectChanges();
      },
      error: (err) => {
        console.error(err);
        this.loading = false;
      },
    });
  }

  applyFilters(): void {
    this.filteredSessions = this.sessions.filter((s) => this.selectedTypes.includes(s.type));

    this.updateUpcoming();

    this.updatePastSessions();

    this.generateCalendar();
    this.cd.detectChanges();
  }

  toggleFilter(filter: any): void {
    filter.checked = !filter.checked;
    this.selectedTypes = this.filters.filter((f) => f.checked).map((f) => f.type);
    this.applyFilters();
  }

  generateCalendar(): void {
    this.days = [];

    const year = this.currentDate.getFullYear();
    const month = this.currentDate.getMonth();
    const today = new Date();

    this.monthName = new Intl.DateTimeFormat('ar-EG', {
      month: 'long',
      year: 'numeric',
    }).format(this.currentDate);

    const firstDay = new Date(year, month, 1);
    const lastDay = new Date(year, month + 1, 0);
    const totalDays = lastDay.getDate();

    // In our grid Saturday = col 0, so shift Sunday(0)→1, Monday(1)→2 ... Saturday(6)→0
    const firstDayOfWeek = firstDay.getDay(); // 0=Sun ... 6=Sat
    const startOffset = firstDayOfWeek === 0 ? 1 : (firstDayOfWeek + 1) % 7;

    // Empty cells before first day
    for (let i = 0; i < startOffset; i++) {
      this.days.push({
        date: new Date(),
        dayNumber: 0,
        currentMonth: false,
        sessions: [],
        isToday: false,
      });
    }

    // Days of current month
    for (let day = 1; day <= totalDays; day++) {
      const date = new Date(year, month, day);
      const isToday =
        date.getFullYear() === today.getFullYear() &&
        date.getMonth() === today.getMonth() &&
        date.getDate() === today.getDate();

      const daySessions = this.filteredSessions.filter((s) => {
        const sd = new Date(s.date);
        return (
          sd.getFullYear() === date.getFullYear() &&
          sd.getMonth() === date.getMonth() &&
          sd.getDate() === date.getDate()
        );
      });

      this.days.push({ date, dayNumber: day, currentMonth: true, sessions: daySessions, isToday });
    }

    // Fill remaining cells to complete last row
    const remainder = this.days.length % 7;
    if (remainder !== 0) {
      for (let i = 0; i < 7 - remainder; i++) {
        this.days.push({
          date: new Date(),
          dayNumber: 0,
          currentMonth: false,
          sessions: [],
          isToday: false,
        });
      }
    }
  }

  changeMonth(value: number): void {
    this.currentDate = new Date(
      this.currentDate.getFullYear(),
      this.currentDate.getMonth() + value,
      1,
    );
    this.generateCalendar();
  }

  goToday(): void {
    this.currentDate = new Date();
    this.generateCalendar();
  }

  updateUpcoming(): void {
    const now = new Date();
    this.upcomingSessions = this.filteredSessions
      .filter((s) => new Date(s.startAt) >= now)
      .sort((a, b) => new Date(a.startAt).getTime() - new Date(b.startAt).getTime())
      .slice(0, 5);
  }

  getSessionTime(session: SessionCalendarResponse): string {
    return new Date(session.startAt).toLocaleTimeString('ar-EG', {
      hour: '2-digit',
      minute: '2-digit',
    });
  }

  getSessionDate(session: SessionCalendarResponse): string {
    return new Date(session.date).toLocaleDateString('ar-EG', {
      day: 'numeric',
      month: 'long',
    });
  }

  getTypeLabel(type: SessionType): string {
    const map: Record<number, string> = {
      1: 'جلسة محكمة',
      2: 'اجتماع',
      3: 'استشارة',
      4: 'متابعة',
      5: 'أخرى',
    };
    return map[type] ?? 'موعد';
  }

  getTypeClass(type: SessionType): string {
    const map: Record<number, string> = {
      1: 'badge-court',
      2: 'badge-meeting',
      3: 'badge-consult',
      4: 'badge-followup',
      5: 'badge-other',
    };
    return map[type] ?? 'badge-other';
  }

  getSessionCellClass(type: SessionType): string {
    const map: Record<number, string> = {
      1: 'cell-tag--court',
      2: 'cell-tag--meeting',
      3: 'cell-tag--consult',
      4: 'cell-tag--followup',
      5: 'cell-tag--other',
    };
    return map[type] ?? 'cell-tag--other';
  }

  updatePastSessions(): void {
    const now = new Date();

    this.pastSessions = this.filteredSessions

      .filter((session) => new Date(session.startAt) < now)

      .sort((a, b) => new Date(b.startAt).getTime() - new Date(a.startAt).getTime())

      .slice(0, 5);
  }

  // goToAddSession(): void {
  //   this.router.navigate(['/lawyer/sessions/add'], { relativeTo: this.route });
  // }

  // goToDetails(id: string): void {
  //   this.router.navigate(['/lawyer/sessions/details', id], { relativeTo: this.route });
  // }

  // goToPastSessions(): void {
  //   this.router.navigate(['/lawyer/sessions/past'], { relativeTo: this.router });
  // }

  goToAddSession(): void {
    // Navigates to: <current-route>/add
    this.router.navigate(['/lawyer/sessions/add'], { relativeTo: this.route });
  }

  goToDetails(id: string): void {
    // Navigates to: <current-route>/details/:id
    this.router.navigate(['/lawyer/sessions/details', id], { relativeTo: this.route });
  }

  goToPastSessions(): void {
    // Navigates to: <current-route>/past
    this.router.navigate(['/lawyer/sessions/past'], { relativeTo: this.route });
  }
}
