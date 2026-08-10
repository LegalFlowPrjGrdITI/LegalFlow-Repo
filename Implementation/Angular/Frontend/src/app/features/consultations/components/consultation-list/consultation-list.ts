import { CommonModule } from '@angular/common';
import { Component, inject, OnInit, signal } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { Button } from '../../../../shared/ui/button/button';
import { ConsultationService } from '../../services/consultation.service';
import { ConsultationListItem } from '../../models/consultation.model';
import { ConsultationFeesModal } from '../../consultation-fees-modal/consultation-fees-modal';

@Component({
  selector: 'app-consultation-list',
  standalone: true,
  imports: [CommonModule, Button, ConsultationFeesModal,RouterLink],
  templateUrl: './consultation-list.html',
  styleUrl: './consultation-list.css',
})
export class ConsultationList implements OnInit {
  private readonly _consultationService = inject(ConsultationService);
  private readonly _router = inject(Router);

  consultations = signal<ConsultationListItem[]>([]);
  isLoading = signal<boolean>(false);
  isFeesModalOpen = signal<boolean>(false);

  ngOnInit(): void {
    this.loadConsultations();
  }

  loadConsultations(): void {
    this.isLoading.set(true);
    this._consultationService.getMine().subscribe({
      next: (res) => {
        this.isLoading.set(false);
        if (res.succeeded && res.data) this.consultations.set(res.data);
      },
      error: () => this.isLoading.set(false),
    });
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