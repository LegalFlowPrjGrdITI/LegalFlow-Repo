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
  private cdr = inject(ChangeDetectorRef);
  consultations: any[] = [];
  isLoading = true;

  ngOnInit(): void {
    this.loadConsultations();
  }

  loadConsultations(): void {
    this.isLoading = true;
    this.consultationService.getMyConsultations().subscribe({
      next: (res: any) => {
        this.consultations = res.data || res;
        this.isLoading = false;
        this.cdr.detectChanges();
      },
      // next: (res: any) => {
      // const raw = res.data || res;
      // this.consultations = raw.map((item: any) => ({
      //   ...item,
      //   lawyerName: item.otherPartyName,
      //   responseNotes: item.lawyerNotes,
      // }));
      //   this.isLoading = false;
      //   this.cdr.detectChanges();
      // },
      error: (err) => {
        console.error('Error loading consultations', err);
        this.isLoading = false;
        this.cdr.detectChanges();
      },
    });
  }

  openChat(item: any): void {
    this.router.navigate(['/client/lawyer-chat'], {
      queryParams: {
        consultationId: item.id,
        lawyerId: item.lawyerId,
      },
    });
  }

  getStatusBadgeClass(status: string | number): string {
    switch (status) {
      case 'Approved':
      case 1:
        return 'bg-success-subtle text-success border border-success-subtle';
      case 'Rejected':
      case 2:
        return 'bg-danger-subtle text-danger border border-danger-subtle';
      case 'Pending':
      case 0:
        return 'bg-warning-subtle text-warning-emphasis border border-warning-subtle';
      default:
        return 'bg-light text-secondary';
    }
  }

  getStatusLabel(status: string | number): string {
    switch (status) {
      case 'Approved':
      case 1:
        return 'تم القبول';
      case 'Rejected':
      case 2:
        return 'مرفوضة';
      case 'Pending':
      case 0:
        return 'قيد الانتظار';
      default:
        return 'غير محدد';
    }
  }

  getConsultationTypeLabel(type: string | number): string {
    switch (type) {
      case 0:
      case 'written':
        return 'استشارة كتابية';
      case 1:
      case 'call':
        return 'استشارة هاتفية';
      case 2:
      case 'meeting':
        return 'حضور بالمكتب';
      case 3:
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
