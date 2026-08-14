import { CaseService } from './../../services/case.service';
import { Component, computed, inject, signal, effect } from '@angular/core';
import { CommonModule } from '@angular/common';
import { HttpClient } from '@angular/common/http';
import { firstValueFrom } from 'rxjs';
import { CaseItem } from '../../models/Case/DashboardResp';
import { ActivatedRoute, Router } from '@angular/router';
import { environment } from '../../../../environments/environment';

/**
 * ============================================================================
 * CONFIG — the things you actually need to change to point this at your API
 * ============================================================================
 */
const API_BASE_URL = environment.BACK_API_URL; // your real API base

/**
 * CaseStatus enum from the backend:
 *   0 Draft, 1 Active, 2 Open, 3 InProgress, 4 Closed, 5 Archived, 6 Postponed
 */
const STATUS_MAP: Record<number, { label: string; badgeClass: string }> = {
  0: { label: 'مسودة', badgeClass: 'text-bg-secondary' },
  1: { label: 'نشطة', badgeClass: 'badge-active' },
  2: { label: 'مفتوحة', badgeClass: 'text-bg-primary' },
  3: { label: 'قيد التنفيذ', badgeClass: 'badge-inprogress' },
  4: { label: 'مغلقة', badgeClass: 'text-bg-secondary' },
  5: { label: 'مؤرشفة', badgeClass: 'text-bg-secondary' },
  6: { label: 'مؤجلة', badgeClass: 'badge-postponed' },
};

const RISK_MAP: Record<string, { badgeClass: string }> = {
  'منخفض': { badgeClass: 'text-bg-success' },
  'متوسط': { badgeClass: 'text-bg-warning' },
  'عالى': { badgeClass: 'text-bg-danger' },
  'عالي': { badgeClass: 'text-bg-danger' },
};

// Maps the filter chips to the real query param your API already supports
// (?Filter.Status=1). "urgent" has no status equivalent — it's filtered
// client-side against riskLevel instead, since that's a separate field.
const STATUS_FILTER_MAP: Record<string, number> = {
  active: 1,
  postponed: 6,
  pending: 3, // InProgress ("معلقة") — adjust if this should map to a different enum value
};

const FILTERS = [
  { key: 'all', label: 'جميع الأنواع' },
  { key: 'active', label: 'نشطة' },
  { key: 'postponed', label: 'مؤجلة' },
  { key: 'pending', label: 'قيد التنفيذ' },
  // { key: 'urgent', label: 'عالية' },
];

interface PaginatedResponse {
  data: CaseItem[];
  currentPage: number;
  totalPages: number;
  totalCount: number;
  pageSize: number;
  succeeded: boolean;
}

interface StatsResponse {
  total: number;
  active: number;
  postponed: number;
  closed: number;
}

function formatDate(iso: string | null): string {
  if (!iso) return '—';
  const d = new Date(iso);
  if (isNaN(d.getTime())) return '—';
  const dd = String(d.getDate()).padStart(2, '0');
  const mm = String(d.getMonth() + 1).padStart(2, '0');
  return `${dd}/${mm}/${d.getFullYear()}`;
}

@Component({
  selector: 'app-cases-dashboard',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './cases-dashboard.component.html',
  styleUrl: './cases-dashboard.component.css',
})
export class CasesDashboardComponent {
  // both services live together at the top of the class — keeps DI grouped
  // in one place instead of scattered near the methods that happen to use them
  private http = inject(HttpClient);
  private caseService = inject(CaseService);

  filters = FILTERS;

  pageNumber = signal(1);
  pageSize = signal(10);
  search = signal('');
  activeFilter = signal('all');

  rows = signal<CaseItem[]>([]);
  totalPages = signal(1);
  totalCount = signal(0);
  loading = signal(true);
  error = signal<string | null>(null);
  stats = signal<StatsResponse>({ total: 0, active: 0, postponed: 0, closed: 0 });

  filteredRows = computed(() => {
    let r = this.rows();
    const q = this.search().trim().toLowerCase();
    if (q) {
      r = r.filter(
        (c) =>
          c.number.toLowerCase().includes(q) ||
          c.title.toLowerCase().includes(q) ||
          (c.clientName ?? '').toLowerCase().includes(q) ||
          c.type.toLowerCase().includes(q)
      );
    }
    // Status filters are applied server-side via Filter.Status — mirrored here
    // client-side too so the UI reflects the chip instantly. "urgent" has no
    // status equivalent so it always filters client-side against riskLevel.
    const statusValue = STATUS_FILTER_MAP[this.activeFilter()];
    if (statusValue !== undefined) r = r.filter((c) => c.status === statusValue);
    if (this.activeFilter() === 'urgent') r = r.filter((c) => c.riskLevel === 'عالى' || c.riskLevel === 'عالي');
    return r;
  });

