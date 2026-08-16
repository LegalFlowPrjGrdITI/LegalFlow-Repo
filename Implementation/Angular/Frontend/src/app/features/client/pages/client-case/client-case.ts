import { CommonModule } from '@angular/common';
import { ChangeDetectorRef, Component, inject, signal, computed } from '@angular/core';
import { NgIconComponent, provideIcons } from '@ng-icons/core';
import { Router } from '@angular/router';
import { ClientService } from '../../services/client-service';

import {
  heroArrowLeft,
  heroArrowPath,
  heroBuildingLibrary,
  heroCalendarDays,
  heroChevronDown,
  heroDocumentText,
  heroExclamationTriangle,
  heroFlag,
  heroFolder,
  heroFolderOpen,
  heroFunnel,
  heroMagnifyingGlass,
  heroScale,
} from '@ng-icons/heroicons/outline';
import { ClientCase } from '../../models/clientcases';

@Component({
  selector: 'app-client-case',
  standalone: true,
  imports: [CommonModule, NgIconComponent],
  providers: [
    provideIcons({
      heroFolder,
      heroMagnifyingGlass,
      heroFunnel,
      heroChevronDown,
      heroArrowPath,
      heroExclamationTriangle,
      heroFolderOpen,
      heroScale,
      heroDocumentText,
      heroBuildingLibrary,
      heroCalendarDays,
      heroArrowLeft,
      heroFlag,
    }),
  ],
  templateUrl: './client-case.html',
  styleUrl: './client-case.css',
})
export class ClientCasesComponent {
  private readonly cdr = inject(ChangeDetectorRef);
  private readonly clientService = inject(ClientService);
  private readonly router = inject(Router);

  cases = signal<ClientCase[]>([]);
  loading = signal(false);
  errorMessage = '';

  // Pagination Controls
  currentPage = 1;
  pageSize = 5;
  totalPages = 0;
  totalCount = 0;
  hasPreviousPage = false;
  hasNextPage = false;

  // Search & Filter Controls
  searchTerm = signal<string>('');
  selectedStatusFilter = signal<number | 'all'>('all');

  ngOnInit(): void {
    this.loadCases();
  }

  private loadCases(): void {
    this.loading.set(true);
    this.errorMessage = '';

    this.clientService.getMyCases(this.currentPage, this.pageSize).subscribe({
      next: (response) => {
        const result = response.data;
        this.cases.set(result.data || []);
        this.currentPage = result.currentPage;
        this.totalPages = result.totalPages;
        this.totalCount = result.totalCount;
        this.pageSize = result.pageSize;
        this.hasPreviousPage = result.hasPreviousPage;
        this.hasNextPage = result.hasNextPage;

        this.loading.set(false);
      },
      error: (error) => {
        console.error('Get My Cases Error:', error);
        this.loading.set(false);
        this.errorMessage = 'حدث خطأ أثناء تحميل القضايا';
      },
    });
  }

  // Computed signal للتصفية والبحث المباشر في العناصر المعروضة
  filteredCases = computed(() => {
    const term = this.searchTerm().trim().toLowerCase();
    const statusFilter = this.selectedStatusFilter();

    return this.cases().filter((caseItem: any) => {
      const matchesSearch =
        !term ||
        caseItem.title?.toLowerCase().includes(term) ||
        caseItem.caseNumber?.toLowerCase().includes(term) ||
        caseItem.courtName?.toLowerCase().includes(term);

      const matchesStatus = statusFilter === 'all' || caseItem.status === statusFilter;

      return matchesSearch && matchesStatus;
    });
  });

  // معالجة مشكلة [object Object] للجلسة القادمة
  getFormattedSession(session: any): string {
    if (!session) return 'لا توجد جلسات محددة';
    if (typeof session === 'string') return session;
    if (typeof session === 'object') {
      // قراءة تاريخ أو عنوان الجلسة من الـ Object الخاص بها
      const date = session.sessionDate || session.date || '';
      const title = session.title || session.notes || '';
      if (date || title) {
        return `${date} ${title ? '- ' + title : ''}`.trim();
      }
    }
    return 'جلسة مسجلة';
  }

  onSearch(event: Event): void {
    const value = (event.target as HTMLInputElement).value;
    this.searchTerm.set(value);
  }

  setStatusFilter(status: number | 'all'): void {
    this.selectedStatusFilter.set(status);
  }

  get totalCases(): number {
    return this.totalCount || this.cases().length;
  }

  viewCaseDetails(caseItem: ClientCase): void {
    this.router.navigate(['/client', 'client-cases', caseItem.id]);
  }

  getStatusClass(status: number): string {
    switch (status) {
      case 0:
        return 'status-draft';
      case 1:
        return 'status-active';
      case 2:
        return 'status-open';
      case 3:
        return 'status-progress';
      case 4:
        return 'status-closed';
      case 5:
        return 'status-archived';
      case 6:
        return 'status-postponed';
      case 7:
        return 'status-won';
      case 8:
        return 'status-lost';
      default:
        return 'status-default';
    }
  }

  getStatusText(status: number): string {
    switch (status) {
      case 0:
        return 'مسودة';
      case 1:
        return 'نشطة';
      case 2:
        return 'مفتوحة';
      case 3:
        return 'قيد التنفيذ';
      case 4:
        return 'مغلقة';
      case 5:
        return 'مؤرشفة';
      case 6:
        return 'مؤجلة';
      case 7:
        return 'تم كسبها';
      case 8:
        return 'تم خسارتها';
      default:
        return 'غير معروف';
    }
  }

  goToNextPage(): void {
    if (!this.hasNextPage) return;
    this.currentPage++;
    this.loadCases();
    window.scrollTo({ top: 0, behavior: 'smooth' });
  }

  goToPreviousPage(): void {
    if (!this.hasPreviousPage) return;
    this.currentPage--;
    this.loadCases();
    window.scrollTo({ top: 0, behavior: 'smooth' });
  }
}
