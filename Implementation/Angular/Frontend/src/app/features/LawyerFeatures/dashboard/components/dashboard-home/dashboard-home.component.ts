import { DashboardService } from './../../services/dashboard.service';
import { CommonModule } from '@angular/common';
import { NgIcon, provideIcons } from '@ng-icons/core';
import { HttpClient } from '@angular/common/http';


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

    this.http.get<any>(
      'https://localhost:7081/api/V1/Session/calendar'
    )
      .subscribe({

        next: (res) => {


          const upcomingSessions = res.data.filter((session: any) => {


            const sessionDate =
              new Date(session.date);


            const today =
              new Date();


            today.setHours(0, 0, 0, 0);


            return sessionDate >= today;


          });


          // العدد الحقيقي للكارد
          this.upcomingSessionsCount =
            upcomingSessions.length;


          // اللي يظهر في القائمة فقط
          this.sessions =
            upcomingSessions
              .sort((a: any, b: any) =>
                new Date(a.date).getTime()
                -
                new Date(b.date).getTime()
              )
              .slice(0, 3);



          this.cdr.detectChanges();


        },


        error: (err) => {

          console.log(
            'Sessions error',
            err
          );

          this.sessionsError = true;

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


      default:
        return 'غير معروف';


    }


  }





  loadCases() {


    this.caseService

      .getDashboard(1, 10)

      .subscribe({


        next: (res: any) => {


          console.log(
            'ALL CASES',
            this.allCases
          );






          // كل القضايا اللي رجعها الـ API
          this.allCases =
            res.data;



          // الجدول فقط آخر 5
          this.cases =

            [...this.allCases]

              .sort((a: any, b: any) =>

                new Date(b.createdAt).getTime()
                -
                new Date(a.createdAt).getTime()

              )

              .slice(0, 5);









          this.cdr.detectChanges();



        },



        error: (err) => {


          console.log(
            'Cases loading error',
            err
          );


          this.casesError = true;


        }


      });


  }



}