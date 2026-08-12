import { JwtService } from '../../../../auth/services/Decode.service';
import { DashboardService } from './../../services/dashboard.service';
import { CaseService } from '../../../../../core/services/case.service';
import { ChatHubService } from '../../../../client/services/chat-hub';
import { CommonModule } from '@angular/common';
import { NgIcon, provideIcons } from '@ng-icons/core';
import { HttpClient } from '@angular/common/http';
import { DocumentService } from '../../../../../core/services/document.service';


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
import { Component, ChangeDetectorRef, inject } from '@angular/core';
import { RouterLink } from '@angular/router';

@Component({

  selector: 'app-dashboard-home',

  standalone: true,

  imports: [
    NgIcon,
    CommonModule,
    RouterLink
  ],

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

  private readonly documentService = inject(DocumentService);

  private http = inject(HttpClient);

  private cdr = inject(ChangeDetectorRef);

  private readonly dashboardService = inject(DashboardService);

  private readonly jwtService = inject(JwtService);
  // dashboard data

  cases: any[] = [];

  allCases: any[] = [];


  activeCasesCount = 0;

  wonCasesCount = 0;

  documentsCount = 0;


  sessions: any[] = [];



  lawyerName = '';

  currentDate = '';


  casesError = false;

  sessionsError = false;
  upcomingSessionsCount = 0;


  ngOnInit() {


    this.chatHub.startConnection();


    this.loadCases();

    this.loadSessions();

    this.loadStatistics();

    this.loadUserInfo();


  }

  loadStatistics() {

    this.dashboardService
      .GetStatistics()
      .subscribe({

        next: (res: any) => {


          this.activeCasesCount =
            res.activeCasesCount;


          this.wonCasesCount =
            res.wonCasesCount;


          this.documentsCount =
            res.newDocumentsCount;

          this.upcomingSessionsCount = res.upcomingSessionsCount;




          this.cdr.detectChanges();


        },


        error: (err: any) => {

          console.log(
            'Dashboard statistics error',
            err
          );

        }

      });

  }


  loadUserInfo() {

    this.lawyerName =
      this.jwtService.getUserName() ?? '';

    this.currentDate =
      new Date()
        .toLocaleDateString('ar-EG', {
          weekday: 'long',
          year: 'numeric',
          month: 'long',
          day: 'numeric'
        });

  }

  loadSessions() {

  this.dashboardService
    .GetUpcomingSessions()
    .subscribe({

      next:(res:any)=>{

        const now = new Date();

        const upcoming = res.filter((session:any)=>{

          const startTime = new Date(session.startAt);

          return startTime >= now;

        });
console.log("ALL FROM API:", res.length);
        console.log("AFTER FILTER:", upcoming.length);
        console.log("UPCOMING DATA:", upcoming);

        this.sessions =
          upcoming
          .sort((a:any,b:any)=>
            new Date(a.startAt).getTime()
            -
            new Date(b.startAt).getTime()
          )
          .slice(0,3);


        this.cdr.detectChanges();

      }

    });

}




  loadDocuments() {


    this.documentService
      .GetDocumentsByLawyer()

      .subscribe({


        next: (res: any) => {


          this.documentsCount =
            res.data.length;


          this.cdr.detectChanges();


        },


        error: (err) => {


          console.log(
            'Documents loading error',
            err
          );


        }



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

      case 7:
        return 'مكسوبة';

      case 8:
        return 'خاسرة';

      default:
        return 'غير معروف';
    }
  }





  loadCases() {

    this.dashboardService.GetCases()
      .subscribe({

        next: (res: any) => {

          this.allCases = res;

          this.cases = [...this.allCases]
            .sort((a: any, b: any) =>
              new Date(b.createdAt).getTime()
              -
              new Date(a.createdAt).getTime()
            )
            .slice(0, 5);

          this.cdr.detectChanges();
        }

      });

  }



}