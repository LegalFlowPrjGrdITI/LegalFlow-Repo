import { Component, computed, inject, signal, effect } from '@angular/core';
import { CommonModule } from '@angular/common';
import { HttpClient } from '@angular/common/http';
import { firstValueFrom } from 'rxjs';
import { CasesService } from '../../services/cases.service';
import { CaseService } from '../../../../core/services/case.service';
import { CaseItem } from '../../../../core/models/Case/DashboardResp';
import { ActivatedRoute, Router } from '@angular/router';
import { environment } from '../../../../environments/environment';

/**
 * ============================================================================
 * CONFIG — the things you actually need to change to point this at your API
 * ============================================================================
 */
const API_BASE_URL = environment.BACK_API_URL; // your real API base
const USE_MOCK_DATA = true; // flip to false once API_BASE_URL is reachable from this app

// Stats endpoint (cards row: إجمالي / نشطة / مؤجلة / مغلقة). Leave this empty until
// you build /Case/stats (or whatever you name it) — the component automatically
// falls back to temporary local numbers whenever this is blank, and switches to
// the real endpoint the moment you paste a URL in here. No other code change needed.
const STATS_API_URL = ''; // e.g. 'https://localhost:44374/api/V1/Case/stats'

/**
 * CaseStatus enum from the backend:
 *   0 Draft, 1 Active, 2 Open, 3 InProgress, 4 Closed, 5 Archived, 6 Postponed
 */
const STATUS_MAP: Record<number, { label: string; badgeClass: string }> = {
  0: { label: 'مسودة', badgeClass: 'text-bg-secondary' },
  1: { label: 'نشطة', badgeClass: 'badge-active' },
  2: { label: 'مفتوحة', badgeClass: 'text-bg-primary' },
  3: { label: 'قيد التنفيذ', badgeClass: 'text-bg-warning' },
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
  { key: 'pending', label: 'معلقة' },
  { key: 'urgent', label: 'عالية' },
];

// interface CaseRecord {
//   id: string;
//   number: string;
//   title: string;
//   type: string;
//   status: number;
//   riskLevel: string;
//   clientName: string | null;
//   startDate: string;
//   updatedAt: string | null;
// }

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

// ---- mock data, shaped exactly like the real /Case/paginated response ----
// const MOCK_SEED: CaseRecord[] = [
//   { id: 'mock-0', number: '#2026-001', title: 'قضية نزاع تجاري', type: 'تجاري', status: 1, riskLevel: 'متوسط', clientName: 'محمد أحمد', startDate: '2026-06-10T00:00:00', updatedAt: '2026-07-15T00:00:00' },
//   { id: 'mock-1', number: '#2026-002', title: 'قضية طلاق', type: 'طلاق', status: 6, riskLevel: 'منخفض', clientName: 'فاطمة علي', startDate: '2026-05-15T00:00:00', updatedAt: '2026-06-10T00:00:00' },
//   { id: 'mock-2', number: '#2026-003', title: 'قضية جنائية', type: 'جنائي', status: 0, riskLevel: 'عالى', clientName: 'عبدالله محمود', startDate: '2026-04-20T00:00:00', updatedAt: '2026-06-14T00:00:00' },
//   { id: 'mock-3', number: '#2026-004', title: 'قضية عقاري', type: 'عقاري', status: 1, riskLevel: 'متوسط', clientName: 'سارة خالد', startDate: '2026-04-05T00:00:00', updatedAt: '2026-06-12T00:00:00' },
//   { id: 'mock-4', number: '#2026-005', title: 'استشارة قانونية', type: 'تجاري', status: 4, riskLevel: 'منخفض', clientName: 'أحمد حسن', startDate: '2026-03-08T00:00:00', updatedAt: '2026-05-25T00:00:00' },
//   { id: 'mock-5', number: '#2026-006', title: 'قضية تأمين', type: 'تأمين', status: 6, riskLevel: 'متوسط', clientName: 'نورا يوسف', startDate: '2026-03-22T00:00:00', updatedAt: '2026-06-08T00:00:00' },
//   { id: 'mock-6', number: '#2026-007', title: 'قضية عمالية', type: 'عمالي', status: 1, riskLevel: 'متوسط', clientName: 'خالد عمر', startDate: '2026-03-11T00:00:00', updatedAt: '2026-06-13T00:00:00' },
//   { id: 'mock-7', number: '#2026-008', title: 'قضية ميراث', type: 'ميراث', status: 4, riskLevel: 'منخفض', clientName: 'مريم إبراهيم', startDate: '2026-02-05T00:00:00', updatedAt: '2026-05-30T00:00:00' },
//   { id: 'mock-8', number: '#2026-009', title: 'قضية إدارية', type: 'إداري', status: 0, riskLevel: 'عالى', clientName: 'عمر سالم', startDate: '2026-01-28T00:00:00', updatedAt: '2026-06-14T00:00:00' },
//   { id: 'mock-9', number: '#2026-010', title: 'قضية خبرة', type: 'خبرة', status: 1, riskLevel: 'متوسط', clientName: 'ليلى محمود', startDate: '2026-01-02T00:00:00', updatedAt: '2026-06-11T00:00:00' },
// ];

