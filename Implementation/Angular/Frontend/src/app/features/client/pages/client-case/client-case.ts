import { CommonModule, DatePipe } from '@angular/common';
import { ChangeDetectorRef, Component, inject, signal } from '@angular/core';
import { NgIconComponent, provideIcons } from '@ng-icons/core';
import { ClientCase } from '../../models/clientcases';
import { ClientService } from '../../services/client-service';

import { Router } from '@angular/router';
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
  cases: ClientCase[] = [];

  loading = signal(false);
  errorMessage = '';
  currentPage = 1;
  pageSize = 5;

  totalPages = 0;
  totalCount = 0;

  hasPreviousPage = false;
  hasNextPage = false;
  ngOnInit(): void {
    this.loadCases();
  }

  private loadCases(): void {
    this.loading.set(true);

    this.errorMessage = '';

    this.clientService.getMyCases(this.currentPage, this.pageSize).subscribe({
      next: (response) => {
        console.log('My Cases Response:', response);

        const result = response.data;

        this.cases = result.data;

        this.currentPage = result.currentPage;
        this.totalPages = result.totalPages;
        this.totalCount = result.totalCount;
        this.pageSize = result.pageSize;

        this.hasPreviousPage = result.hasPreviousPage;
        this.hasNextPage = result.hasNextPage;

        this.loading.set(false);

        // this.cdr.detectChanges();
      },

      error: (error) => {
        console.error('Get My Cases Error:', error);

        this.loading.set(false);

        this.errorMessage = 'حدث خطأ أثناء تحميل القضايا';
      },
    });
  }

  get totalCases(): number {
    return this.cases.length;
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
        return '';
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
    if (!this.hasNextPage) {
      return;
    }

    this.currentPage++;

    this.loadCases();

    window.scrollTo({
      top: 0,
      behavior: 'smooth',
    });
  }
  goToPreviousPage(): void {
    if (!this.hasPreviousPage) {
      return;
    }

    this.currentPage--;

    this.loadCases();

    window.scrollTo({
      top: 0,
      behavior: 'smooth',
    });
  }
}