  summaryCards = computed(() => [
    { label: 'إجمالي القضايا', value: this.stats().total, icon: 'bi bi-folder2', iconClass: 'icon-total' },
    { label: 'نشطة', value: this.stats().active, icon: 'bi bi-check-circle', iconClass: 'icon-active' },
    { label: 'مؤجلة', value: this.stats().postponed, icon: 'bi bi-pause-circle', iconClass: 'icon-postponed' },
    { label: 'مغلقة', value: this.stats().closed, icon: 'bi bi-archive', iconClass: 'icon-closed' },
  ]);

  pageList = computed(() => Array.from({ length: this.totalPages() }, (_, i) => i + 1));

  constructor(private route: Router) {
    // Single source of truth for refetching: pageNumber, pageSize, and
    // activeFilter all flow through here. Don't call fetchCases()/loadCases()
    // directly elsewhere when changing these signals — just set the signal
    // and let this effect pick it up, or you'll trigger a double fetch.
    effect(() => {
      this.pageNumber();
      this.pageSize();
      this.activeFilter();
      this.fetchCases();
    });
    this.fetchStats();
  }

  statusOf(status: number) {
    return STATUS_MAP[status] ?? STATUS_MAP[0];
  }

  riskOf(risk: string) {
    return RISK_MAP[risk] ?? { badgeClass: 'text-bg-secondary' };
  }

  fmtDate(iso: string | null) {
    return formatDate(iso);
  }

  setFilter(key: string) {
    this.activeFilter.set(key);
    this.pageNumber.set(1);
    // fetch happens via the constructor's effect — no direct call needed here
  }

  onPageSizeChange(value: string) {
    this.pageSize.set(Number(value));
    this.pageNumber.set(1);
    // fetch happens via the constructor's effect — no direct call needed here
  }

  goToPage(p: number) {
    if (p < 1 || p > this.totalPages()) return;
    this.pageNumber.set(p);
    // fetch happens via the constructor's effect — no direct call needed here
  }

  private async fetchCases() {
    this.loading.set(true);
    this.error.set(null);
    try {
      this.loadCases();
    } catch (e: any) {
      this.error.set(e?.message || 'تعذر تحميل البيانات');
    } finally {
      this.loading.set(false);
    }
  }

  loadCases() {
    const statusValue = STATUS_FILTER_MAP[this.activeFilter()];

    this.caseService
      .getDashboard(this.pageNumber(), this.pageSize(), this.search(), statusValue)
      .subscribe({
        next: (json) => {
          this.rows.set(json.data ?? []);
          this.totalPages.set(json.totalPages ?? 1);
          this.totalCount.set(json.totalCount ?? 0);
        },
        error: (err) => {
          console.error(err);
          this.error.set('تعذر تحميل البيانات');
        },
      });
  }

  onView(c: CaseItem) {
    this.route.navigate(['lawyer/cases/case-details', c.id]);
  }

  onEdit(c: CaseItem) {
    this.route.navigate(['/cases/edit-case', c.id]);
  }

  async onDelete(c: CaseItem) {
    const confirmed = confirm(`هل تريد حذف القضية ${c.number}؟`);
    if (!confirmed) return;

    this.caseService.DeleteCase(c.id).subscribe({
      next: () => {
        this.fetchCases(); // refresh the list after deletion
        this.fetchStats(); // refresh the stats after deletion
      },
      error: (error) => {
        console.error('Error deleting case:', error);
        alert('حدث خطأ أثناء حذف القضية. يرجى المحاولة مرة أخرى.');
      },
    });
  }

  AddCase() {
    this.route.navigate(['lawyer/cases/add-case']);
  }

  // Stats cards row (إجمالي / نشطة / مؤجلة / مغلقة).
  private async fetchStats() {
    try {
      const res = await firstValueFrom(this.caseService.GetCaseStatistics());

      const countFor = (status: number) => res.data.find((s) => s.status === status)?.count ?? 0;
      const total = res.data.reduce((sum, s) => sum + s.count, 0);

      this.stats.set({
        total,
        active: countFor(1), // Active
        postponed: countFor(6), // Postponed
        closed: countFor(4), // Closed
      });
    } catch (err) {
      console.error(err);
      // Stats failing shouldn't block the table — fall back quietly.
      this.stats.set({ total: this.totalCount(), active: 0, postponed: 0, closed: 0 });
    }
  }
}