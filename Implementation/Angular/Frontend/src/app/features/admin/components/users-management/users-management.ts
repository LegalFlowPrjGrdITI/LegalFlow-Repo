import { CommonModule } from '@angular/common';
import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterModule } from '@angular/router';
import { ConfirmDialog } from '../../../../shared/components/confirm-dialog/confirm-dialog';
import { AdminStatistics, AdminUser } from '../../models/admin-user.model';
import { AdminService } from '../../services/admin.service';

@Component({
  selector: 'app-users-management',

  standalone: true,

  imports: [CommonModule, FormsModule, RouterModule, ConfirmDialog],

  templateUrl: './users-management.html',

  styleUrl: './users-management.css',
})
export class UsersManagement implements OnInit {
  users: AdminUser[] = [];

  statistics: AdminStatistics = {
    totalUsers: 0,

    lawyersCount: 0,

    clientsCount: 0,

    newUsersCount: 0,
  };

  pageNumber = 1;

  pageSize = 10;

  totalPages = 1;

  search = '';

  constructor(
    private adminService: AdminService,
    private cdr: ChangeDetectorRef,
  ) {}

  ngOnInit() {
    this.loadStatistics();

    this.loadUsers();
  }

  selectedRole = '';
  selectedStatus = '';

  showDeleteConfirm = false;

  /** رسالة خطأ الحذف — قبل كده كان أي فشل بيعدّي في صمت */
  deleteError: string | null = null;
  userIdToDelete: string | null = null;

  loadStatistics() {
    this.adminService.getStatistics().subscribe((res) => {
      this.statistics = res;

      this.cdr.detectChanges();
    });
  }

  loadUsers() {
    this.adminService
      .getUsers(this.pageNumber, this.pageSize, this.search, this.selectedRole, this.selectedStatus)
      .subscribe({
        next: (res) => {
          this.users = res.data;

          this.totalPages = res.totalPages;

          this.cdr.detectChanges();
        },

        error: (err) => {
          console.log(err);
        },
      });
  }

  applyFilters() {
    this.pageNumber = 1;

    this.loadUsers();
  }

  searchUsers() {
    this.pageNumber = 1;

    this.loadUsers();
  }

  changePage(page: number) {
    this.pageNumber = page;

    this.loadUsers();
  }

  get pages() {
    return Array.from(
      {
        length: this.totalPages,
      },
      (_, i) => i + 1,
    );
  }

  deleteUser(id: string) {
    this.userIdToDelete = id;

    this.showDeleteConfirm = true;
  }

  onDeleteConfirmed() {
    if (!this.userIdToDelete) return;

    this.deleteError = null;

    this.adminService.deleteUser(this.userIdToDelete).subscribe({
      next: (res: any) => {
        // السيرفر بيرجّع Response<T>، فلازم نتأكد من succeeded مش بس إن الطلب عدّى
        if (res && res.succeeded === false) {
          this.deleteError = res.message ?? 'تعذر حذف المستخدم.';

          this.closeDeleteConfirm();

          return;
        }

        this.loadUsers();

        this.loadStatistics();

        this.closeDeleteConfirm();
      },

      error: (err) => {
        console.error('Delete user failed:', err);

        this.deleteError =
          err?.error?.message ??
          err?.error?.Message ??
          'تعذر حذف المستخدم.';

        this.closeDeleteConfirm();
      },
    });
  }

  onDeleteCancelled() {
    this.closeDeleteConfirm();
  }

  closeDeleteConfirm() {
    this.showDeleteConfirm = false;

    this.userIdToDelete = null;
  }
}
