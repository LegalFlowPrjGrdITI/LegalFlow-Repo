import { CommonModule } from '@angular/common';
import { Component, inject, OnInit, signal } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { Button } from '../../../../shared/ui/button/button';
import { ConsultationListItem } from '../../models/consultation.model';
import { ConsultationService } from '../../services/consultation.service';

@Component({
  selector: 'app-consultation-detail',
  standalone: true,
  imports: [CommonModule, Button],
  templateUrl: './consultation-detail.html',
  styleUrl: './consultation-detail.css',
})
export class ConsultationDetail implements OnInit {
  private readonly _route = inject(ActivatedRoute);
  private readonly _router = inject(Router);
  private readonly _consultationService = inject(ConsultationService);

  consultation = signal<ConsultationListItem | null>(null);
  isLoading = signal(true);
  isActionLoading = signal(false);

  ngOnInit(): void {
    const id = this._route.snapshot.paramMap.get('id');
    if (id) {
      this.loadDetail(id);
    }
  }

  loadDetail(id: string): void {
    this.isLoading.set(true);
    this._consultationService.getById(id).subscribe({
      next: (res) => {
        this.isLoading.set(false);
        if (res.succeeded && res.data) {
          this.consultation.set(res.data);
        }
      },
      error: () => this.isLoading.set(false),
    });
  }

respond(approve: boolean): void {
  console.log('Button clicked! Approve status:', approve); // 👈 للتحقق من وصول الضغطة
  const c = this.consultation();
  console.log('Current consultation:', c);

  if (!c) return;

  this.isActionLoading.set(true);
  
  this._consultationService.respond({ 
    consultationId: c.id, 
    approve,
    responseNotes: '' 
  }).subscribe({
    next: (res) => {
      console.log('Response from API:', res); 
      this.isActionLoading.set(false);
      if (res.succeeded) {
        this.loadDetail(c.id);
      }
    },
    error: (err) => {
      console.error('HTTP Error:', err);
      this.isActionLoading.set(false);
    },
  });
}

  statusLabel(status: number): string {
    const map: Record<number, string> = {
      0: 'بانتظار الرد',
      1: 'تم القبول',
      2: 'مرفوضة',
      3: 'مكتملة',
      4: 'ملغاة',
      5: 'لم يحضر',
    };
    return map[status] ?? 'غير معروف';
  }

  statusClass(status: number): string {
    const map: Record<number, string> = {
      0: 'tag-pending',
      1: 'tag-approved',
      2: 'tag-rejected',
      3: 'tag-completed',
      4: 'tag-rejected',
      5: 'tag-rejected',
    };
    return map[status] ?? 'tag-pending';
  }

  typeLabel(type: number): string {
    const map: Record<number, string> = {
      0: 'استشارة مكتوبة',
      1: 'مكالمة هاتفية',
      2: 'اجتماع شخصي',
      3: 'فيديو كول',
    };
    return map[type] ?? 'استشارة';
  }

  goBack(): void {
    this._router.navigate(['/lawyer/consultations']);
  }
}