import { Component, inject, ChangeDetectorRef, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ModalComponent } from '../../../../../shared/ui/modal/modal';
import { ConfirmDialog } from '../../../../../shared/components/confirm-dialog/confirm-dialog';
import { SubLawyerService } from '../../services/sub-lawyer.service';
import { SubLawyer, SubLawyerPayload, UserStatus } from '../../models/sub-lawyer.model';
import { HttpClient } from '@angular/common/http';
import { CurrentUserService } from '../../../../auth/services/current-user.service';
import { environment } from '../../../../../environments/environment';

@Component({
  selector: 'app-sub-lawyers-management',
  standalone: true,
  imports: [CommonModule, FormsModule, ModalComponent, ConfirmDialog],
  templateUrl: './sub-lawyers-management.html',
  styleUrl: './sub-lawyers-management.css',
})
export class SubLawyersManagement implements OnInit {
  ngOnInit(): void {
    this.loadSubLawyers();
  }
  private readonly service = inject(SubLawyerService);
  private readonly cdr = inject(ChangeDetectorRef);
  private readonly http = inject(HttpClient);
  private readonly currentUser = inject(CurrentUserService);
  readonly UserStatus = UserStatus;

  subLawyers: SubLawyer[] = [];
  allSubLawyers: SubLawyer[] = [];

  search = '';
  selectedStatus: UserStatus | null = null;

  pageNumber = 1;
  pageSize = 10;
  totalPages = 1;
  totalCount = 0;

  loading = false;
  saving = false;

  modalOpen = false;
  isEdit = false;

  confirmVisible = false;
  targetToDelete: SubLawyer | null = null;

  tempPassword = '';
  tempPasswordModalOpen = false;
  passwordCopied = false;
  passwordModalIsReset = false;

  form = this.emptyForm();
  formError = '';
  submitted = false;

  onSearch(): void {
    this.pageNumber = 1;
    this.loadSubLawyers();
  }

  selectStatus(status: UserStatus | null): void {
    this.selectedStatus = status;
    this.pageNumber = 1;
    this.loadSubLawyers();
  }

  loadSubLawyers(): void {
    this.loading = true;

    this.service
      .getAll(this.pageNumber, this.pageSize, this.search, this.selectedStatus)
      .subscribe({
        next: (response) => {
          if (response.succeeded && response.data) {
            this.subLawyers = response.data.data ?? [];
            this.totalPages = response.data.totalPages ?? 1;
            this.totalCount = response.data.totalCount ?? 0;
          } else {
            this.subLawyers = [];
            this.totalPages = 1;
            this.totalCount = 0;
          }
          this.loading = false;
          this.cdr.detectChanges();
        },
        error: () => {
          this.subLawyers = [];
          this.totalPages = 1;
          this.totalCount = 0;
          this.loading = false;
          this.cdr.detectChanges();
        },
      });

    this.service.getAll(1, 100, this.search, null, null).subscribe({
      next: (response) => {
        if (response.succeeded && response.data) {
          this.allSubLawyers = response.data.data ?? [];
        } else {
          this.allSubLawyers = [];
        }
        this.cdr.detectChanges();
      },
      error: () => {
        this.allSubLawyers = [];
      },
    });
  }
  openAdd(): void {
    this.isEdit = false;
    this.form = this.emptyForm();
    this.formError = '';
    this.submitted = false;
    this.passwordModalIsReset = false;
    this.modalOpen = true;

    const myId = this.currentUser.id;
    if (myId) {
      this.http.get<any>(`${environment.BACK_API_URL}Lawyer/GetById/${myId}`).subscribe({
        next: (me) => {
          this.form.officeName = me?.officeName ?? '';
          this.form.officePhone = me?.officePhone ?? '';
          this.form.officeAddress = me?.officeAddress ?? '';
          this.form.government = me?.government ?? '';
          this.cdr.detectChanges();
        },
        error: (err) => {
          console.log(err);
        },
      });
    }
  }

