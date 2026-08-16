import { CaseService } from './../../services/case.service';
import { Component, computed, inject, signal, effect } from '@angular/core';
import { CommonModule } from '@angular/common';
import { HttpClient } from '@angular/common/http';
import { firstValueFrom } from 'rxjs';
import { CaseItem } from '../../models/Case/DashboardResp';
import { Router } from '@angular/router';
import { Pagination } from '../../../../shared/ui/pagination/pagination';
import { Button } from "../../../../shared/ui/button/button";
import { NgIcon, provideIcons } from '@ng-icons/core';
import { 
  lucidePlus
} from '@ng-icons/lucide';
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

const STATUS_FILTER_MAP: Record<string, number> = {
  active: 1,
  postponed: 6,
  pending: 3,
};

const FILTERS = [
  { key: 'all', label: 'جميع الأنواع' },
  { key: 'active', label: 'نشطة' },
  { key: 'postponed', label: 'مؤجلة' },
  { key: 'pending', label: 'قيد التنفيذ' },
];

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
  imports: [CommonModule, Pagination, Button,NgIcon], // <-- إضافة المكون هنا
    providers: [
    provideIcons({
      lucidePlus
    })
  ],
  templateUrl: './cases-dashboard.component.html',
  styleUrl: './cases-dashboard.component.css',
})
export class CasesDashboardComponent {
  private http = inject(HttpClient);
  private caseService = inject(CaseService);

  filters = FILTERS;

  pageNumber = signal(1);
  pageSize = signal(10);
  search = signal('');
  activeFilter = signal('all');

  isloading = signal(false);
  rows = signal<CaseItem[]>([]);
  totalPages = signal(1);
  totalCount = signal(0);
  loading = signal(true);
  error = signal<string | null>(null);
  stats = signal<StatsResponse>({ total: 0, active: 0, postponed: 0, closed: 0 });

  private searchDebounceTimer: any;

  filteredRows = computed(() => {
    let r = this.rows();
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

  constructor(private route: Router) {
    effect(() => {
      this.pageNumber();
      this.pageSize();
      this.activeFilter();
      this.search();
      this.fetchCases();
    });
    this.fetchStats();
  }

  onSearchInput(val: string) {
    clearTimeout(this.searchDebounceTimer);
    this.searchDebounceTimer = setTimeout(() => {
      this.pageNumber.set(1);
      this.search.set(val);
    }, 400);
  }

  triggerSearch() {
    clearTimeout(this.searchDebounceTimer);
    this.pageNumber.set(1);
    this.fetchCases();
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
  }

  onPageSizeChange(value: string) {
    this.pageSize.set(Number(value));
    this.pageNumber.set(1);
  }

  goToPage(p: number) {
    if (p < 1 || p > this.totalPages()) return;
    this.pageNumber.set(p);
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
        this.fetchCases();
        this.fetchStats();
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

  private async fetchStats() {
    try {
      const res = await firstValueFrom(this.caseService.GetCaseStatistics());

      const countFor = (status: number) => res.data.find((s) => s.status === status)?.count ?? 0;
      const total = res.data.reduce((sum, s) => sum + s.count, 0);

      this.stats.set({
        total,
        active: countFor(1),
        postponed: countFor(6),
        closed: countFor(4),
      });
    } catch (err) {
      console.error(err);
      this.stats.set({ total: this.totalCount(), active: 0, postponed: 0, closed: 0 });
    }
  }
}