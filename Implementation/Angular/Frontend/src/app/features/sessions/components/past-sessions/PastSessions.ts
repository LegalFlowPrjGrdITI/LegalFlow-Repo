import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router, RouterLink } from '@angular/router';
import { SessionService } from '../../services/session.service';
import {
  SessionType,
  SessionStatus,
  SessionCalendarResponse
} from '../../models/session.model';

type DateRangeFilter = 'currentMonth' | 'last3Months' | 'last30Days';

@Component({
  selector: 'app-past-sessions',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './PastSessions.html',
  styleUrl: './PastSessions.css'
})
export class PastSessions implements OnInit {

  readonly Math = Math;

  sessions: SessionCalendarResponse[] = [];
  pastSessions: SessionCalendarResponse[] = [];
  filteredSessions: SessionCalendarResponse[] = [];

  loading = false;

  searchTerm = '';
  selectedType: number | 'all' = 'all';
  selectedRange: DateRangeFilter = 'last30Days';

  currentPage = 1;
  pageSize = 5;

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

  constructor(
    private sessionService: SessionService,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.loadSessions();
  }

  loadSessions(): void {
    this.loading = true;

    this.sessionService.getCalendarSessions().subscribe({
      next: (res: any) => {
        this.sessions = res.data ?? [];
        this.extractPastSessions();
        this.applyFilters();
        this.loading = false;
      },
      error: (err) => {
        console.error(err);
        this.loading = false;
      }
    });
  }

  extractPastSessions(): void {
    const now = new Date();

    this.pastSessions = this.sessions
      .filter(s => new Date(s.startAt) < now)
      .sort((a, b) => new Date(b.startAt).getTime() - new Date(a.startAt).getTime());
  }

  applyFilters(): void {
    let result = [...this.pastSessions];

    result = this.filterByRange(result);

    if (this.selectedType !== 'all') {
      result = result.filter(s => s.type === this.selectedType);
    }

    if (this.searchTerm.trim()) {
      const term = this.searchTerm.trim().toLowerCase();
      result = result.filter(s =>
        s.title?.toLowerCase().includes(term) ||
        s.caseNumber?.toLowerCase().includes(term)
      );
    }

    this.filteredSessions = result;
    this.currentPage = 1;
  }

  private filterByRange(list: SessionCalendarResponse[]): SessionCalendarResponse[] {
    const now = new Date();
    let from: Date;

    switch (this.selectedRange) {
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

    return list.filter(s => new Date(s.startAt) >= from);
  }

  onSearchChange(value: string): void {
    this.searchTerm = value;
    this.applyFilters();
  }

  onTypeChange(value: string): void {
    this.selectedType = value === 'all' ? 'all' : Number(value);
    this.applyFilters();
  }

  setRange(range: DateRangeFilter): void {
    this.selectedRange = range;
    this.applyFilters();
  }

  // ==================== Stats ====================

  get totalPastCount(): number {
    return this.filteredSessions.length;
  }

  get courtCount(): number {
    return this.filteredSessions.filter(s => s.type === SessionType.CourtSession).length;
  }

  get meetingCount(): number {
    return this.filteredSessions.filter(s => s.type === SessionType.ClientMeeting).length;
  }

  // Mapped to FollowUp as the closest equivalent to "deadline" sessions
  // in the current SessionType enum. Adjust if a dedicated type is added.
  get deadlineCount(): number {
    return this.filteredSessions.filter(s => s.type === SessionType.FollowUp).length;
  }

  // ==================== Pagination ====================

  get pagedSessions(): SessionCalendarResponse[] {
    const start = (this.currentPage - 1) * this.pageSize;
    return this.filteredSessions.slice(start, start + this.pageSize);
  }

  get totalPages(): number {
    return Math.max(1, Math.ceil(this.filteredSessions.length / this.pageSize));
  }

  get pageNumbers(): number[] {
    return Array.from({ length: this.totalPages }, (_, i) => i + 1);
  }

  goToPage(page: number): void {
    if (page < 1 || page > this.totalPages) {
      return;
    }
    this.currentPage = page;
  }

  // ==================== Display helpers ====================

  getSessionDate(session: SessionCalendarResponse): string {
    return new Date(session.date).toLocaleDateString('ar-EG', {
      day: 'numeric', month: 'long', year: 'numeric'
    });
  }

  getSessionTime(session: SessionCalendarResponse): string {
    return new Date(session.startAt).toLocaleTimeString('ar-EG', {
      hour: '2-digit', minute: '2-digit'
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

  getStatusLabel(status: SessionStatus): string {
    const map: Record<number, string> = {
      1: 'مجدول',
      2: 'مكتمل',
      3: 'ملغى',
      4: 'مؤجل',
    };
    return map[status] ?? 'غير محدد';
  }

  getStatusClass(status: SessionStatus): string {
    const map: Record<number, string> = {
      1: 'status-scheduled',
      2: 'status-completed',
      3: 'status-cancelled',
      4: 'status-postponed',
    };
    return map[status] ?? 'status-scheduled';
  }

  // Importance is derived from session type since the API does not
  // currently expose a dedicated priority field.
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

  // ==================== Navigation & actions ====================

  goToDetails(id: string): void {
    this.router.navigate(['/lawyer/sessions/details', id]);
  }

  goToReschedule(id: string): void {
    this.router.navigate(['/lawyer/sessions/edit', id]);
  }

  markCompleted(session: SessionCalendarResponse): void {
    const payload = {
      id: session.id,
      status: SessionStatus.Completed
    };

    this.sessionService.editSession(payload).subscribe({
      next: () => {
        session.status = SessionStatus.Completed;
      },
      error: (err) => console.error(err)
    });
  }

  // NOTE: SessionService currently has no delete endpoint.
  // Wire this up once a deleteSession(id) method is added to the service.
  // deleteSession(id: string): void {
  //   this.sessionService.deleteSession(id).subscribe({
  //     next: () => {
  //       this.pastSessions = this.pastSessions.filter(s => s.id !== id);
  //       this.applyFilters();
  //     },
  //     error: (err) => console.error(err)
  //   });
  // }
}