  openEdit(subLawyer: SubLawyer): void {
    this.isEdit = true;
    this.form = this.emptyForm();
    this.formError = '';
    this.submitted = false;
    this.passwordModalIsReset = false;
    this.form.id = subLawyer.id;
    this.form.name = subLawyer.name;
    this.form.email = subLawyer.email ?? '';
    this.form.phoneNumber = subLawyer.phoneNumber ?? '';
    this.form.officeName = subLawyer.officeName ?? '';
    this.form.officePhone = subLawyer.officePhone ?? '';
    this.form.officeAddress = subLawyer.officeAddress ?? '';
    this.form.government = subLawyer.government ?? '';
    this.form.barNumber = subLawyer.barNumber ?? '';
    this.form.rate = subLawyer.rate ?? 0;
    this.form.experienceYears = subLawyer.experienceYears ?? 0;
    this.form.bio = subLawyer.bio ?? '';
    this.form.availability = subLawyer.availability;

    this.modalOpen = true;
  }

  closeModal(): void {
    this.modalOpen = false;
    this.formError = '';
    this.submitted = false;
  }

  submit(): void {
    this.submitted = true;
    this.formError = '';

    if (!this.validateForm()) {
      return;
    }

    const payload = this.toPayload();

    if (this.isEdit) {
      this.saving = true;
      this.service.edit(this.form.id, payload).subscribe({
        next: (response) => {
          this.saving = false;
          if (response.succeeded) {
            const resetMeta = response.meta as { temporaryPassword?: string } | null;
            const tempPassword = resetMeta?.temporaryPassword ?? '';
            this.closeModal();
            this.loadSubLawyers();
            if (tempPassword) {
              this.tempPassword = tempPassword;
              this.passwordCopied = false;
              this.passwordModalIsReset = true;
              this.tempPasswordModalOpen = true;
            }
          } else {
            this.formError = response.message ?? 'تعذر حفظ البيانات';
            this.cdr.detectChanges();
          }
        },
        error: (err) => {
          this.saving = false;
          this.formError = err?.error?.message ?? 'تعذر حفظ البيانات';
          this.cdr.detectChanges();
        },
      });
    } else {
      this.saving = true;
      this.service.add(payload).subscribe({
        next: (response) => {
          this.saving = false;
          if (response.succeeded && response.data) {
            this.tempPassword = response.data.temporaryPassword ?? '';
            this.closeModal();
            this.loadSubLawyers();
            if (this.tempPassword) {
              this.passwordCopied = false;
              this.passwordModalIsReset = false;
              this.tempPasswordModalOpen = true;
            }
          } else {
            this.formError = response.message ?? 'تعذر إضافة المحامي الفرعي';
            this.cdr.detectChanges();
          }
        },
        error: (err) => {
          this.saving = false;
          this.formError = err?.error?.message ?? 'تعذر إضافة المحامي الفرعي';
          this.cdr.detectChanges();
        },
      });
    }
  }

  askDelete(subLawyer: SubLawyer): void {
    this.targetToDelete = subLawyer;
    this.confirmVisible = true;
  }

  cancelDelete(): void {
    this.confirmVisible = false;
    this.targetToDelete = null;
  }

  confirmDelete(): void {
    if (!this.targetToDelete) {
      this.cancelDelete();
      return;
    }

    const target = this.targetToDelete;
    this.cancelDelete();

    this.service.delete(target.id).subscribe({
      next: (response) => {
        if (response.succeeded) {
          this.loadSubLawyers();
        } else {
          console.error('Failed to delete sub-lawyer', response.message);
        }
      },
      error: (error) => {
        console.error('Failed to delete sub-lawyer', error);
      },
    });
  }

  closePasswordModal(): void {
    this.tempPasswordModalOpen = false;
    this.tempPassword = '';
    this.passwordCopied = false;
    this.passwordModalIsReset = false;
  }

  async copyPassword(): Promise<void> {
    if (!this.tempPassword) {
      return;
    }

    try {
      await navigator.clipboard.writeText(this.tempPassword);
      this.passwordCopied = true;
    } catch {
      this.passwordCopied = false;
    }
  }

  changePage(page: number): void {
    if (page < 1 || page > this.totalPages) {
      return;
    }
    this.pageNumber = page;
    this.loadSubLawyers();
  }

