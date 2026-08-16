import { CommonModule } from '@angular/common';
import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';

import { ConfirmDialog } from '../../../../shared/components/confirm-dialog/confirm-dialog';
import { AdminUserDetails } from '../../models/admin-user.model';
import { AdminService } from '../../services/admin.service';

@Component({
  selector: 'app-user-details',

  standalone: true,

  imports: [CommonModule, RouterModule, ConfirmDialog],

  templateUrl: './user-details.html',

  styleUrl: './user-details.css',
})
export class UserDetails implements OnInit {
  user: AdminUserDetails | null = null;

  loading = true;

  errorMessage: string | null = null;

  showDeleteConfirm = false;

  private userId: string | null = null;

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private adminService: AdminService,
    private cdr: ChangeDetectorRef,
  ) {}

  ngOnInit(): void {
    this.userId = this.route.snapshot.paramMap.get('id');

    if (!this.userId) {
      this.loading = false;
      this.errorMessage = 'معرف المستخدم غير موجود.';
      return;
    }

    this.loadUser(this.userId);
  }

  loadUser(id: string): void {
    this.loading = true;

    this.adminService.getUserById(id).subscribe({
      next: (res) => {
        this.user = res.data;

        setTimeout(() => {
          this.loading = false;
          this.cdr.detectChanges();
        });
      },

      error: (err) => {
        console.log(err);

        this.errorMessage = 'حدث خطأ أثناء تحميل بيانات المستخدم.';
        setTimeout(() => {
          this.loading = false;
          this.cdr.detectChanges();
        });
      },
    });
  }

  goBack(): void {
    this.router.navigate(['/admin/users']);
  }

  editUser(): void {
    if (!this.userId) return;
    this.router.navigate(['/admin/users', this.userId, 'edit']);
  }

  deleteUser(): void {
    this.showDeleteConfirm = true;
  }

  onDeleteConfirmed(): void {
    if (!this.userId) return;

    this.adminService.deleteUser(this.userId).subscribe({
      next: () => {
        this.showDeleteConfirm = false;
        this.router.navigate(['/admin/users']);
      },

      error: (err) => {
        console.log(err);
        this.showDeleteConfirm = false;
      },
    });
  }

  onDeleteCancelled(): void {
    this.showDeleteConfirm = false;
  }

  get initial(): string {
    return this.user?.name ? this.user.name.charAt(0) : '؟';
  }

  get isAdmin(): boolean {
    return this.user?.role === 'Admin';
  }

  get isLawyer(): boolean {
    return this.user?.role === 'محامي' || this.user?.role === 'Lawyer';
  }

  get isClient(): boolean {
    return this.user?.role === 'عميل' || this.user?.role === 'Client';
  }

  get isActive(): boolean {
    return this.user?.status === 'نشط' || this.user?.status === 'Active';
  }

  get isPending(): boolean {
    return this.user?.status === 'معلق' || this.user?.status === 'Pending';
  }

  get isDisabled(): boolean {
    return (
      this.user?.status === 'معطل' ||
      this.user?.status === 'موقوف' ||
      this.user?.status === 'Inactive' ||
      this.user?.status === 'Disabled'
    );
  }
}
