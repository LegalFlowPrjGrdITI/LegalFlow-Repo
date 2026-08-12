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

  showNotesModal = signal(false);
  pendingApproveAction = signal<boolean>(true);
  notesText = signal('');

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
  openNotesModal(approve: boolean): void {
    this.pendingApproveAction.set(approve);
    this.notesText.set('');
    this.showNotesModal.set(true);
  }

  closeNotesModal(): void {
    this.showNotesModal.set(false);
  }
  notesPlaceholder(): string {
    const c = this.consultation();
    if (!c) return 'ملاحظات';
    const placeholderMap: Record<number, string> = {
      0: 'أي ملاحظات إضافية (اختياري)', // Written
      1: 'اكتب رقم التليفون اللي هتكلم العميل عليه', // Call
      2: 'اكتب عنوان المكتب أو مكان اللقاء بالتفصيل', // Meeting
      3: 'اكتب رابط الفيديو كول أو أي ملاحظات', // Video
    };
    return placeholderMap[c.type] ?? 'ملاحظات';
  }

  confirmNotesAndRespond(): void {
    const c = this.consultation();
    if (!c) return;

    this.isActionLoading.set(true);
    this.showNotesModal.set(false);

    this._consultationService
      .respond({
        consultationId: c.id,
        approve: this.pendingApproveAction(),
        responseNotes: this.notesText().trim(),
      })
      .subscribe({
        next: (res) => {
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

  respond(approve: boolean): void {
    console.log('Button clicked! Approve status:', approve);
    const c = this.consultation();
    console.log('Current consultation:', c);

    if (!c) return;

    this.isActionLoading.set(true);

    this._consultationService
      .respond({
        consultationId: c.id,
        approve,
        responseNotes: '',
      })
      .subscribe({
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
  updateStatus(newStatus: number): void {
    const c = this.consultation();
    if (!c) return;

    this.isActionLoading.set(true);
    this._consultationService.updateStatus({ consultationId: c.id, status: newStatus }).subscribe({
      next: (res) => {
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
  goBack(): void {
    this._router.navigate(['/lawyer/consultations']);
  }
  approveWithNotes(consultation: ConsultationListItem): void {
    const placeholderMap: Record<string, string> = {
      call: 'اكتب رقم التليفون اللي هتكلم العميل عليه',
      meeting: 'اكتب عنوان المكتب بالتفصيل',
      written: 'أي ملاحظات إضافية (اختياري)',
      video: 'أي ملاحظات إضافية (اختياري)',
    };
    const notes = prompt(placeholderMap[consultation.type] ?? 'ملاحظات');
    if (notes === null) return;

    this._consultationService
      .respond({ consultationId: consultation.id, approve: true, responseNotes: notes })
      .subscribe(() => this.loadDetail(consultation.id));
  }
}
