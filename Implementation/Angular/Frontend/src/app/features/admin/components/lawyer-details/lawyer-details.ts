import {
  Component,
  OnInit,
  ChangeDetectorRef
} from '@angular/core';

import { CommonModule } from '@angular/common';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';

import {
  LawyerDetails,
  LawyerDocument,
  UserStatus
} from './../../models/lawyer.model';

import { LawyerService } from './../../services/lawyer-management';
import { environment } from './../../../../environments/environment';

@Component({
  selector: 'app-lawyer-details',
  standalone: true,

  imports: [
    CommonModule,
    RouterModule
  ],

  templateUrl: './lawyer-details.html',
  styleUrl: './lawyer-details.css'
})
export class LawyerDetailsComponent implements OnInit {

  lawyer: LawyerDetails | null = null;

  documents: LawyerDocument[] = [];

  loading = true;

  errorMessage: string | null = null;

  private lawyerId: string | null = null;

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private lawyerService: LawyerService,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {

    this.lawyerId = this.route.snapshot.paramMap.get('id');

    if (!this.lawyerId) {
      this.loading = false;
      this.errorMessage = 'معرف المحامي غير موجود.';
      return;
    }

    this.loadLawyer(this.lawyerId);
    this.loadDocuments(this.lawyerId);
  }

  loadLawyer(id: string): void {

    this.loading = true;

    this.lawyerService
      .getById(id)
      .subscribe({
        next: (response) => {
          this.lawyer = response;
          this.loading = false;
          this.cdr.detectChanges();
        },
        error: (err) => {
          console.error('Failed to load lawyer details', err);
          this.errorMessage = 'حدث خطأ أثناء تحميل بيانات المحامي.';
          this.loading = false;
          this.cdr.detectChanges();
        }
      });
  }

  loadDocuments(lawyerId: string): void {

    this.lawyerService
      .getLawyerDocuments(lawyerId)
      .subscribe({
        next: (response) => {
          this.documents = response.data ?? [];
          this.cdr.detectChanges();
        },
        error: (err) => {
          console.error('Failed to load lawyer documents', err);
          this.documents = [];
          this.cdr.detectChanges();
        }
      });
  }

  goBack(): void {
    this.router.navigate(['/admin/lawyers-management']);
  }

  documentUrl(doc: LawyerDocument): string {
    const backendHost = environment.BACK_API_URL.replace(/\/api\/V1\/?$/, '');
    return `${backendHost}${doc.filePath}`;
  }

  get initial(): string {
    return this.lawyer?.name
      ? this.lawyer.name.charAt(0)
      : '؟';
  }

  getStatusLabel(status: UserStatus): string {

    switch (status) {

      case UserStatus.Active:
        return 'نشط';

      case UserStatus.Pending:
        return 'قيد المراجعة';

      case UserStatus.Deactivated:
        return 'معطل';

      case UserStatus.Suspended:
        return 'موقوف';

      default:
        return '-';
    }
  }

  getStatusClass(status: UserStatus): string {

    switch (status) {

      case UserStatus.Active:
        return 'status-active';

      case UserStatus.Pending:
        return 'status-pending';

      case UserStatus.Deactivated:
        return 'status-deactivated';

      case UserStatus.Suspended:
        return 'status-suspended';

      default:
        return '';
    }
  }

  isImage(contentType: string): boolean {
    return contentType?.toLowerCase().startsWith('image/');
  }

  formatSize(bytes: number): string {

    if (!bytes) return '-';

    if (bytes < 1024) return `${bytes} B`;

    if (bytes < 1024 * 1024) return `${(bytes / 1024).toFixed(1)} KB`;

    return `${(bytes / (1024 * 1024)).toFixed(1)} MB`;
  }
}
