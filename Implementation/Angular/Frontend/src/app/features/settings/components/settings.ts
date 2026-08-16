import {
  ChangeDetectorRef,
  Component,
  HostListener,
  OnInit,
  inject
} from '@angular/core';

import { CommonModule } from '@angular/common';
import { FormsModule, NgForm } from '@angular/forms';
import { RouterModule } from '@angular/router';

import {
  SettingsModel,
  SettingsTab
} from '../models/model';

import {
  SettingsService,
  UpdateLawyerPayload,
  SettingsApiResponse
} from '../Services/SettingServices';

import { JwtService } from '../../auth/services/Decode.service';

@Component({
  selector: 'app-settings',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    RouterModule
  ],
  templateUrl: './settings.html',
  styleUrls: ['./settings.css']
})
export class SettingsComponent implements OnInit {

  // =========================================================
  // Services
  // =========================================================

  private readonly jwtService = inject(JwtService);

  private readonly cdr =
    inject(ChangeDetectorRef);

  private readonly settingsService =
    inject(SettingsService);


  // =========================================================
  // Lawyer
  // =========================================================

  private lawyerId =
    this.jwtService.getUserId();


  // =========================================================
  // Tabs
  // =========================================================

  tabs: SettingsTab[] = [

    {
      id: 'basic-info-card',
      label: 'الملف الشخصي',
      icon: 'bi-person'
    },

    {
      id: 'office-info-card',
      label: 'المكتب',
      icon: 'bi-shield-lock'
    },

    {
      id: 'specializations-card',
      label: 'التخصصات',
      icon: 'bi-bell'
    },

    {
      id: 'schedule-card',
      label: 'المواعيد',
      icon: 'bi-card-checklist'
    },

    {
      id: 'qualification-card',
      label: 'المؤهلات العلمية',
      icon: 'bi-award'
    }

  ];

  activeTab =
    'basic-info-card';


  // =========================================================
  // Profile Photo
  // =========================================================

  photoUrl: string | null = null;

  photoFile: File | null = null;

  isUploadingPhoto = false;

  photoUploadError = '';

  readonly defaultPhotoUrl =
    'images/default-profile.jfif';


  // =========================================================
  // Basic Information
  // =========================================================

  model: SettingsModel = {

    fullName: '',

    email: '',

    phone: '',

    licenseNumber: '',

    specialty: '',

    yearsOfExperience: '',

    governorate: '',

    bio: '',

    officeName: '',

    address: '',

    officePhone: ''

  };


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
  // Working Hours
  // =========================================================

  workingDays = [

    {
      dayOfWeek: 6,
      isWorking: false,
      startTime: '09:00',
      endTime: '17:00'
    },

    {
      dayOfWeek: 0,
      isWorking: true,
      startTime: '09:00',
      endTime: '17:00'
    },

    {
      dayOfWeek: 1,
      isWorking: true,
      startTime: '09:00',
      endTime: '17:00'
    },

    {
      dayOfWeek: 2,
      isWorking: true,
      startTime: '09:00',
      endTime: '17:00'
    },

    {
      dayOfWeek: 3,
      isWorking: true,
      startTime: '09:00',
      endTime: '17:00'
    },

    {
      dayOfWeek: 4,
      isWorking: true,
      startTime: '09:00',
      endTime: '17:00'
    },

    {
      dayOfWeek: 5,
      isWorking: false,
      startTime: '09:00',
      endTime: '17:00'
    }

  ];


  workingHours: {

    dayOfWeek: number;

    startTime: string;

    endTime: string;

    isWorking: boolean;

  }[] = [];


  // =========================================================
  // Specialization Selection
  // =========================================================

  selectedSpecializationIds: string[] = [];


  // =========================================================
  // Qualifications
  // =========================================================

  qualifications = [

    {
      name: '',
      location: ''
    }

  ];


  // =========================================================
  // Other
  // =========================================================

  specialties = [
    'مدني، تجاري',
    'جنائي',
    'أحوال شخصية',
    'عمالي',
    'إداري'
  ];

  governorates = [
    'القاهرة',
    'الجيزة',
    'الإسكندرية',
    'المنوفية',
    'الشرقية'
  ];

  isSaving = false;


  // =========================================================
  // Init
  // =========================================================

  ngOnInit(): void {

    this.loadProfile();

  }


  // =========================================================
  // Tabs
  // =========================================================

  selectTab(
    tabId: string
  ): void {

    this.activeTab = tabId;

  }


  scrollToSection(
    sectionId: string
  ): void {

    const element =
      document.getElementById(sectionId);

    if (!element) {
      return;
    }

    element.scrollIntoView({
      behavior: 'smooth',
      block: 'start'
    });

  }


  // =========================================================
  // PROFILE IMAGE UPLOAD
  // =========================================================

