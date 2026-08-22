import { ChangeDetectorRef, Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router, RouterModule } from '@angular/router';
import { ConsultationService } from '../../services/consultation.service';

@Component({
  selector: 'app-consultation-list',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './consultation-list.html',
  styleUrl: './consultation-list.css',
})
export class ConsultationListComponent implements OnInit {
  private readonly consultationService = inject(ConsultationService);
  private readonly router = inject(Router);
  private readonly cdr = inject(ChangeDetectorRef);

  consultations: any[] = [];
  isLoading = true;

  ngOnInit(): void {
    this.loadConsultations();
  }

  loadConsultations(): void {
    this.isLoading = true;
    this.consultationService.getMyConsultations().subscribe({
      next: (res: any) => {
        const raw = res.data?.items || res.data || res || [];
        this.consultations = raw.map((item: any) => ({
          ...item,
          lawyerName: item.otherPartyName || item.lawyerName,
          responseNotes: item.lawyerNotes || item.responseNotes,
          // ضمان وجود معرف المحامي بأسماء مختلفة من الـ API
          lawyerUserId: item.lawyerUserId || item.lawyerId || item.otherPartyId,
        }));
        this.isLoading = false;
        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('Error loading consultations', err);
        this.isLoading = false;
        this.cdr.detectChanges();
      },
    });
  }

  openChat(item: any): void {
  const targetUserId =
    item.lawyerUserId ||
    item.lawyerId ||
    item.otherPartyId;

  if (!targetUserId) {
    console.error(
      'لم يتم العثور على المعرف الخاص بالمحامي:',
      item
    );

    return;
  }

  this.router.navigate(['/client/lawyer-chat'], {
    queryParams: {
      userId: targetUserId,
      consultationId: item.id,

      // نمرر بيانات المحامي للعرض الفوري
      lawyerName: item.lawyerName || 'المحامي',
      lawyerPhoto: item.lawyerPhoto || '',
    },
  });
}
  getStatusBadgeClass(status: string | number): string {
    const strStatus = String(status).toLowerCase();
    switch (strStatus) {
      case 'approved':
      case 'accepted':
      case '1':
        return 'bg-success-subtle text-success border border-success-subtle';
      case 'rejected':
      case 'declined':
      case '2':
        return 'bg-danger-subtle text-danger border border-danger-subtle';
      case 'pending':
      case '0':
        return 'bg-warning-subtle text-warning-emphasis border border-warning-subtle';
      default:
        return 'bg-light text-secondary';
    }
  }

  getStatusLabel(status: string | number): string {
    const strStatus = String(status).toLowerCase();
    switch (strStatus) {
      case 'approved':
      case 'accepted':
      case '1':
        return 'تم القبول';
      case 'rejected':
      case 'declined':
      case '2':
        return 'مرفوضة';
      case 'pending':
      case '0':
        return 'قيد الانتظار';
      default:
        return 'غير محدد';
    }
  }

  getConsultationTypeLabel(type: string | number): string {
    const strType = String(type).toLowerCase();
    switch (strType) {
      case '0':
      case 'written':
        return 'استشارة كتابية';
      case '1':
      case 'call':
        return 'استشارة هاتفية';
      case '2':
      case 'meeting':
        return 'حضور بالمكتب';
      case '3':
      case 'video':
        return 'فيديو كول';
      default:
        return 'استشارة قانونية';
    }
  }

  mapsLink(address: string): string {
    return 'https://www.google.com/maps/search/?api=1&query=' + encodeURIComponent(address);
  }
}