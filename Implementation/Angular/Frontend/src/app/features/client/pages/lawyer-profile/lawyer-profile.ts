import { CommonModule } from '@angular/common';
import {
  ChangeDetectorRef,
  Component,
  inject,
  OnInit
} from '@angular/core';
import {
  ActivatedRoute,
  Router,
  RouterModule
} from '@angular/router';
import {
  FormsModule,
  NgForm
} from '@angular/forms';

import {
  LawyerProfileResponse,
  LawyerReview,
  LawyerWorkingHour,
  Qualification
} from './models/model';

import { LawyerProfileService } from './services/lawyer-profileServices';
import { JwtService } from '../../../auth/services/Decode.service';
import { ClientService } from '../../services/client-service';

@Component({
  selector: 'app-lawyer-profile',
  standalone: true,
  imports: [
    CommonModule,
    RouterModule,
    FormsModule
  ],
  templateUrl: './lawyer-profile.html',
  styleUrls: ['./lawyer-profile.css']
})
export class LawyerProfile implements OnInit {

  // =========================================================
  // Dependencies
  // =========================================================

  private readonly cdr = inject(ChangeDetectorRef);
  private readonly lawyerProfileService =
    inject(LawyerProfileService);
  private readonly route =
    inject(ActivatedRoute);
  private readonly router =
    inject(Router);
  private readonly jwtService =
    inject(JwtService);
  private readonly clientService =
    inject(ClientService);


  // =========================================================
  // Lawyer
  // =========================================================

  lawyer: LawyerProfileResponse | null = null;


  // =========================================================
  // UI State
  // =========================================================

  isLoading = false;

  errorMessage = '';


  // =========================================================
  // IDs
  // =========================================================

  lawyerId = '';

  clientId = '';


  // =========================================================
  // Working Hours
  // =========================================================

  workingHours: LawyerWorkingHour[] = [];


  // =========================================================
  // Qualifications
  // =========================================================

  qualifications: Qualification[] = [];


  // =========================================================
  // Reviews
  // =========================================================

  reviews: LawyerReview[] = [];


  // =========================================================
  // Review Form
  // =========================================================

  review = {
    rate: 0,
    body: ''
  };

  isSubmittingReview = false;

  reviewSuccessMessage = '';

  reviewErrorMessage = '';


  // =========================================================
  // Days
  // =========================================================

  readonly days = [
    { id: 6, name: 'السبت' },
    { id: 0, name: 'الأحد' },
    { id: 1, name: 'الإثنين' },
    { id: 2, name: 'الثلاثاء' },
    { id: 3, name: 'الأربعاء' },
    { id: 4, name: 'الخميس' },
    { id: 5, name: 'الجمعة' }
  ];


  // =========================================================
  // Specializations
  // =========================================================

