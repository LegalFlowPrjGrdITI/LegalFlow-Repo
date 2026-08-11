import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';
import { LawyerProfileService } from '../lawyer-profile/services/lawyer-profileServices';
import { ConsultationService } from '../../services/consultation.service';

@Component({
  selector: 'app-consultation-loading',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './consultation-loading.html',
  styleUrl: './consultation-loading.css',
})
export class ConsultationLoading implements OnInit {
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly lawyerService = inject(LawyerProfileService);
  private readonly consultationService = inject(ConsultationService);

  lawyerData = signal<any>(null);
  consultationData = signal<any>(null);
  isLoading = signal<boolean>(true);

  consultationId = '';
  lawyerId = '';
  typeId = 0;

  ngOnInit(): void {
    this.route.queryParams.subscribe(params => {
      this.consultationId = params['consultationId'] || '';
      this.lawyerId = params['lawyerId'] || '';
      this.typeId = Number(params['type']) || 0;

      if (this.lawyerId) {
        this.loadLawyerDetails(this.lawyerId);
      }

      if (this.consultationId) {
        this.loadConsultationDetails(this.consultationId);
      } else {
        this.isLoading.set(false);
      }
    });
  }

  loadLawyerDetails(id: string): void {
    this.lawyerService.getLawyerById(id).subscribe({
      next: (res: any) => {
        this.lawyerData.set(res.data || res);
      },
      error: (err) => console.error(err)
    });
  }

  loadConsultationDetails(id: string): void {
    this.consultationService.getConsultationById(id).subscribe({
      next: (res: any) => {
        this.consultationData.set(res.data || res);
        this.isLoading.set(false);
      },
      error: (err) => {
        console.error(err);
        this.isLoading.set(false);
      }
    });
  }

  getTypeLabel(): string {
    const consultation = this.consultationData();
    const type = consultation ? consultation.type : this.typeId;

    switch (type) {
      case 0: case 'call': return 'مكالمة هاتفية';
      case 1: case 'video': return 'فيديو كول';
      case 2: case 'meeting': return 'اجتماع شخصي (بالمكتب)';
      case 3: case 'written': return 'استشارة كتابية';
      default: return 'استشارة قانونية';
    }
  }
}