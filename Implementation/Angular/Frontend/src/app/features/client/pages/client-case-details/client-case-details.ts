import { CommonModule } from '@angular/common';
import { Component, inject, OnInit, signal } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { NgIconComponent, provideIcons } from '@ng-icons/core';
import {
  heroFolder,
  heroMagnifyingGlass,
  heroFunnel,
  heroArrowPath,
  heroExclamationTriangle,
  heroFolderOpen,
  heroScale,
  heroDocumentText,
  heroBuildingLibrary,
  heroCalendarDays,
  heroArrowLeft,
  heroFlag,
  heroInformationCircle,
  heroUser,
  heroHashtag,
  heroClock,
  heroMapPin,
  heroDocument,
  heroLockClosed,
  heroArrowTopRightOnSquare,
  heroChatBubbleBottomCenterText,
  heroArrowRight,
  heroChevronDown,
} from '@ng-icons/heroicons/outline';
import {
  ClientCaseDetails,
  ClientCaseSession,
  ClientCaseDocument,
} from '../../models/client-case-details';

import { ClientService } from '../../services/client-service';

@Component({
  selector: 'app-client-case-details',
  standalone: true,
  imports: [
    CommonModule,
    NgIconComponent,
  ],
  providers: [
    provideIcons({
      heroFolder,
      heroMagnifyingGlass,
      heroFunnel,
      heroArrowPath,
      heroExclamationTriangle,
      heroFolderOpen,
      heroScale,
      heroDocumentText,
      heroBuildingLibrary,
      heroCalendarDays,
      heroArrowLeft,
      heroFlag,
      heroInformationCircle,
      heroUser,
      heroHashtag,
      heroClock,
      heroMapPin,
      heroDocument,
      heroLockClosed,
      heroArrowTopRightOnSquare,
      heroChatBubbleBottomCenterText,
      heroArrowRight,
      heroChevronDown,
    }),
  ],
  templateUrl: './client-case-details.html',
  styleUrl: './client-case-details.css',
})
export class ClientCaseDetailsComponent implements OnInit {

  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly clientService = inject(ClientService);

  caseDetails = signal<ClientCaseDetails | null>(null);

  loading = signal(true);
  errorMessage = signal<string | null>(null);

  ngOnInit(): void {
    const caseId = this.route.snapshot.paramMap.get('caseId');
  console.log('Case ID:', caseId);

    if (!caseId) {
      this.errorMessage.set('رقم القضية غير صالح');
      this.loading.set(false);
      return;
    }

    this.loadCaseDetails(caseId);
  }

  private loadCaseDetails(caseId: string): void {
    this.loading.set(true);
    this.errorMessage.set(null);

    this.clientService.getCaseDetails(caseId).subscribe({
      next: (response) => {
        console.log(response.data)
        if (!response.succeeded || !response.data) {
          this.errorMessage.set(
            response.message || 'تعذر تحميل تفاصيل القضية'
          );

          this.loading.set(false);
          return;
        }

        this.caseDetails.set(response.data);
        this.loading.set(false);
      },

      error: () => {
        this.errorMessage.set(
          'حدث خطأ أثناء تحميل تفاصيل القضية'
        );

        this.loading.set(false);
      },
    });
  }

  goBack(): void {
    this.router.navigate(['/client', 'client-cases']);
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
        return 'غير محدد';
    }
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

  getRiskClass(riskLevel: string | null): string {
    switch (riskLevel) {
      case 'عالي':
        return 'risk-high';

      case 'متوسط':
        return 'risk-medium';

      case 'منخفض':
        return 'risk-low';

      default:
        return 'risk-default';
    }
  }

  formatFileSize(size: number): string {

    if (size < 1024) {
      return `${size} B`;
    }

    if (size < 1024 * 1024) {
      return `${(size / 1024).toFixed(1)} KB`;
    }

    if (size < 1024 * 1024 * 1024) {
      return `${(size / (1024 * 1024)).toFixed(1)} MB`;
    }

    return `${(size / (1024 * 1024 * 1024)).toFixed(1)} GB`;
  }

  getFileType(document: ClientCaseDocument): string {

    if (document.contentType === 'application/pdf') {
      return 'PDF';
    }

    if (
      document.contentType ===
      'application/vnd.openxmlformats-officedocument.wordprocessingml.document'
    ) {
      return 'DOCX';
    }

    if (
      document.contentType ===
      'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet'
    ) {
      return 'XLSX';
    }

    return 'FILE';
  }

  getSessionStatusText(status: number): string {

    switch (status) {
      case 1:
        return 'مجدولة';

      default:
        return 'غير محددة';
    }
  }

  getSessionTypeText(type: number): string {

    switch (type) {
      case 1:
        return 'جلسة محكمة';

      default:
        return 'جلسة';
    }
  }

  openAllDocuments(): void {
    const caseId = this.caseDetails()?.id;

    if (!caseId) {
      return;
    }

    // هنربطها لاحقًا بصفحة كل ملفات القضية
    console.log('Open all documents:', caseId);
  }
}