  get pages(): number[] {
    return Array.from({ length: this.totalPages }, (_, index) => index + 1);
  }

  get totalCountStat(): number {
    return this.allSubLawyers.length;
  }

  get activeCount(): number {
    return this.allSubLawyers.filter((x) => x.status === UserStatus.Active).length;
  }

  get suspendedCount(): number {
    return this.allSubLawyers.filter((x) => x.status === UserStatus.Suspended).length;
  }

  get availableCount(): number {
    return this.allSubLawyers.filter((x) => x.availability).length;
  }

  get starIndexes(): number[] {
    return [1, 2, 3, 4, 5];
  }

  starFilled(rate: number, index: number): boolean {
    return index <= Math.round(rate ?? 0);
  }

  getAvailabilityLabel(availability: boolean): string {
    return availability ? 'متاح' : 'غير متاح';
  }

  getAvailabilityClass(availability: boolean): string {
    return availability ? 'avail-yes' : 'avail-no';
  }

  changeStatus(subLawyer: SubLawyer, status: UserStatus): void {
    if (subLawyer.status === status) {
      return;
    }

    this.service.changeStatus(subLawyer.id, status).subscribe({
      next: (response) => {
        if (response.succeeded) {
          subLawyer.status = status;
          this.loadSubLawyers();
        } else {
          console.error('Failed to change sub-lawyer status', response.message);
        }
      },
      error: (error) => {
        console.error('Failed to change sub-lawyer status', error);
      },
    });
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

  setAvailability(availability: boolean): void {
    this.form.availability = availability;
  }

  private emptyForm(): {
    id: string;
    name: string;
    email: string;
    phoneNumber: string;
    officeName: string;
    officePhone: string;
    officeAddress: string;
    government: string;
    barNumber: string;
    rate: number;
    experienceYears: number;
    bio: string;
    availability: boolean;
    resetPassword: boolean;
  } {
    return {
      id: '',
      name: '',
      email: '',
      phoneNumber: '',
      officeName: '',
      officePhone: '',
      officeAddress: '',
      government: '',
      barNumber: '',
      rate: 0,
      experienceYears: 0,
      bio: '',
      availability: true,
      resetPassword: false,
    };
  }

  private validateForm(): boolean {
    if (!this.form.name?.trim()) {
      this.formError = 'الاسم مطلوب';
      return false;
    }
    if (this.form.name.trim().length > 100) {
      this.formError = 'الاسم يجب ألا يتجاوز 100 حرف';
      return false;
    }
    if (!this.form.email?.trim()) {
      this.formError = 'البريد الإلكتروني مطلوب';
      return false;
    }
    if (!this.isValidEmail(this.form.email.trim())) {
      this.formError = 'البريد الإلكتروني غير صالح';
      return false;
    }
    if (!this.form.barNumber?.trim()) {
      this.formError = 'رقم القيد مطلوب';
      return false;
    }
    if (this.form.experienceYears < 0) {
      this.formError = 'سنوات الخبرة يجب أن تكون صفر أو أكثر';
      return false;
    }
    if (this.form.rate < 0) {
      this.formError = 'التقييم يجب أن يكون صفر أو أكثر';
      return false;
    }
    if (this.form.rate > 5) {
      this.formError = 'التقييم يجب ألا يتجاوز 5';
      return false;
    }
    return true;
  }

  private isValidEmail(email: string): boolean {
    return /^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(email);
  }

  private toPayload(): SubLawyerPayload {
    return {
      name: this.form.name.trim(),
      email: this.form.email.trim(),
      phoneNumber: this.form.phoneNumber?.trim() || null,
      officeName: this.form.officeName?.trim() || null,
      officePhone: this.form.officePhone?.trim() || null,
      officeAddress: this.form.officeAddress?.trim() || null,
      government: this.form.government?.trim() || null,
      barNumber: this.form.barNumber.trim(),
      rate: this.form.rate ?? 0,
      experienceYears: this.form.experienceYears ?? 0,
      bio: this.form.bio?.trim() || null,
      availability: this.form.availability,
      resetPassword: this.form.resetPassword,
    };
  }
}