  specializations = [
    {
      id: '112BBB10-9C40-4B15-B4A8-044F333DF14C',
      name: 'الممارسة العامة'
    },
    {
      id: '0DCE5864-613E-4450-9822-410B2F177FBA',
      name: 'القانون المدني'
    },
    {
      id: '998186AC-B8B7-4AE7-94B1-D4C24310A010',
      name: 'القانون الجنائي'
    },
    {
      id: '6CFBB9B1-B23C-41FB-AA73-7B664ECD3550',
      name: 'قانون الأسرة'
    },
    {
      id: 'FBB5352F-42C6-4127-8496-CB7C371FC7DA',
      name: 'قانون الشركات'
    },
    {
      id: '0E971C8A-A9DD-453C-9CFA-E947B5173C94',
      name: 'القانون التجاري'
    },
    {
      id: '6209D7EA-A852-4F68-AD59-C1C0FB5817F6',
      name: 'قانون العقود'
    },
    {
      id: '0D205303-0811-46D0-9D77-A2783CAEB642',
      name: 'قانون العمل'
    },
    {
      id: '830E58A3-1C01-44B7-997B-5A74278FF9B2',
      name: 'القانون العقاري'
    },
    {
      id: '04638B92-48D2-485C-B272-D74340BD100D',
      name: 'قانون الملكية الفكرية'
    },
    {
      id: 'BEAB0DF9-0728-406A-BDAA-4614E701C7BB',
      name: 'القانون الضريبي'
    },
    {
      id: '789B5F31-3C92-4F0E-805A-75C48AEDB041',
      name: 'القانون المصرفي والمالي'
    },
    {
      id: 'FADF4FA3-A233-4D44-AFC7-A1342B4E8E0B',
      name: 'قانون التأمين'
    },
    {
      id: 'D2116C6B-001D-485D-BBF8-8DD744DDA70E',
      name: 'قانون الهجرة'
    },
    {
      id: '6B60B598-5A99-4ACF-970F-E04CE042E47B',
      name: 'القانون الإداري'
    },
    {
      id: '7291100D-A1D2-4A60-B905-96992131DE35',
      name: 'القانون الدستوري'
    },
    {
      id: '16EC2541-4EFE-4E17-B968-44DC47B9BB70',
      name: 'القانون الدولي'
    },
    {
      id: '45859BB4-8E41-4ABA-AEA3-42BD0E529E4E',
      name: 'القانون البيئي'
    },
    {
      id: 'AD6CFBCE-3277-4879-A354-7A46B613C2DF',
      name: 'قضايا الأخطاء الطبية'
    },
    {
      id: '46173FE9-521F-43B0-9099-5EF4096DEAF4',
      name: 'قضايا التعويضات والإصابات الشخصية'
    },
    {
      id: 'E6DCB1C9-C771-4B06-9C04-09205B57ECBD',
      name: 'قانون التشييد والبناء'
    },
    {
      id: '7B4E213D-3F38-4E22-9E2F-854967CF1EB3',
      name: 'قانون حماية المستهلك'
    },
    {
      id: 'E0C8B75B-6411-4B12-A6E3-B9918D5183EE',
      name: 'قانون الأمن السيبراني وحماية البيانات'
    },
    {
      id: '0F352A23-A669-4683-B2CD-32FCB0E20C67',
      name: 'قانون تكنولوجيا المعلومات'
    },
    {
      id: '4612D4D6-D87F-4464-BE57-44A6AB1538DB',
      name: 'قانون حقوق الإنسان'
    },
    {
      id: '596136E3-BF7D-4144-93A9-12DCB6E9626E',
      name: 'التحكيم وفض المنازعات'
    },
    {
      id: 'CBC83A1F-2B9C-4727-8C3A-4482C6D0D7AC',
      name: 'التقاضي'
    },
    {
      id: '41469C2A-18AF-4ABE-A50A-AC1B8ACA726E',
      name: 'التخطيط العقاري والوصايا'
    },
    {
      id: '7C37963F-679A-436D-B899-B6C842745739',
      name: 'قانون المواريث'
    },
    {
      id: '95C01131-6DD5-4D91-8CA8-60C78DBAE562',
      name: 'القانون البحري'
    },
    {
      id: '611ADC39-6A4C-4557-AA6B-AFF068902CE8',
      name: 'قانون الطيران'
    },
    {
      id: '9D21AB6F-BB69-4607-A912-484C8317D24C',
      name: 'قانون الطاقة والموارد الطبيعية'
    },
    {
      id: '8D5CE0C0-EE4E-4AD0-8D59-D7FF264A2AAC',
      name: 'القانون التعليمي'
    },
    {
      id: 'BD8EB214-4A97-4CB9-9890-4CF99773BA61',
      name: 'قانون الإعلام والترفيه'
    },
    {
      id: '976969F4-C754-4558-804C-A974232314AA',
      name: 'القانون الرياضي'
    },
    {
      id: '65337AB0-0189-4B12-B3FE-5AF5F9858957',
      name: 'القانون العسكري'
    },
    {
      id: 'EC448AD8-5CB3-40B9-B441-4D8FC9254B68',
      name: 'جرائم ذوي الياقات البيضاء'
    },
    {
      id: '012BCF59-C10B-49BA-8A50-4590C1B021B7',
      name: 'قانون المنافسة ومنع الاحتكار'
    },
    {
      id: '6289AB2D-C920-40DC-8E65-3ADF1ABB4AF0',
      name: 'قانون المشتريات والعقود الحكومية'
    }
  ];


  // =========================================================
  // Init
  // =========================================================

  ngOnInit(): void {

    // Client ID from JWT
    this.clientId =
      this.jwtService.getUserId() ?? '';

    console.log(
      'Client ID:',
      this.clientId
    );

    // Lawyer ID from route
    this.getLawyerIdFromRoute();
  }


