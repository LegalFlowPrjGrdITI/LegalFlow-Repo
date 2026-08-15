import {
  Component,
  OnInit,
  ChangeDetectorRef
} from '@angular/core';

import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterModule } from '@angular/router';

import {
  Lawyer,
  UserStatus
} from './../../models/lawyer.model';


import { LawyerService } from './../../services/lawyer-management';
import { ConfirmDialog } from '../../../../shared/components/confirm-dialog/confirm-dialog';

@Component({
  selector: 'app-lawyers-management',
  standalone: true,

  imports: [
    CommonModule,
    FormsModule,
    RouterModule,
    ConfirmDialog
  ],

  templateUrl: './lawyer-management.html',
  styleUrl: './lawyer-management.css'
})
export class LawyersManagement implements OnInit {

  lawyers: Lawyer[] = [];
  allLawyers: Lawyer[] = [];

  search = '';

  pageNumber = 1;
  pageSize = 10;
  totalPages = 1;
  totalCount = 0;

  selectedStatus: UserStatus | null = null;

  readonly UserStatus = UserStatus;

  loading = false;

  showDeleteConfirm = false;
  lawyerToDelete: Lawyer | null = null;
  deletingId: string | null = null;

  constructor(
    private lawyerService: LawyerService,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    this.loadLawyers();
    this.loadAllLawyers();
  }

  // -----------------------------------
  // Load current page of lawyers
  // -----------------------------------

  loadLawyers(): void {

    this.loading = true;

    this.lawyerService
      .getAllWithSearch(
        this.pageNumber,
        this.pageSize,
        this.search
      )
      .subscribe({

        next: (response) => {

          this.lawyers = response.data;

          this.totalPages = response.totalPages;

          this.totalCount = response.totalCount;

          this.loading = false;

          this.cdr.detectChanges();
        },

        error: (error) => {

          console.error('Failed to load lawyers', error);

          this.loading = false;

          this.cdr.detectChanges();
        }

      });
  }

  // -----------------------------------
  // Load all lawyers (for stats & status tabs)
  // -----------------------------------

  loadAllLawyers(): void {

    this.lawyerService
      .getAllWithSearch(
        1,
        100000000,
        this.search
      )

      .subscribe({

        next: (response) => {

          this.allLawyers = response.data;

          this.cdr.detectChanges();
        },

        error: (error) => {

          console.error('Failed to load lawyers', error);

          this.cdr.detectChanges();
        }

      });
  }

  // -----------------------------------
  // Search
  // -----------------------------------

  searchLawyers(): void {

    this.pageNumber = 1;

    this.loadLawyers();
    this.loadAllLawyers();
  }

  // -----------------------------------
  // Status tabs
  // -----------------------------------

  selectStatus(
    status: UserStatus | null
  ): void {

    this.selectedStatus = status;

    this.pageNumber = 1;
  }

  // -----------------------------------
  // Filter lawyers by status
  // -----------------------------------

  get filteredLawyers(): Lawyer[] {

    if (this.selectedStatus === null) {

      return this.lawyers;
    }

    return this.allLawyers
      .filter(
        lawyer => lawyer.status === this.selectedStatus
      );
  }

  // -----------------------------------
  // Change lawyer status
  // -----------------------------------

  changeStatus(
    lawyer: Lawyer,
    status: UserStatus
  ): void {

    if (lawyer.status === status) {
      return;
    }

    this.lawyerService
      .changeStatus(
        lawyer.id,
        status
      )
      .subscribe({

        next: (response) => {

          if (response.succeeded) {

            lawyer.status = status;

            this.loadLawyers();
            this.loadAllLawyers();

          } else {

            console.error(
              response.message
            );
          }

          this.cdr.detectChanges();
        },

        error: (error) => {

          console.error(
            'Failed to change lawyer status',
            error
          );

        }

      });
  }

  // -----------------------------------
  // Soft delete lawyer
  // -----------------------------------

  requestDelete(
    lawyer: Lawyer
  ): void {

    this.lawyerToDelete = lawyer;

    this.showDeleteConfirm = true;
  }

  onDeleteConfirmed(): void {

    if (!this.lawyerToDelete) {
      return;
    }

    this.deletingId = this.lawyerToDelete.id;

    this.lawyerService
      .softDeleteUser(this.lawyerToDelete.id)
      .subscribe({

        next: (response) => {

          if (response.succeeded) {

            this.showDeleteConfirm = false;

            this.lawyerToDelete = null;

            this.loadLawyers();
            this.loadAllLawyers();

          } else {

            console.error(response.message);
          }

          this.deletingId = null;

          this.cdr.detectChanges();
        },

        error: (error) => {

          console.error('Failed to delete lawyer', error);

          this.showDeleteConfirm = false;

          this.lawyerToDelete = null;

          this.deletingId = null;

          this.cdr.detectChanges();
        }

      });
  }

  onDeleteCancelled(): void {

    this.showDeleteConfirm = false;

    this.lawyerToDelete = null;
  }

  // -----------------------------------
  // Status label
  // -----------------------------------

  getStatusLabel(
    status: UserStatus
  ): string {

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

  // -----------------------------------
  // Status class
  // -----------------------------------

  getStatusClass(
    status: UserStatus
  ): string {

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

  // -----------------------------------
  // Pagination
  // -----------------------------------

  changePage(page: number): void {

    if (
      page < 1 ||
      page > this.totalPages
    ) {
      return;
    }

    this.pageNumber = page;

    this.loadLawyers();
  }

  get pages(): number[] {

    return Array.from(
      {
        length: this.totalPages
      },
      (_, index) => index + 1
    );
  }

  // -----------------------------------
  // Statistics
  // -----------------------------------

  get activeCount(): number {

    return this.allLawyers.filter(
      x => x.status === UserStatus.Active
    ).length;
  }

  get pendingCount(): number {

    return this.allLawyers.filter(
      x => x.status === UserStatus.Pending
    ).length;
  }

  get deactivatedCount(): number {

    return this.allLawyers.filter(
      x => x.status === UserStatus.Deactivated
    ).length;
  }

  get suspendedCount(): number {

    return this.allLawyers.filter(
      x => x.status === UserStatus.Suspended
    ).length;
  }
}
