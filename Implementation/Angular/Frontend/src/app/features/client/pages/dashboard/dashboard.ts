import { ChangeDetectorRef, Component, inject, OnInit } from '@angular/core';
import { Router, RouterLink } from '@angular/router';

import { JwtService } from '../../../auth/services/Decode.service';
import { ClientCase } from '../../models/clientcases';
import { ClientService } from '../../services/client-service';
import { DatePipe } from '@angular/common';

@Component({
  selector: 'app-dashboard',
  imports: [RouterLink, DatePipe],
  templateUrl: './dashboard.html',
  styleUrl: './dashboard.css',
})
export class Dashboard implements OnInit {
  private readonly cdr = inject(ChangeDetectorRef);
  private readonly jwtService = inject(JwtService);
  private readonly clientService = inject(ClientService);
  private readonly router = inject(Router);

  userName: string | null = null;
  isTempClient = false;

  cases: ClientCase[] = [];

  displayedCases: ClientCase[] = [];

  totalCases = 0;

  loading = false;

  errorMessage = '';

  ngOnInit(): void {
    this.userName = this.jwtService.getUserName();
    this.isTempClient = this.jwtService.getRole() === 'TempClient';

    this.loadDashboardData();
  }

  // =========================
  // LOAD DASHBOARD DATA
  // =========================
  loadDashboardData(): void {
    this.loading = true;
    this.errorMessage = '';

    this.clientService.getMyCases(1, 5).subscribe({
      next: (response) => {
        if (!response.succeeded || !response.data) {
          this.errorMessage = 'تعذر تحميل القضايا';
          this.loading = false;
          this.cdr.detectChanges();
          return;
        }

        this.cases = response.data.data;
        this.totalCases = response.data.totalCount;
        this.displayedCases = this.cases.slice(0, 2);
        this.loading = false;

        this.cdr.detectChanges();
      },

      error: (error: any) => {
        this.errorMessage = 'حدث خطأ أثناء تحميل بيانات القضايا';
        this.loading = false;
        this.cdr.detectChanges();
      },
    });
  }
  // =========================
  // STATUS TEXT
  // =========================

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

  // =========================
  // STATUS CSS CLASS
  // =========================

  getStatusClass(status: number): string {
    switch (status) {
      case 0:
        return 'draft';

      case 1:
        return 'active';

      case 2:
        return 'open';

      case 3:
        return 'in-progress';

      case 4:
        return 'closed';

      case 5:
        return 'archived';

      case 6:
        return 'postponed';

      case 7:
        return 'won';

      case 8:
        return 'lost';

      default:
        return '';
    }
  }

  // =========================
  // VIEW CASE DETAILS
  // =========================

  viewCaseDetails(caseItem: ClientCase): void {
    this.router.navigate(['/client', 'client-cases', caseItem.id]);
  }
  hasUpcomingSessions(): boolean {
    return this.cases.some((c) => !!c.nextSession);
  }
}
