import { Component, inject, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';

import { JwtService } from '../../../auth/services/Decode.service';
import { ClientSettingsService } from '../../services/client-settings.service';
import { ClientProfile as ClientProfileModel } from '../../models/client-profile';
import { ToastService } from '../../../../shared/ui/toast/toast.service';

@Component({
  selector: 'app-client-profile',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './client-profile.html',
  styleUrls: ['./client-profile.css']
})
export class ClientProfile implements OnInit {
  private _toast = inject(ToastService);

  client: ClientProfileModel | null = null;
  loading = signal<boolean>(true);
  loadError = false;

  constructor(
    private readonly jwtService: JwtService,
    private readonly settingsService: ClientSettingsService
  ) {}

  ngOnInit(): void {
    const clientId = this.jwtService.getUserId();
    if (!clientId) {
      this.loading.set(false);
      this.loadError = true;
      return;
    }

      this.loading.set(true);
    this.settingsService.getProfile(clientId).subscribe({
      next: (res) => {
        this.client = res.data;
      this.loading.set(false);
      },
      error: (e) => {
      this.loading.set(false);
        this.loadError = true;
        this._toast.show("حدث خطأ","error")
      }
    });
  }


  get initials(): string {
    if (!this.client) {
      return '؟';
    }
    const parts = this.client.name.trim().split(/\s+/);
    if (parts.length >= 2) {
      return ((parts[0]?.[0] ?? '') + (parts[1]?.[0] ?? ''));
    }
    return parts[0]?.charAt(0) ?? '؟';
  }

  get details(): { label: string; value: string }[] {
    const c = this.client;
    if (!c) {
      return [];
    }
    return [
      { label: 'الاسم الكامل', value: c.name },
      { label: 'رقم الهاتف', value: c.phoneNumber || '-' },
      { label: 'البريد الإلكتروني', value: c.email || '-' },
      { label: 'تاريخ الميلاد', value: this.formatDate(c.dateOfBirth) },
      { label: 'الجنس', value: c.gender || '-' },
      { label: 'المهنة', value: c.occupation || '-' },
      { label: 'جهة العمل', value: c.employer || '-' },
      { label: 'الحالة الاجتماعية', value: c.maritalStatus || '-' },
      { label: 'طريقة التواصل المفضلة', value: c.preferredContact || '-' },
      { label: 'المدينة', value: c.city || '-' },
      { label: 'العنوان', value: c.address || '-' },
      { label: 'ملاحظات', value: c.notes || '-' }
    ];
  }

  formatDate(value: string | null): string {
    if (!value) {
      return '-';
    }
    const d = new Date(value);
    if (isNaN(d.getTime())) {
      return value;
    }
    return d.toLocaleDateString('ar-EG', {
      year: 'numeric',
      month: 'long',
      day: 'numeric'
    });
  }
}