const MOCK_SEED: CaseItem[] = [
  { id: "mock-0", number: "#2026-001", title: "قضية نزاع تجاري", description: "نزاع تجاري بين طرفين بشأن تنفيذ عقد.", type: "تجاري", riskLevel: "متوسط", status: 1, startDate: "2026-06-10T00:00:00", endDate: null, notes: null, clientName: "محمد أحمد", createdByUserId: "user-1", createdAt: "2026-06-10T00:00:00", updatedAt: "2026-07-15T00:00:00" },
  { id: "mock-1", number: "#2026-002", title: "قضية طلاق", description: "دعوى طلاق مع طلب تسوية الحقوق الزوجية.", type: "طلاق", riskLevel: "منخفض", status: 6, startDate: "2026-05-15T00:00:00", endDate: null, notes: null, clientName: "فاطمة علي", createdByUserId: "user-1", createdAt: "2026-05-15T00:00:00", updatedAt: "2026-06-10T00:00:00" },
  { id: "mock-2", number: "#2026-003", title: "قضية جنائية", description: "قضية جنائية قيد التحقيق.", type: "جنائي", riskLevel: "عالى", status: 0, startDate: "2026-04-20T00:00:00", endDate: null, notes: null, clientName: "عبدالله محمود", createdByUserId: "user-1", createdAt: "2026-04-20T00:00:00", updatedAt: "2026-06-14T00:00:00" },
  { id: "mock-3", number: "#2026-004", title: "قضية عقاري", description: "نزاع حول ملكية عقار.", type: "عقاري", riskLevel: "متوسط", status: 1, startDate: "2026-04-05T00:00:00", endDate: null, notes: null, clientName: "سارة خالد", createdByUserId: "user-1", createdAt: "2026-04-05T00:00:00", updatedAt: "2026-06-12T00:00:00" },
  { id: "mock-4", number: "#2026-005", title: "استشارة قانونية", description: "استشارة قانونية متعلقة بعقد تجاري.", type: "تجاري", riskLevel: "منخفض", status: 4, startDate: "2026-03-08T00:00:00", endDate: null, notes: null, clientName: "أحمد حسن", createdByUserId: "user-1", createdAt: "2026-03-08T00:00:00", updatedAt: "2026-05-25T00:00:00" },
  { id: "mock-5", number: "#2026-006", title: "قضية تأمين", description: "مطالبة تأمينية ضد شركة تأمين.", type: "تأمين", riskLevel: "متوسط", status: 6, startDate: "2026-03-22T00:00:00", endDate: null, notes: null, clientName: "نورا يوسف", createdByUserId: "user-1", createdAt: "2026-03-22T00:00:00", updatedAt: "2026-06-08T00:00:00" },
  { id: "mock-6", number: "#2026-007", title: "قضية عمالية", description: "مطالبة بحقوق عمالية وتعويضات.", type: "عمالي", riskLevel: "متوسط", status: 1, startDate: "2026-03-11T00:00:00", endDate: null, notes: null, clientName: "خالد عمر", createdByUserId: "user-1", createdAt: "2026-03-11T00:00:00", updatedAt: "2026-06-13T00:00:00" },
  { id: "mock-7", number: "#2026-008", title: "قضية ميراث", description: "نزاع على تقسيم التركة بين الورثة.", type: "ميراث", riskLevel: "منخفض", status: 4, startDate: "2026-02-05T00:00:00", endDate: null, notes: null, clientName: "مريم إبراهيم", createdByUserId: "user-1", createdAt: "2026-02-05T00:00:00", updatedAt: "2026-05-30T00:00:00" },
  { id: "mock-8", number: "#2026-009", title: "قضية إدارية", description: "دعوى أمام المحكمة الإدارية.", type: "إداري", riskLevel: "عالى", status: 0, startDate: "2026-01-28T00:00:00", endDate: null, notes: null, clientName: "عمر سالم", createdByUserId: "user-1", createdAt: "2026-01-28T00:00:00", updatedAt: "2026-06-14T00:00:00" },
  { id: "mock-9", number: "#2026-010", title: "قضية خبرة", description: "طلب ندب خبير في نزاع مدني.", type: "خبرة", riskLevel: "متوسط", status: 1, startDate: "2026-01-02T00:00:00", endDate: null, notes: null, clientName: "ليلى محمود", createdByUserId: "user-1", createdAt: "2026-01-02T00:00:00", updatedAt: "2026-06-11T00:00:00" },
];

