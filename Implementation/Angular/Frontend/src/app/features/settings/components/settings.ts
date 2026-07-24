
import { ChangeDetectorRef, Component, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule, NgForm } from '@angular/forms';
import { RouterModule } from '@angular/router';
import { SettingsModel, SettingsTab } from '../models/model';
import { SettingsService, UpdateLawyerPayload, SettingsApiResponse } from '../Services/SettingServices';
import { ClassPropertyMapping, compileNgModule } from '@angular/compiler';
import { JwtService } from '../../auth/services/Decode.service';
import { createLinkedSignal } from '@angular/core/primitives/signals';

@Component({
  selector: 'app-settings',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterModule],
  templateUrl: './settings.html',
  styleUrls: ['./settings.css']
})
export class SettingsComponent implements OnInit {

  private readonly jwtService =inject(JwtService);
   private  lawyerId  =this.jwtService.getUserId();
  private readonly cdr=inject(ChangeDetectorRef);
  // Sub-navigation tabs for the settings page
  tabs: SettingsTab[] = [
    { id: 'profile', label: 'الملف الشخصي', icon: 'bi-person' },
    { id: 'security', label: 'الأمان', icon: 'bi-shield-lock' },
    { id: 'notifications', label: 'الإشعارات', icon: 'bi-bell' },
    { id: 'details', label: 'التفاصيل', icon: 'bi-card-checklist' },
    { id: 'billing', label: 'الفوترة والاشتراك', icon: 'bi-credit-card' }
  ];

  activeTab = 'profile';

  // Profile photo
  photoUrl: string | null = null;
  photoFile: File | null = null;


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
  }

  specialties = ['مدني، تجاري', 'جنائي', 'أحوال شخصية', 'عمالي', 'إداري'];
  governorates = ['القاهرة', 'الجيزة', 'الإسكندرية', 'المنوفية', 'الشرقية'];

  isSaving = false;

  constructor(private settingsService: SettingsService) {}

  ngOnInit(): void {
    console.log(this.lawyerId)
    this.loadProfile();
  }

  selectTab(tabId: string): void {
    this.activeTab = tabId;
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
      this.photoUrl = reader.result as string;
    };
    reader.readAsDataURL(file);
  }

  removePhoto(): void {
    this.photoUrl = null;
    this.photoFile = null;
  }

  onCancel(): void {
    // Reset or navigate back — hook up to your routing/state as needed
  }

  onSave(form: NgForm): void {

    if (form.invalid) {
      form.control.markAllAsTouched();
      return;
    }

    this.isSaving = true;
    const payload = this.buildUpdatePayload();

    this.settingsService.updateProfile(this.lawyerId!, payload).subscribe({
      next: () => {
        console.log('Profile updated successfully');
        this.isSaving = false;
      },
      error: (error) => {
        this.isSaving = false;
        console.error('Failed to update profile', error);
      }
    });
  }

  private loadProfile(): void {
    this.settingsService.getProfile(this.lawyerId!).subscribe({

      next: (res: SettingsApiResponse) => {
        console.log('Profile loaded:', res);
        this.model.fullName = res.name;
        this.model.email = res.email;
        this.model.phone = res.phoneNumber;
        this.model.officeName = res.officeName ?? this.model.officeName;
        this.model.licenseNumber = res.barNumber ?? this.model.licenseNumber;
        this.model.yearsOfExperience = res.experienceYears != null ? res.experienceYears.toString() : this.model.yearsOfExperience;
        this.model.bio = res.baio ?? this.model.bio;
        this.cdr.detectChanges();
      },
      error: (error) => {
        console.error('Failed to load profile', error.errors.error);

      }
    });
  }

  private buildUpdatePayload(): UpdateLawyerPayload {
    return {

      id: this.lawyerId!,
      name: this.model.fullName,
      email: this.model.email,
      phoneNumber: this.model.phone,
      officeName: this.model.officeName,
      barNumber: this.model.licenseNumber,
      experienceYears: parseInt(this.model.yearsOfExperience.replace(/[^0-9]/g, ''), 10) || 0,
      baio: this.model.bio
    };
  }
}


