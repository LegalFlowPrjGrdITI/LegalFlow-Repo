// import { Component, OnInit } from '@angular/core';
// import { CommonModule } from '@angular/common';
// import { FormsModule, NgForm } from '@angular/forms';

// import { JwtService } from '../../../auth/services/Decode.service';
// import { ClientSettingsService } from '../../services/client-settings.service';

// interface SettingsTab {
//   id: string;
//   label: string;
//   icon: string;
// }

// import { signal } from '@angular/core';
// @Component({
//   selector: 'app-client-settings',
//   standalone: true,
//   imports: [CommonModule, FormsModule],
//   templateUrl: './client-settings.html',
//   styleUrls: ['./client-settings.css']
// })
// export class ClientSettings implements OnInit {

//   tabs: SettingsTab[] = [
//     { id: 'photo-card', label: 'الصورة الشخصية', icon: 'bi-person-circle' },
//     { id: 'info-card', label: 'البيانات الشخصية', icon: 'bi-person' },
//     { id: 'password-card', label: 'تغيير كلمة المرور', icon: 'bi-shield-lock' }
//   ];

//   activeTab = 'photo-card';

//   private clientId: string | null = null;
//   private originalEmail = '';

//   photoUrl: string | null = null;
//   photoFile: File | null = null;

//   emailConfirmed = true;

//   model =signal({
//     name: '',
//     email: '',
//     nationalId: '',
//     phone: '',
//     city: '',
//     address: '',
//     dateOfBirth: '',
//     gender: '',
//     occupation: '',
//     employer: '',
//     maritalStatus: '',
//     preferredContact: '',
//     notes: ''
//   });

//   passwordModel = {
//     currentPassword: '',
//     newPassword: '',
//     confirmPassword: ''
//   };

//   isSaving = false;
//   isChangingPassword = false;
//   infoMessage = '';
//   isError = false;

//   constructor(
//     private readonly jwtService: JwtService,
//     private readonly settingsService: ClientSettingsService
//   ) {}

//   ngOnInit(): void {
//     this.clientId = this.jwtService.getUserId();
//     if (this.clientId) {
//       this.loadProfile();
//     }
//   }

//   loadProfile(): void {
//     this.settingsService.getProfile(this.clientId!).subscribe({
//       next: (res) => {
//         const p = res.data;
//         this.originalEmail = p.email ?? '';
//         this.model().name = p.name;
//         this.model().email = p.email ?? '';
//         this.model().nationalId = p.nationalId;
//         this.model().phone = p.phoneNumber ?? '';
//         this.model().city = p.city ?? '';
//         this.model().address = p.address ?? '';
//         this.model().dateOfBirth = p.dateOfBirth ? this.toDateInputValue(p.dateOfBirth) : '';
//         this.model().gender = p.gender ?? '';
//         this.model().occupation = p.occupation ?? '';
//         this.model().employer = p.employer ?? '';
//         this.model().maritalStatus = p.maritalStatus ?? '';
//         this.model().preferredContact = p.preferredContact ?? '';
//         this.model().notes = p.notes ?? '';
//         this.photoUrl = p.imageUrl;
//         this.emailConfirmed = p.emailConfirmed;
//       },
//       error: () => {
//         this.showMessage('تعذر تحميل بيانات الملف الشخصي.', true);
//       }
//     });
//   }

//   private toDateInputValue(value: string): string {
//     const d = new Date(value);
//     if (isNaN(d.getTime())) {
//       return '';
//     }
//     const y = d.getFullYear();
//     const m = String(d.getMonth() + 1).padStart(2, '0');
//     const day = String(d.getDate()).padStart(2, '0');
//     return `${y}-${m}-${day}`;
//   }

//   onPhotoSelected(event: Event): void {
//     const input = event.target as HTMLInputElement;
//     const file = input.files && input.files[0];
//     if (!file) {
//       return;
//     }
//     this.photoFile = file;
//     const reader = new FileReader();
//     reader.onload = () => {
//       this.photoUrl = reader.result as string;
//     };
//     reader.readAsDataURL(file);
//   }

//   scrollToSection(sectionId: string): void {
//     document.getElementById(sectionId)?.scrollIntoView({
//       behavior: 'smooth',
//       block: 'start'
//     });
//   }