  // =========================================================
  // Get Lawyer ID From Route
  // =========================================================

  private getLawyerIdFromRoute(): void {

    const routeId =
      this.route.snapshot.paramMap.get('id');

    if (!routeId) {

      this.errorMessage =
        'لم يتم تحديد المحامي';

      return;
    }

    this.lawyerId = routeId;

    console.log(
      'Lawyer ID:',
      this.lawyerId
    );

    this.loadLawyer();
  }


  // =========================================================
  // Load Lawyer
  // =========================================================

  loadLawyer(): void {

    if (!this.lawyerId) {

      this.errorMessage =
        'لم يتم تحديد المحامي';

      return;
    }

    this.isLoading = true;

    this.errorMessage = '';

    this.lawyer = null;

    this.workingHours = [];

    this.qualifications = [];

    this.reviews = [];

    this.lawyerProfileService
      .getLawyerById(this.lawyerId)
      .subscribe({

        next: (
          response: LawyerProfileResponse
        ) => {

          console.log(
            'Lawyer Profile:',
            response
          );

          // Lawyer
          this.lawyer = response;

          // Working Hours
          this.workingHours =
            response.lawyerWorkingHoursResponse ?? [];

          // Qualifications
          this.qualifications =
            response.qualificationResp ?? [];

          // Reviews
          this.reviews =
            response.lawyerReviewResp ?? [];

          this.isLoading = false;

          this.cdr.detectChanges();
        },

        error: (error) => {

          console.error(
            'Error loading lawyer profile:',
            error
          );

          this.lawyer = null;

          this.workingHours = [];

          this.qualifications = [];

          this.reviews = [];

          this.errorMessage =
            'حدث خطأ أثناء تحميل بيانات المحامي';

          this.isLoading = false;

          this.cdr.detectChanges();
        }

      });
  }


  // =========================================================
  // Request Consultation
  // =========================================================

  goToRequestConsultation(): void {

    if (!this.lawyerId) {
      return;
    }

    this.router.navigate([
      '/client/request-consultation',
      this.lawyerId
    ]);
  }


  // =========================================================
  // Start Chat
  // =========================================================

  startChat(): void {

    if (!this.lawyer?.id) {

      console.error(
        'Lawyer ID not found'
      );

      return;
    }

    this.clientService
      .startConversation(this.lawyer.id)
      .subscribe({

        next: (response) => {

          if (
            !response.succeeded ||
            !response.data
          ) {

            console.error(
              'Failed to start conversation:',
              response.message
            );

            return;
          }

          this.router.navigate(
            ['/client/lawyer-chat'],
            {
              queryParams: {
                userId: response.data.userId
              }
            }
          );
        },

        error: (error) => {

          console.error(
            'Start conversation error:',
            error
          );

        }

      });
  }


  // =========================================================
  // Reviews
  // =========================================================

  isStarFilled(
    rate: number,
    star: number
  ): boolean {

    return star <= rate;
  }


  getStars(
    rate: number
  ): number[] {

    return Array(5)
      .fill(0)
      .map(
        (_, index) => index + 1
      );
  }


  // =========================================================
  // Set Review Rating
  // =========================================================

  setRating(
    rate: number
  ): void {

    this.review.rate = rate;

    this.reviewErrorMessage = '';
  }


  // =========================================================
  // Submit Review
  // =========================================================

  submitReview(
    form: NgForm
  ): void {

    if (form.invalid) {

      form.control.markAllAsTouched();

      return;
    }

    if (this.review.rate === 0) {

      this.reviewErrorMessage =
        'من فضلك اختر تقييمًا.';

      return;
    }

    if (!this.lawyerId) {

      this.reviewErrorMessage =
        'لم يتم تحديد المحامي.';

      return;
    }

    if (!this.clientId) {

      this.reviewErrorMessage =
        'لم يتم تحديد العميل.';

      return;
    }

    this.isSubmittingReview = true;

    this.reviewSuccessMessage = '';

    this.reviewErrorMessage = '';

    const request = {

      lawyerId: this.lawyerId,

      clientId: this.clientId,

      rating: this.review.rate,

      comment: this.review.body

    };

    this.lawyerProfileService
      .createReview(request)
      .subscribe({

        next: () => {

          this.isSubmittingReview = false;

          this.reviewSuccessMessage =
            'تم إرسال تقييمك بنجاح.';

          this.review = {
            rate: 0,
            body: ''
          };

          form.resetForm();

          // Reload profile and reviews
          this.loadLawyer();
        },

        error: (error) => {

          console.error(
            'Error creating review:',
            error
          );

          this.isSubmittingReview = false;

          this.reviewErrorMessage =
            error?.error?.message ??
            error?.error?.Message ??
            'حدث خطأ أثناء إرسال التقييم.';
        }

      });
  }