  onPhotoSelected(
    event: Event
  ): void {

    const input =
      event.target as HTMLInputElement;

    const file =
      input.files?.[0];

    if (!file) {
      return;
    }


    // Clear previous error
    this.photoUploadError = '';


    // Validate file type
    if (!file.type.startsWith('image/')) {

      this.photoUploadError =
        'من فضلك اختر ملف صورة صالح.';

      input.value = '';

      return;
    }


    // Optional size validation
    // 5 MB maximum
    const maxSize =
      5 * 1024 * 1024;

    if (file.size > maxSize) {

      this.photoUploadError =
        'حجم الصورة يجب ألا يتجاوز 5 ميجابايت.';

      input.value = '';

      return;
    }


    // Store selected file
    this.photoFile = file;


    // Show local preview immediately
    const reader =
      new FileReader();

    reader.onload = () => {

      this.photoUrl =
        reader.result as string;

      this.cdr.detectChanges();

    };

    reader.readAsDataURL(file);


    // Upload immediately
    this.uploadProfileImage(file);


    // Allow selecting the same file again
    input.value = '';
  }


  // =========================================================
  // Upload Profile Image
  // =========================================================

  private uploadProfileImage(
    file: File
  ): void {

    this.isUploadingPhoto = true;

    this.photoUploadError = '';


    this.settingsService
      .uploadProfileImage(file)
      .subscribe({

        next: (response) => {

          console.log(
            'Profile image uploaded successfully:',
            response
          );


          /*
           * Backend returns:
           *
           * Response<string>
           *
           * data = Cloudinary image URL
           */

          if (
            response?.succeeded &&
            response.data
          ) {

            this.photoUrl =
              response.data;

            this.photoFile =
              null;

          }
          else {

            this.photoUploadError =
              'تم رفع الصورة ولكن لم يتم استلام رابط الصورة.';

          }


          this.isUploadingPhoto = false;

          this.cdr.detectChanges();

        },

        error: (error) => {

          console.error(
            'Failed to upload profile image:',
            error
          );


          this.photoUploadError =
            'حدث خطأ أثناء رفع الصورة.';

          this.isUploadingPhoto = false;

          this.photoFile = null;


          // Restore default image
          this.photoUrl =
            this.defaultPhotoUrl;


          this.cdr.detectChanges();

        }

      });

  }


  // =========================================================
  // Remove Photo From UI
  // =========================================================

  removePhoto(): void {

    /*
     * This only resets the UI.
     *
     * We are NOT deleting the Cloudinary image here
     * because the current task is upload only.
     */

    this.photoUrl =
      this.defaultPhotoUrl;

    this.photoFile =
      null;

    this.photoUploadError =
      '';

  }


  // =========================================================
  // Specializations
  // =========================================================

  onSpecializationChange(
    id: string,
    event: Event
  ): void {

    const checked =
      (event.target as HTMLInputElement)
        .checked;


    if (checked) {

      if (
        !this.selectedSpecializationIds
          .includes(id)
      ) {

        this.selectedSpecializationIds
          .push(id);

      }

    }
    else {

      this.selectedSpecializationIds =
        this.selectedSpecializationIds
          .filter(
            x => x !== id
          );

    }

  }


  // =========================================================
  // Save
  // =========================================================

  onSave(
    form: NgForm
  ): void {

    if (
      this.qualifications.length === 0
    ) {

      alert(
        'Please add at least one qualification.'
      );

      return;

    }


    const isValid =
      this.qualifications.every(
        q =>
          q.name.trim() !== '' &&
          q.location.trim() !== ''
      );


    if (!isValid) {

      alert(
        'Please complete all qualification fields.'
      );

      return;

    }


    if (
      this.qualifications.some(
        q => !q.name.trim()
      )
    ) {

      alert(
        'Each qualification must have a name.'
      );

      return;

    }


    if (form.invalid) {

      form.control.markAllAsTouched();

      return;

    }


    this.isSaving = true;


    const payload =
      this.buildUpdatePayload();


    this.settingsService
      .updateProfile(
        this.lawyerId!,
        payload
      )
      .subscribe({

        next: () => {

          console.log(
            'Profile updated successfully'
          );

          this.isSaving = false;

        },

        error: (error) => {

          this.isSaving = false;

          console.error(
            'Failed to update profile',
            error
          );

        }

      });

  }


  // =========================================================
  // Load Profile
  // =========================================================

