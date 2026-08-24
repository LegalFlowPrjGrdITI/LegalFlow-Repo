import { CommonModule } from '@angular/common';
import { HttpClient } from '@angular/common/http';
import { Component, computed, effect, inject, signal } from '@angular/core';
import { Router } from '@angular/router';
import { NgIcon, provideIcons } from '@ng-icons/core';
import { lucidePlus } from '@ng-icons/lucide';
import { firstValueFrom } from 'rxjs';
import { Button } from '../../../../shared/ui/button/button';
import { Pagination } from '../../../../shared/ui/pagination/pagination';
import { ConfirmModal } from '../../../../shared/ui/confirm-modal/confirm-modal';
import { CaseItem } from '../../models/Case/DashboardResp';
import { CaseService } from './../../services/case.service';
import { ToastService } from '../../../../shared/ui/toast/toast.service';

export interface PagedResponse<T> {
  currentPage: number;
  data: T[];
  hasNextPage: boolean;
  hasPreviousPage: boolean;
  messages: any[];
  meta: any;
  pageSize: number;
  succeeded: boolean;
  totalCount: number;
  totalPages: number;
}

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
  منخفض: { badgeClass: 'text-bg-success' },
  متوسط: { badgeClass: 'text-bg-warning' },
  عالى: { badgeClass: 'text-bg-danger' },
  عالي: { badgeClass: 'text-bg-danger' },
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
  imports: [CommonModule, Pagination, Button, NgIcon, ConfirmModal],
  providers: [
    provideIcons({
      lucidePlus,
    }),
  ],
  templateUrl: './cases-dashboard.component.html',
  styleUrl: './cases-dashboard.component.css',
})
export class CasesDashboardComponent {
  private _toast = inject(ToastService);
  private http = inject(HttpClient);
  private caseService = inject(CaseService);

  filters = FILTERS;

  currentPage = signal(1);
  itemsPerPage = signal(10);
  search = signal('');
  activeFilter = signal('all');

  pagedResult = signal<PagedResponse<CaseItem> | null>(null);
  loading = signal(true);
  isloading = signal(false);
  error = signal<string | null>(null);
  stats = signal<StatsResponse>({ total: 0, active: 0, postponed: 0, closed: 0 });

  // إشارات لمكون ConfirmModal
  isDeleteModalOpen = signal(false);
  caseToDelete = signal<CaseItem | null>(null);

  private searchDebounceTimer: any;

  rows = computed(() => this.pagedResult()?.data ?? []);

  filteredRows = computed(() => {
    let r = this.rows();
    const statusValue = STATUS_FILTER_MAP[this.activeFilter()];
    if (statusValue !== undefined) r = r.filter((c) => c.status === statusValue);
    if (this.activeFilter() === 'urgent')
      r = r.filter((c) => c.riskLevel === 'عالى' || c.riskLevel === 'عالي');
    return r;
  });

  summaryCards = computed(() => [
    {
      label: 'إجمالي القضايا',
      value: this.stats().total,
      icon: 'bi bi-folder2',
      iconClass: 'icon-total',
    },
    {
      label: 'نشطة',
      value: this.stats().active,
      icon: 'bi bi-check-circle',
      iconClass: 'icon-active',
    },
    {
      label: 'مؤجلة',
      value: this.stats().postponed,
      icon: 'bi bi-pause-circle',
      iconClass: 'icon-postponed',
    },
    { label: 'مغلقة', value: this.stats().closed, icon: 'bi bi-archive', iconClass: 'icon-closed' },
  ]);

  constructor(private route: Router) {
    effect(() => {
      this.currentPage();
      this.itemsPerPage();
      this.activeFilter();
      this.search();
      this.fetchCases();
    });
    this.fetchStats();
  }

  onSearchInput(val: string) {
    clearTimeout(this.searchDebounceTimer);
    this.searchDebounceTimer = setTimeout(() => {
      this.currentPage.set(1);
      this.search.set(val);
    }, 400);
  }

  triggerSearch(val: string) {
    clearTimeout(this.searchDebounceTimer);
    this.currentPage.set(1);
    this.search.set(val);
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
    this.currentPage.set(1);
  }

  onPageSizeChange(value: string) {
    this.itemsPerPage.set(Number(value));
    this.currentPage.set(1);
  }

  setPage(page: number) {
    if (page < 1 || page > (this.pagedResult()?.totalPages || 1)) return;
    this.currentPage.set(page);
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
      .getDashboard(this.currentPage(), this.itemsPerPage(), this.search(), statusValue)
      .subscribe({
        next: (json: PagedResponse<CaseItem>) => {
          this.pagedResult.set(json);
        },
        error: (err) => {
          console.error(err);
          this.error.set('تعذر تحميل البيانات');
        },
      });
  }

  onView(c: CaseItem) {
    this.route.navigate(['/lawyer/cases/case-details', c.id]);
  }

  onEdit(c: CaseItem) {
    this.route.navigate(['/lawyer/cases/edit-case', c.id]);
  }

  onDelete(c: CaseItem) {
    this.caseToDelete.set(c);
    this.isDeleteModalOpen.set(true);
  }

  confirmDelete() {
    const targetCase = this.caseToDelete();
    if (!targetCase) return;

    this.caseService.DeleteCase(targetCase.id).subscribe({
      next: () => {
        this.fetchCases();
        this.fetchStats();
        this.closeDeleteModal();
      },
      error: (error) => {
        console.error('Error deleting case:', error);
        this._toast.show('حدث خطأ أثناء حذف القضية. يرجى المحاولة مرة أخرى.' ,'error');
        this.closeDeleteModal();
      },
    });
  }

  closeDeleteModal() {
    this.isDeleteModalOpen.set(false);
    this.caseToDelete.set(null);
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
      this.stats.set({
        total: this.pagedResult()?.totalCount || 0,
        active: 0,
        postponed: 0,
        closed: 0,
      });
    }
  }
}