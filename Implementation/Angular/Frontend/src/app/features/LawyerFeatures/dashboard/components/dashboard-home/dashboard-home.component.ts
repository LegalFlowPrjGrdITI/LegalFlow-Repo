import { CommonModule } from '@angular/common';
import { HttpClient } from '@angular/common/http';
import { ChangeDetectorRef, Component, inject } from '@angular/core';
import { RouterLink, RouterLinkActive } from '@angular/router';
import { NgIcon, provideIcons } from '@ng-icons/core';
import {
    lucideBadgeCheck,
    lucideCalendarDays,
    lucideEye,
    lucideFilePenLine,
    lucideFileText,
    lucidePlus,
    lucideScale,
    lucideSparkles,
    lucideUpload,
} from '@ng-icons/lucide';
import { CaseService } from '../../../../../core/services/case.service';
import { DocumentService } from '../../../../../core/services/document.service';
import { JwtService } from '../../../../auth/services/JwtService';
import { ChatHubService } from '../../../../client/services/chat-hub';

@Component({
  selector: 'app-dashboard-home',

  standalone: true,

  imports: [NgIcon, CommonModule, RouterLink, RouterLinkActive],

  providers: [
    provideIcons({
      lucideScale,
      lucideBadgeCheck,
      lucideCalendarDays,
      lucideFileText,
      lucidePlus,
      lucideUpload,
      lucideSparkles,
      lucideFilePenLine,
      lucideEye,
    }),
  ],

  templateUrl: './dashboard-home.component.html',

  styleUrl: './dashboard-home.component.css',
})
export class DashboardHomeComponent {
  private readonly chatHub = inject(ChatHubService);

  private readonly caseService = inject(CaseService);
  private readonly _jwtService = inject(JwtService);

  private readonly documentService = inject(DocumentService);

  private http = inject(HttpClient);

  private cdr = inject(ChangeDetectorRef);

  // dashboard data

  cases: any[] = [];

  allCases: any[] = [];

  activeCasesCount = 0;

  wonCasesCount = 0;

  sessions: any[] = [];

  documentsCount = 0;

  lawyerName = '';

  currentDate = '';

  casesError = false;

  sessionsError = false;

  ngOnInit() {
    this.chatHub.startConnection();

    this.loadCases();

    this.loadSessions();

    this.loadDocuments();

    this.loadUserInfo();
  }

  loadUserInfo() {
    this.lawyerName = this._jwtService.getUserName() || '';
    console.log('Lawyer Name:', this.lawyerName);

    this.currentDate = new Date().toLocaleDateString('ar-EG', {
      weekday: 'long',
      year: 'numeric',
      month: 'long',
      day: 'numeric',
    });
  }

  loadSessions() {
    this.http
      .get<any>('https://localhost:7081/api/V1/Session/calendar')

      .subscribe({
        next: (res) => {
          this.sessions = res.data

            .filter((session: any) => {
              const sessionDate = new Date(session.date);

              const today = new Date();

              today.setHours(0, 0, 0, 0);

              return sessionDate >= today;
            })

            .sort((a: any, b: any) => new Date(a.date).getTime() - new Date(b.date).getTime())

            .slice(0, 3);

          this.cdr.detectChanges();
        },

        error: (err) => {
          console.log('Sessions error', err);

          this.sessionsError = true;
        },
      });
  }

  loadDocuments() {
    this.documentService
      .GetDocumentsByLawyer()

      .subscribe({
        next: (res: any) => {
          this.documentsCount = res.data.length;

          this.cdr.detectChanges();
        },

        error: (err) => {
          console.log('Documents loading error', err);
        },
      });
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

      default:
        return 'غير معروف';
    }
  }

  loadCases() {
    this.caseService

      .getDashboard(1, 10)

      .subscribe({
        next: (res: any) => {
          console.log('ALL CASES', this.allCases);

          console.log('ACTIVE COUNT', this.allCases.filter((x) => x.status === 1).length);

          // كل القضايا اللي رجعها الـ API
          this.allCases = res.data;

          // الجدول فقط آخر 5
          this.cases = [...this.allCases]

            .sort(
              (a: any, b: any) => new Date(b.createdAt).getTime() - new Date(a.createdAt).getTime(),
            )

            .slice(0, 5);

          // الكارد يعتمد على كل الداتا
          this.activeCasesCount = this.allCases.filter((x) => x.status === 1).length;

          // مؤقتا نفس الـ active
          this.wonCasesCount = this.activeCasesCount;

          this.cdr.detectChanges();
        },

        error: (err) => {
          console.log('Cases loading error', err);

          this.casesError = true;
        },
      });
  }
}