//   onSaveInfo(form: NgForm): void {
//     if (form.invalid) {
//       form.control.markAllAsTouched();
//       return;
//     }

//     this.isSaving = true;
//     this.infoMessage = '';
//     const emailChanged = this.originalEmail !== (this.model().email || '');

//     const finalizeSave = (imageUrl: string | null) => {
//       this.settingsService.updateProfile({
//         name: this.model.name,
//         email: this.model().email || null,
//         phone: this.model().phone || null,
//         address: this.model().address || null,
//         city: this.model().city || null,
//         dateOfBirth: this.model().dateOfBirth || null,
//         gender: this.model().gender || null,
//         occupation: this.model().occupation || null,
//         employer: this.model().employer || null,
//         maritalStatus: this.model().maritalStatus || null,
//         preferredContact: this.model().preferredContact || null,
//         notes: this.model().notes || null,
//         imageUrl
//       }).subscribe({
//         next: (res) => {
//           this.isSaving = false;
//           if (res.succeeded) {
//             this.originalEmail = this.model().email || '';
//             if (emailChanged) {
//               this.emailConfirmed = false;
//               this.showMessage('تم تحديث بياناتك بنجاح. تحقق من بريدك الإلكتروني الجديد لتأكيده.', false);
//             } else {
//               this.showMessage('تم حفظ التغييرات بنجاح.', false);
//             }
//           } else {
//             this.showMessage(res.message || 'حدث خطأ أثناء الحفظ.', true);
//           }
//         },
//         error: (err) => {
//           this.isSaving = false;
//           this.showMessage(err?.error?.message ?? 'حدث خطأ أثناء الحفظ.', true);
//         }
//       });
//     };

//     if (this.photoFile) {
//       this.settingsService.uploadProfileImage(this.photoFile).subscribe({
//         next: (res) => {
//           this.photoFile = null;
//           finalizeSave(res.data);
//         },
//         error: () => {
//           this.isSaving = false;
//           this.showMessage('فشل رفع الصورة الشخصية.', true);
//         }
//       });
//     } else {
//       const existingImageUrl =
//         this.photoUrl && !this.photoUrl.startsWith('data:')
//           ? this.photoUrl
//           : null;
//       finalizeSave(existingImageUrl);
//     }
//   }

//   onSavePassword(form: NgForm): void {
//     if (form.invalid) {
//       form.control.markAllAsTouched();
//       return;
//     }

//     if (this.passwordModel.newPassword !== this.passwordModel.confirmPassword) {
//       this.showMessage('كلمتا المرور غير متطابقتين.', true);
//       return;
//     }

//     this.isChangingPassword = true;
//     this.infoMessage = '';

//     this.settingsService.changePassword({
//       currentPassword: this.passwordModel.currentPassword,
//       newPassword: this.passwordModel.newPassword,
//       confirmPassword: this.passwordModel.confirmPassword
//     }).subscribe({
//       next: (res) => {
//         this.isChangingPassword = false;
//         if (res.succeeded) {
//           this.passwordModel = {
//             currentPassword: '',
//             newPassword: '',
//             confirmPassword: ''
//           };
//           this.showMessage('تم تغيير كلمة المرور بنجاح.', false);
//         } else {
//           this.showMessage(res.message || 'فشل تغيير كلمة المرور.', true);
//         }
//       },
//       error: (err) => {
//         this.isChangingPassword = false;
//         this.showMessage(err?.error?.message ?? 'فشل تغيير كلمة المرور.', true);
//       }
//     });
//   }

//   private showMessage(message: string, isError: boolean): void {
//     this.infoMessage = message;
//     this.isError = isError;
//   }
// }


import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule, NgForm } from '@angular/forms';

import { JwtService } from '../../../auth/services/Decode.service';
import { ClientSettingsService } from '../../services/client-settings.service';
import { AuthService } from '../../../auth/services/auth.service';
import { environment } from './../../../../environments/environment';
import { HttpClient } from '@angular/common/http';

interface SettingsTab {
  id: string;
  label: string;
  icon: string;
}

export interface ClientProfileModel {
  name: string;
  email: string;
  nationalId: string;
  phone: string;
  city: string;
  address: string;
  dateOfBirth: string;
  gender: string;
  occupation: string;
  employer: string;
  maritalStatus: string;
  preferredContact: string;
  notes: string;
}

