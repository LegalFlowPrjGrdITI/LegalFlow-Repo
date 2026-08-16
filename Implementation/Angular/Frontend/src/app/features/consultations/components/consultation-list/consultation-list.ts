import { CommonModule } from '@angular/common';
import { Component, computed, effect, inject, OnInit, signal } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { Button } from '../../../../shared/ui/button/button';
import { ConsultationService } from '../../services/consultation.service';
import { ConsultationListItem } from '../../models/consultation.model';
import { Pagination } from '../../../../shared/ui/pagination/pagination';
import { PagedResult } from '../../../../core/models/Response/response-result';

// export interface PagedResponse<T> {
//   currentPage: number;
//   data: T[];
//   hasNextPage: boolean;
//   hasPreviousPage: boolean;
//   messages: any[];
//   meta: any;
//   pageSize: number;
//   succeeded: boolean;
//   totalCount: number;
//   totalPages: number;
// }

@Component({
  selector: 'app-consultation-list',
  standalone: true,
  imports: [CommonModule, Button, RouterLink, Pagination],
  templateUrl: './consultation-list.html',
  styleUrl: './consultation-list.css',
})
export class ConsultationList implements OnInit {
  private readonly _consultationService = inject(ConsultationService);
  private readonly _router = inject(Router);

  currentPage = signal(1);
  pageSize = signal(10);

  pagedResult = signal<PagedResult<ConsultationListItem> | null>(null);
  isLoading = signal<boolean>(false);
  isFeesModalOpen = signal<boolean>(false);

  consultations = computed(() => this.pagedResult()?.items ?? []);

  constructor() {
    effect(() => {
      this.currentPage();
      this.pageSize();
      this.loadConsultations();
    });
  }

  ngOnInit(): void {}

  loadConsultations(): void {
    this.isLoading.set(true);
    this._consultationService.getMine(this.currentPage(), this.pageSize()).subscribe({
      next: (res: any) => {
        this.isLoading.set(false);
        if (res.succeeded) {
          this.pagedResult.set(res.data);
        }
      },
      error: () => this.isLoading.set(false),
    });
  }

  setPage(page: number): void {
    if (page < 1 || page > (this.pagedResult()?.totalPages || 1)) return;
    this.currentPage.set(page);
  }

  openFeesModal(): void {
    this.isFeesModalOpen.set(true);
  }

  onFeesModalClosed(): void {
    this.isFeesModalOpen.set(false);
  }

  goToDetail(id: string): void {
    this._router.navigate(['/lawyer/consultations', id]);
  }

  respond(event: Event, id: string, accept: boolean): void {
    event.stopPropagation();
    this._consultationService.respond({ consultationId: id, approve: accept }).subscribe({
      next: (res) => { if (res.succeeded) this.loadConsultations(); },
    });
  }

  getTypeMeta(type: number): { label: string; icon: string } {
    switch (type) {
      case 0: return { label: 'استشارة كتابية', icon: '' };
      case 1: return { label: 'استشارة هاتفية', icon: '' };
      case 2: return { label: 'استشارة حضورية', icon: '' };
      default: return { label: 'استشارة العامة', icon: '' };
    }
  }

  typeLabel(type: number): string { return this.getTypeMeta(type).label; }

  statusLabel(status: number): string {
    switch (status) {
      case 0: return 'قيد الانتظار';
      case 1: return 'مقبولة';
      case 2: return 'مرفوضة';
      case 3: return 'مكتملة';
      default: return 'غير محدد';
    }
  }

  statusClass(status: number): string {
    switch (status) {
      case 0: return 'status-pending';
      case 1: return 'status-accepted';
      case 2: return 'status-rejected';
      case 3: return 'status-completed';
      default: return '';
    }
  }
}