function buildMockResponse(pageNumber: number, pageSize: number): PaginatedResponse {
  const start = (pageNumber - 1) * pageSize;
  const pageData = MOCK_SEED.slice(start, start + pageSize);
  return {
    data: pageData,
    currentPage: pageNumber,
    totalPages: Math.ceil(MOCK_SEED.length / pageSize),
    totalCount: MOCK_SEED.length,
    pageSize,
    succeeded: true,
  };
}

@Component({
  selector: 'app-cases-dashboard',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './cases-dashboard.component.html',
  styleUrl: './cases-dashboard.component.css',
})
export class CasesDashboardComponent {
  private http = inject(HttpClient);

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
    // Status filters are applied server-side via Filter.Status when USE_MOCK_DATA
    // is false — mirrored here so mock mode still reflects the chip. "urgent" has
    // no status equivalent so it always filters client-side against riskLevel.
    const statusValue = STATUS_FILTER_MAP[this.activeFilter()];
    if (statusValue !== undefined) r = r.filter((c) => c.status === statusValue);
    if (this.activeFilter() === 'urgent') r = r.filter((c) => c.riskLevel === 'عالى' || c.riskLevel === 'عالي');
    return r;
  });

  summaryCards = computed(() => [
    { label: 'إجمالي القضايا', value: this.stats().total, iconClass: 'text-bg-light' },
    { label: 'نشطة', value: this.stats().active, iconClass: 'badge-active' },
    { label: 'مؤجلة', value: this.stats().postponed, iconClass: 'text-bg-warning' },
    { label: 'مغلقة', value: this.stats().closed, iconClass: 'text-bg-light' },
  ]);

  pageList = computed(() => Array.from({ length: this.totalPages() }, (_, i) => i + 1));

  constructor(private route: Router) {
    effect(() => {
      // re-run whenever pageNumber, pageSize, or activeFilter change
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
    this.fetchCases()
  }

  onPageSizeChange(value: string) {
    this.pageSize.set(Number(value));
    this.pageNumber.set(1);
    
  }

  goToPage(p: number) {
    
    if (p < 1 || p > this.totalPages()) return;
    this.pageNumber.set(p);
    this.loadCases()
  }

  private async fetchCases() {
    this.loading.set(true);
    this.error.set(null);
    try {
      
      if (false) {
        const res = buildMockResponse(this.pageNumber(), this.pageSize());
         this.rows.set(res.data);
        this.totalPages.set(res.totalPages);
        this.totalCount.set(res.totalCount);
      } else {
        // const params = new URLSearchParams({
        //   PageNumber: String(this.pageNumber()),
        //   PageSize: String(this.pageSize()),
        // });
        // const statusValue = STATUS_FILTER_MAP[this.activeFilter()];

        // if (statusValue !== undefined) params.set('Filter.Status', String(statusValue));

        // const url = `${API_BASE_URL}/Case/paginated?${params.toString()}`;
        // const json = await firstValueFrom(this.http.get<PaginatedResponse>(url));
        // if (!json.succeeded) throw new Error('API returned succeeded=false');
        // this.rows.set(json.data || []);
        // this.totalPages.set(json.totalPages || 1);
        // this.totalCount.set(json.totalCount || 0);
        this.loadCases();
      }
    } catch (e: any) {
      this.error.set(e?.message || 'تعذر تحميل البيانات');
    } finally {
      this.loading.set(false);
    }
  }


 onView(c: CaseItem) {
    this.route.navigate(['/cases/case-details',c.id])
    // e.g. this.router.navigate(['/cases', c.id]);
  }
 
  onEdit(c: CaseItem) {
    console.log('edit case', c.id);
    this.route.navigate(['/cases/edit-case', c.id]);
  }
 
  async onDelete(c: CaseItem) {
    const confirmed = confirm(`هل تريد حذف القضية ${c.number}؟`);
    if (!confirmed) return;
    console.log('delete case', c.id);

    this.caseService.DeleteCase(c.id).subscribe(
      next => {
        this.fetchCases(); // Refresh the list after deletion
        this.fetchStats(); // Refresh the stats after deletion
      },
      error => {
        console.error('Error deleting case:', error);
        alert('حدث خطأ أثناء حذف القضية. يرجى المحاولة مرة أخرى.');
      }
    )

    // await firstValueFrom(this.http.delete(`${API_BASE_URL}/Case/${c.id}`));

    // then this.fetchCases();
  }

AddCase(){
   this.route.navigate(['/cases/add-case']);
}

private caseService = inject(CaseService);
  loadCases() {
  const statusValue = STATUS_FILTER_MAP[this.activeFilter()];

  this.caseService
    .getDashboard(
      this.pageNumber(),
      this.pageSize(),
      this.search()
      ,
      statusValue
    )
    .subscribe({
      next: (json) => {
        this.rows.set(json.data ?? []);
        this.totalPages.set(json.totalPages ?? 1);
        this.totalCount.set(json.totalCount ?? 0);
      },
      error: (err) => {
        console.error(err);
      }
    });
}

  // Stats cards: temporary local numbers until STATS_API_URL is filled in above.
  // The moment that constant is non-empty, this fetches the real endpoint instead —
  // nothing else in the component needs to change.

  // private async fetchStats() {
  //   if (!STATS_API_URL) {
  //     this.stats.set({ total: 47, active: 15, postponed: 8, closed: 24 }); // temporary placeholder numbers
  //     return;
  //   }
  //   try {
  //     const json = await firstValueFrom(this.http.get<StatsResponse>(STATS_API_URL));
  //     this.stats.set({
  //       total: json.total ?? 0,
  //       active: json.active ?? 0,
  //       postponed: json.postponed ?? 0,
  //       closed: json.closed ?? 0,
  //     });
  //   } catch {
  //     // Stats failing shouldn't block the table — fall back quietly.
  //     this.stats.set({ total: this.totalCount(), active: 0, postponed: 0, closed: 0 });
  //   }
  // }


  private async fetchStats() {
  try {
    const res = await firstValueFrom(this.caseService.GetCaseStatistics());

    const countFor = (status: number) =>
      res.data.find(s => s.status === status)?.count ?? 0;

    const total = res.data.reduce((sum, s) => sum + s.count, 0);
    
    console.log('Stats fetched:', res.data, 'Total:', total, 'Active:', countFor(1), 'Postponed:', countFor(6), 'Closed:', countFor(4));
    
    this.stats.set({
      total,
      active: countFor(1),      // Active
      postponed: countFor(6),   // Postponed
      closed: countFor(4),      // Closed
    });
  } catch (err) {
    console.error(err);
    // Stats failing shouldn't block the table — fall back quietly.
    this.stats.set({ total: this.totalCount(), active: 0, postponed: 0, closed: 0 });
  }
}
}