  private loadProfile(): void {

    if (!this.lawyerId) {

      console.error(
        'Lawyer ID is not available.'
      );

      return;

    }


    this.settingsService
      .getProfile(this.lawyerId)
      .subscribe({

        next: (
          res: SettingsApiResponse
        ) => {

          console.log(
            'Profile loaded:',
            res
          );


          // =================================================
          // Profile Image
          // =================================================
          //
          // Important:
          // API may return:
          // - valid Cloudinary URL
          // - empty string
          // - null
          // - undefined
          //
          // Empty string must NOT be assigned to photoUrl,
          // otherwise *ngIf="photoUrl" hides the image.
          // =================================================

          const serverImageUrl =
            typeof res.imageUrl === 'string'
              ? res.imageUrl.trim()
              : '';

          this.photoUrl =
            serverImageUrl.length > 0
              ? serverImageUrl
              : this.defaultPhotoUrl;


          // =================================================
          // Basic Information
          // =================================================

          this.model.fullName =
            res.name;

          this.model.email =
            res.email;

          this.model.phone =
            res.phoneNumber;

          this.model.licenseNumber =
            res.barNumber ??
            this.model.licenseNumber;

          this.model.yearsOfExperience =
            res.experienceYears != null
              ? res.experienceYears.toString()
              : this.model.yearsOfExperience;

          this.model.bio =
            res.baio ??
            this.model.bio;

          this.model.officeName =
            res.officeName ??
            this.model.officeName;

          this.model.governorate =
            res.govern ??
            '';

          this.model.address =
            res.officeAddress ??
            '';

          this.model.officePhone =
            res.officePhone ??
            '';


          // =================================================
          // Specializations
          // =================================================

          this.selectedSpecializationIds =
            res.specialties ?? [];


          // =================================================
          // Working Hours
          // =================================================

          this.workingHours =
            res.lawyerWorkingHoursResponse?.length
              ? res.lawyerWorkingHoursResponse
              : this.workingDays;


          // =================================================
          // Qualifications
          // =================================================

          this.qualifications =
            res.qualificationResp?.length
              ? res.qualificationResp
              : [
                  {
                    name: '',
                    location: ''
                  }
                ];


          this.cdr.detectChanges();

        },

        error: (error) => {

          console.error(
            'Failed to load profile',
            error
          );

          // Keep a valid image in UI if loading profile fails
          if (!this.photoUrl) {
            this.photoUrl =
              this.defaultPhotoUrl;
          }

          this.cdr.detectChanges();

        }

      });

  }


  // =========================================================
  // Build Update Payload
  // =========================================================

  private buildUpdatePayload(): UpdateLawyerPayload {

    return {

      id: this.lawyerId!,

      name:
        this.model.fullName,

      /*
       * Image is uploaded separately.
       *
       * Do not send base64/local preview here.
       *
       * If the current image is the default image,
       * do not send it as the real profile image.
       */

      imageUrl:
        this.photoUrl &&
        !this.photoUrl.startsWith('data:') &&
        this.photoUrl !== this.defaultPhotoUrl
          ? this.photoUrl
          : undefined,

      email:
        this.model.email,

      phoneNumber:
        this.model.phone,

      barNumber:
        this.model.licenseNumber,

      experienceYears:
        parseInt(
          this.model.yearsOfExperience
            .replace(/[^0-9]/g, ''),
          10
        ) || 0,

      baio:
        this.model.bio,

      officeName:
        this.model.officeName,

      officePhone:
        this.model.officePhone,

      officeAddress:
        this.model.address,

      govern:
        this.model.governorate,

      specialties:
        this.selectedSpecializationIds,

      workingHours:
        this.workingHours,

      qualification:
        this.qualifications.map(
          q => ({
            name: q.name,
            location: q.location
          })
        )

    };

  }


  // =========================================================
  // Day Name
  // =========================================================

  getDayName(
    dayOfWeek: number
  ): string {

    const days = [

      'الأحد',
      'الاثنين',
      'الثلاثاء',
      'الأربعاء',
      'الخميس',
      'الجمعة',
      'السبت'

    ];

    return days[dayOfWeek];

  }


  // =========================================================
  // Scroll Listener
  // =========================================================

  @HostListener(
    'window:scroll',
    []
  )
  onWindowScroll(): void {

    for (
      const tab of this.tabs
    ) {

      const section =
        document.getElementById(
          tab.id
        );

      if (!section) {
        continue;
      }


      const rect =
        section.getBoundingClientRect();


      if (
        rect.top <= 150 &&
        rect.bottom >= 150
      ) {

        this.activeTab =
          tab.id;

        break;

      }

    }

  }


  // =========================================================
  // Qualifications
  // =========================================================

  addQualification(): void {

    this.qualifications.push({

      name: '',

      location: ''

    });

  }


  removeQualification(
    index: number
  ): void {

    this.qualifications.splice(
      index,
      1
    );

  }


  // =========================================================
  // Cancel
  // =========================================================

  onCancel(): void {

    // Reset or navigate back
    // according to your application flow.

  }

}