  // =========================================================
  // Specialization
  // =========================================================

  getSpecializationName(
    id: string
  ): string {

    if (!id) {

      return 'تخصص غير معروف';
    }

    const specialization =
      this.specializations.find(
        x =>
          x.id.toLowerCase() ===
          id.toLowerCase()
      );

    return (
      specialization?.name ??
      'تخصص غير معروف'
    );
  }


  // =========================================================
  // Day Name
  // =========================================================

  getDayName(
    dayOfWeek: number
  ): string {

    return (
      this.days.find(
        day =>
          day.id === dayOfWeek
      )?.name ?? ''
    );
  }


  // =========================================================
  // Get Working Hour
  // =========================================================

  getWorkingHour(
    dayOfWeek: number
  ): LawyerWorkingHour | undefined {

    return this.workingHours.find(
      hour =>
        hour.dayOfWeek === dayOfWeek
    );
  }


  // =========================================================
  // Check Working Day
  // =========================================================

  isWorkingDay(
    dayOfWeek: number
  ): boolean {

    const workingHour =
      this.getWorkingHour(dayOfWeek);

    return (
      workingHour?.isWorking ??
      false
    );
  }


  // =========================================================
  // Working Hours Text
  // =========================================================

  getWorkingHoursText(
    dayOfWeek: number
  ): string {

    const workingHour =
      this.getWorkingHour(dayOfWeek);

    if (
      !workingHour ||
      !workingHour.isWorking
    ) {

      return 'مغلق';
    }

    return `${this.formatTime(
      workingHour.startTime
    )} - ${this.formatTime(
      workingHour.endTime
    )}`;
  }


  // =========================================================
  // Format Time
  // =========================================================

  formatTime(
    time: string
  ): string {

    if (!time) {
      return '';
    }

    const [
      hourString,
      minuteString
    ] = time.split(':');

    const hour =
      Number(hourString);

    const minute =
      Number(minuteString);

    const period =
      hour >= 12
        ? 'م'
        : 'ص';

    let displayHour =
      hour % 12;

    if (displayHour === 0) {
      displayHour = 12;
    }

    return `${displayHour}:${minute
      .toString()
      .padStart(2, '0')} ${period}`;
  }


  // =========================================================
  // Experience
  // =========================================================

  getExperienceText(): string {

    if (!this.lawyer) {
      return '';
    }

    return `${this.lawyer.experienceYears} سنة خبرة`;
  }


  // =========================================================
  // Full Address
  // =========================================================

  getFullAddress(): string {

    if (!this.lawyer) {
      return '';
    }

    const address =
      this.lawyer.officeAddress ?? '';

    const government =
      this.lawyer.govern ?? '';

    if (
      address &&
      government
    ) {

      return `${address} - ${government}`;
    }

    return address || government;
  }


  // =========================================================
  // Call Lawyer
  // =========================================================

  callLawyer(): void {

    if (!this.lawyer?.phoneNumber) {
      return;
    }

    window.location.href =
      `tel:${this.lawyer.phoneNumber}`;
  }


  // =========================================================
  // Call Office
  // =========================================================

  callOffice(): void {

    if (!this.lawyer?.officePhone) {
      return;
    }

    window.location.href =
      `tel:${this.lawyer.officePhone}`;
  }


  // =========================================================
  // Email
  // =========================================================

  emailLawyer(): void {

    if (!this.lawyer?.email) {
      return;
    }

    window.location.href =
      `mailto:${this.lawyer.email}`;
  }


  // =========================================================
  // Retry
  // =========================================================

  retry(): void {

    if (!this.lawyerId) {
      return;
    }

    this.loadLawyer();
  }

}
