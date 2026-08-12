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

@Component({
  selector: 'app-lawyers-management',
  standalone: true,

  imports: [
    CommonModule,
    FormsModule,
    RouterModule
  ],

  templateUrl: './lawyer-management.html',
  styleUrl: './lawyer-management.css'
})
export class LawyersManagement implements OnInit {

  lawyers: Lawyer[] = [];
     lawyers10: Lawyer[] = [];

  search = '';

  pageNumber = 1;
  pageSize = 10;
  totalPages = 1;
  totalCount = 0;

  selectedStatus: UserStatus | null = null;

  readonly UserStatus = UserStatus;

  loading = false;

  constructor(
    private lawyerService: LawyerService,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    this.loadLawyers();
  }

  // -----------------------------------
  // Load lawyers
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





       this.lawyerService
      .getAllWithSearch(
        1,
        100000000,
        this.search
      )

      .subscribe({

        next: (response) => {

          this.lawyers10 = response.data;
           console.log(this.lawyers10)
          // this.totalPages = response.totalPages;

          // this.totalCount = response.totalCount;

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
  // Search
  // -----------------------------------

  searchLawyers(): void {

    this.pageNumber = 1;

    this.loadLawyers();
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

    return this.lawyers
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
    console.log("hello lawyer : "+ lawyer.id)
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

    
    return this.lawyers10.filter(
      x => x.status === UserStatus.Active
    ).length;
  }

  get pendingCount(): number {

    return this.lawyers10.filter(
      x => x.status === UserStatus.Pending
    ).length;
  }

  get deactivatedCount(): number {

    return this.lawyers10.filter(
      x => x.status === UserStatus.Deactivated
    ).length;
  }

  get suspendedCount(): number {

    return this.lawyers10.filter(
      x => x.status === UserStatus.Suspended
    ).length;
  }
}