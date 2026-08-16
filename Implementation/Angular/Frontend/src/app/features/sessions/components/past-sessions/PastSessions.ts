 import { Component, OnInit, signal, computed } from '@angular/core';
import { CommonModule, Location } from '@angular/common';
import { Router, RouterLink } from '@angular/router';
import { NgIcon, provideIcons } from '@ng-icons/core';
import {
  lucideArrowRight,
  lucideSearch,
  lucideCalendar,
  lucideScale,
  lucideUsers,
  lucideClock,
  lucideCheckCircle,
  lucideRefreshCw,
} from '@ng-icons/lucide';
import { Pagination } from '../../../../shared/ui/pagination/pagination';
import { SessionService } from '../../services/session.service';
import {
  SessionType,
  SessionStatus,
  SessionCalendarResponse,
} from '../../models/session.model';

type DateRangeFilter = 'currentMonth' | 'last3Months' | 'last30Days';

@Component({
  selector: 'app-past-sessions',
  standalone: true,
  imports: [CommonModule, RouterLink, NgIcon, Pagination],
  providers: [
    provideIcons({
      lucideArrowRight,
      lucideSearch,
      lucideCalendar,
      lucideScale,
      lucideUsers,
      lucideClock,
      lucideCheckCircle,
      lucideRefreshCw,
    }),
  ],
  templateUrl: './PastSessions.html',
  styleUrl: './PastSessions.css',
})
export class PastSessions implements OnInit {
  sessions = signal<SessionCalendarResponse[]>([]);
  loading = signal<boolean>(false);

  searchTerm = signal<string>('');
  selectedType = signal<number | 'all'>('all');
  selectedRange = signal<DateRangeFilter>('last30Days');

  currentPage = signal<number>(1);
  pageSize = signal<number>(5);

  readonly typeOptions: { value: number | 'all'; label: string }[] = [
    { value: 'all', label: 'جميع الأنواع' },
    { value: SessionType.CourtSession, label: 'جلسة محكمة' },
    { value: SessionType.ClientMeeting, label: 'اجتماع' },
    { value: SessionType.Consultation, label: 'استشارة' },
    { value: SessionType.FollowUp, label: 'متابعة' },
    { value: SessionType.Other, label: 'أخرى' },
  ];

  readonly rangeOptions: { value: DateRangeFilter; label: string }[] = [
    { value: 'currentMonth', label: 'الشهر الحالي' },
    { value: 'last3Months', label: 'آخر 3 أشهر' },
    { value: 'last30Days', label: 'آخر 30 يوم' },
  ];

  pastSessions = computed(() => {
    const now = new Date();
    return this.sessions()
      .filter((s) => new Date(s.startAt) < now)
      .sort((a, b) => new Date(b.startAt).getTime() - new Date(a.startAt).getTime());
  });

  filteredSessions = computed(() => {
    let result = [...this.pastSessions()];

    const now = new Date();
    let from: Date;
    switch (this.selectedRange()) {
      case 'currentMonth':
        from = new Date(now.getFullYear(), now.getMonth(), 1);
        break;
      case 'last3Months':
        from = new Date(now.getFullYear(), now.getMonth() - 3, now.getDate());
        break;
      case 'last30Days':
      default:
        from = new Date(now.getFullYear(), now.getMonth(), now.getDate() - 30);
        break;
    }

    result = result.filter((s) => new Date(s.startAt) >= from);

    const type = this.selectedType();
    if (type !== 'all') {
      result = result.filter((s) => s.type === type);
    }

    const term = this.searchTerm().trim().toLowerCase();
    if (term) {
      result = result.filter(
        (s) =>
          s.title?.toLowerCase().includes(term) ||
          s.caseNumber?.toLowerCase().includes(term)
      );
    }

    return result;
  });

  totalPastCount = computed(() => this.filteredSessions().length);
  totalPages = computed(() =>
    Math.max(1, Math.ceil(this.totalPastCount() / this.pageSize()))
  );

  pagedSessions = computed(() => {
    const start = (this.currentPage() - 1) * this.pageSize();
    return this.filteredSessions().slice(start, start + this.pageSize());
  });

  courtCount = computed(
    () => this.filteredSessions().filter((s) => s.type === SessionType.CourtSession).length
  );
  meetingCount = computed(
    () => this.filteredSessions().filter((s) => s.type === SessionType.ClientMeeting).length
  );
  deadlineCount = computed(
    () => this.filteredSessions().filter((s) => s.type === SessionType.FollowUp).length
  );

  hasPreviousPage = computed(() => this.currentPage() > 1);
  hasNextPage = computed(() => this.currentPage() < this.totalPages());

  constructor(
    private sessionService: SessionService,
    private router: Router,
    private location: Location
  ) {}

  ngOnInit(): void {
    this.loadSessions();
  }

  goBack(): void {
    this.location.back();
  }

  loadSessions(): void {
    this.loading.set(true);
    this.sessionService.getCalendarSessions().subscribe({
      next: (res: any) => {
        this.sessions.set(res.data ?? []);
        this.loading.set(false);
      },
      error: (err) => {
        console.error(err);
        this.loading.set(false);
      },
    });
  }

  onSearchChange(value: string): void {
    this.searchTerm.set(value);
    this.currentPage.set(1);
  }

  onTypeChange(value: string): void {
    this.selectedType.set(value === 'all' ? 'all' : Number(value));
    this.currentPage.set(1);
  }

  setRange(range: DateRangeFilter): void {
    this.selectedRange.set(range);
    this.currentPage.set(1);
  }

  setPage(page: number): void {
    if (page < 1 || page > this.totalPages()) return;
    this.currentPage.set(page);
  }

  getSessionDate(session: SessionCalendarResponse): string {
    return new Date(session.date).toLocaleDateString('ar-EG', {
      day: 'numeric',
      month: 'long',
      year: 'numeric',
    });
  }

  getSessionTime(session: SessionCalendarResponse): string {
    return new Date(session.startAt).toLocaleTimeString('ar-EG', {
      hour: '2-digit',
      minute: '2-digit',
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

  getImportanceLabel(type: SessionType): string {
    const map: Record<number, string> = {
      1: 'عالي',
      2: 'متوسط',
      3: 'متوسط',
      4: 'عالي',
      5: 'عادي',
    };
    return map[type] ?? 'عادي';
  }

  getImportanceClass(type: SessionType): string {
    const map: Record<number, string> = {
      1: 'importance-high',
      2: 'importance-medium',
      3: 'importance-medium',
      4: 'importance-high',
      5: 'importance-normal',
    };
    return map[type] ?? 'importance-normal';
  }

  goToDetails(id: string): void {
    this.router.navigate(['/lawyer/sessions/details', id]);
  }

  goToReschedule(id: string): void {
    this.router.navigate(['/lawyer/sessions/edit', id]);
  }

  markCompleted(session: SessionCalendarResponse): void {
    const payload = { id: session.id, status: SessionStatus.Completed };
    this.sessionService.editSession(payload).subscribe({
      next: () => {
        session.status = SessionStatus.Completed;
      },
      error: (err) => console.error(err),
    });
  }
}