@Component({
  selector: 'app-client-settings',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './client-settings.html',
  styleUrls: ['./client-settings.css']
})
export class ClientSettings implements OnInit {

  tabs: SettingsTab[] = [
    { id: 'photo-card', label: 'الصورة الشخصية', icon: 'bi-person-circle' },
    { id: 'info-card', label: 'البيانات الشخصية', icon: 'bi-person' },
    { id: 'password-card', label: 'تغيير كلمة المرور', icon: 'bi-shield-lock' }
  ];

  activeTab = 'photo-card';

  private clientId: string | null = null;
  private originalEmail = '';

  photoUrl =signal<string |null>(null);
  photoFile: File | null = null;

  emailConfirmed = true;

  model = signal<ClientProfileModel>({
    name: '',
    email: '',
    nationalId: '',
    phone: '',
    city: '',
    address: '',
    dateOfBirth: '',
    gender: '',
    occupation: '',
    employer: '',
    maritalStatus: '',
    preferredContact: '',
    notes: ''
  });

  passwordModel = {
    currentPassword: '',
    newPassword: '',
    confirmPassword: ''
  };

  isSaving = signal<boolean>(false);
  isChangingPassword =signal<boolean>(false);
  isUpgrading = signal<boolean>(false);
  isTempClient = false;
  infoMessage = '';
  isError = false;

  constructor(
    private readonly jwtService: JwtService,
    private readonly settingsService: ClientSettingsService,
    private readonly authService: AuthService,
    private readonly http: HttpClient
  ) {}

  ngOnInit(): void {
    this.clientId = this.jwtService.getUserId();
    this.isTempClient = this.jwtService.getRole()?.toLowerCase() === 'tempclient';
    if (this.isTempClient) {
      this.tabs.push({ id: 'upgrade-card', label: 'ترقية الحساب', icon: 'bi-arrow-up-circle' });
    }
    if (this.clientId) {
      this.loadProfile();
    }
  }

  loadProfile(): void {
    this.settingsService.getProfile(this.clientId!).subscribe({
      next: (res) => {
        const p = res.data;
        this.originalEmail = p.email ?? '';

        this.model.set({
          name: p.name ?? '',
          email: p.email ?? '',
          nationalId: p.nationalId ?? '',
          phone: p.phoneNumber ?? '',
          city: p.city ?? '',
          address: p.address ?? '',
          dateOfBirth: p.dateOfBirth ? this.toDateInputValue(p.dateOfBirth) : '',
          gender: p.gender ?? '',
          occupation: p.occupation ?? '',
          employer: p.employer ?? '',
          maritalStatus: p.maritalStatus ?? '',
          preferredContact: p.preferredContact ?? '',
          notes: p.notes ?? ''
        });

        this.photoUrl.set(p.imageUrl);
        this.emailConfirmed = p.emailConfirmed;
      },
      error: () => {
        this.showMessage('تعذر تحميل بيانات الملف الشخصي.', true);
      }
    });
  }

  updateModelField<K extends keyof ClientProfileModel>(field: K, value: ClientProfileModel[K]): void {
    this.model.update(current => ({
      ...current,
      [field]: value
    }));
  }

  private toDateInputValue(value: string): string {
    const d = new Date(value);
    if (isNaN(d.getTime())) {
      return '';
    }
    const y = d.getFullYear();
    const m = String(d.getMonth() + 1).padStart(2, '0');
    const day = String(d.getDate()).padStart(2, '0');
    return `${y}-${m}-${day}`;
  }

  onPhotoSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    const file = input.files && input.files[0];
    if (!file) {
      return;
    }
    this.photoFile = file;
    const reader = new FileReader();
    reader.onload = () => {
      this.photoUrl.set( reader.result as string) ;
    };
    reader.readAsDataURL(file);
  }

  scrollToSection(sectionId: string): void {
    this.activeTab = sectionId;
    document.getElementById(sectionId)?.scrollIntoView({
      behavior: 'smooth',
      block: 'start'
    });
  }

  onSaveInfo(form: NgForm): void {
    if (form.invalid) {
      form.control.markAllAsTouched();
      return;
    }

    this.isSaving.set(true);
    this.infoMessage = '';

    const currentData = this.model();
    const emailChanged = this.originalEmail !== (currentData.email || '');

    const finalizeSave = (imageUrl: string | null) => {
      this.settingsService.updateProfile({
        name: currentData.name,
        nationalId: currentData.nationalId || null,
        email: currentData.email || null,
        phone: currentData.phone || null,
        address: currentData.address || null,
        city: currentData.city || null,
        dateOfBirth: currentData.dateOfBirth || null,
        gender: currentData.gender || null,
        occupation: currentData.occupation || null,
        employer: currentData.employer || null,
        maritalStatus: currentData.maritalStatus || null,
        preferredContact: currentData.preferredContact || null,
        notes: currentData.notes || null,
        imageUrl
      }).subscribe({
        next: (res) => {
          this.isSaving.set(false);
          if (res.succeeded) {
            this.originalEmail = currentData.email || '';
            if (emailChanged) {
              this.emailConfirmed = false;
              this.showMessage('تم تحديث بياناتك بنجاح. تحقق من بريدك الإلكتروني الجديد لتأكيده.', false);
            } else {
              this.showMessage('تم حفظ التغييرات بنجاح.', false);
            }
          } else {
            this.showMessage(res.message || 'حدث خطأ أثناء الحفظ.', true);
          }
        },
        error: (err) => {
             this.isSaving.set(false);          this.showMessage(err?.error?.message ?? 'حدث خطأ أثناء الحفظ.', true);
        }
      });
    };

    if (this.photoFile) {
      this.settingsService.uploadProfileImage(this.photoFile).subscribe({
        next: (res) => {
          this.photoFile = null;
          finalizeSave(res.data);
        },
        error: () => {
              this.isSaving.set(false);          this.showMessage('فشل رفع الصورة الشخصية.', true);
        }
      });
    } else {
      const photoUrlcheck = this.photoUrl()??"";
      const existingImageUrl =
        this.photoUrl() && !photoUrlcheck.startsWith('data:')
          ? this.photoUrl()
          : null;
      finalizeSave(existingImageUrl);
    }
  }

  onSavePassword(form: NgForm): void {
    if (form.invalid) {
      form.control.markAllAsTouched();
      return;
    }

    if (this.passwordModel.newPassword !== this.passwordModel.confirmPassword) {
      this.showMessage('كلمتا المرور غير متطابقتين.', true);
      return;
    }

    this.isChangingPassword.set(true);
    this.infoMessage = '';

    this.settingsService.changePassword({
      currentPassword: this.passwordModel.currentPassword,
      newPassword: this.passwordModel.newPassword,
      confirmPassword: this.passwordModel.confirmPassword
    }).subscribe({
      next: (res) => {
          this.isChangingPassword.set(false);
        if (res.succeeded) {
          this.passwordModel = {
            currentPassword: '',
            newPassword: '',
            confirmPassword: ''
          };
          this.showMessage('تم تغيير كلمة المرور بنجاح.', false);
        } else {
          this.showMessage(res.message || 'فشل تغيير كلمة المرور.', true);
        }
      },
      error: (err) => {
        this.isChangingPassword.set(false);
        this.showMessage(err?.error?.message ?? 'فشل تغيير كلمة المرور.', true);
      }
    });
  }

  private showMessage(message: string, isError: boolean): void {
    this.infoMessage = message;
    this.isError = isError;
  }

  upgradeToClient(): void {
    this.isUpgrading.set(true);
    this.infoMessage = '';

    this.http.post(`${environment.BACK_API_URL}Authentication/upgrade-to-client`, {}).subscribe({
      next: () => {
        this.authService.refresh().subscribe({
          next: () => {
            this.isUpgrading.set(false);
            this.isTempClient = false;
            this.showMessage('تم ترقية الحساب بنجاح. يمكنك الآن الاستفادة من جميع المميزات.', false);
            setTimeout(() => window.location.reload(), 1500);
          },
          error: () => {
            this.isUpgrading.set(false);
            this.isTempClient = false;
            this.showMessage('تم الترقية بنجاح. يرجى إعادة تسجيل الدخول.', false);
            setTimeout(() => window.location.reload(), 1500);
          }
        });
      },
      error: (err) => {
        this.isUpgrading.set(false);
        this.showMessage(err?.error?.message ?? 'حدث خطأ أثناء الترقية.', true);
      }
    });
  }
}