import { CommonModule } from '@angular/common';
import { Component, EventEmitter, Input, Output } from '@angular/core';

@Component({
  selector: 'app-pagination',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './pagination.html',
  styleUrls: ['./pagination.css'],
})
export class Pagination {
  @Input() currentPage: number = 1;
  @Input() totalPages: number = 1;
  @Input() totalCount: number = 0;
  @Input() pageSize: number = 8;
  @Input() hasPreviousPage: boolean = false;
  @Input() hasNextPage: boolean = false;

  @Output() pageChange = new EventEmitter<number>();

  // حساب أول عنصر معروض
  get fromItem(): number {
    if (this.totalCount === 0) return 0;
    return (this.currentPage - 1) * this.pageSize + 1;
  }

  // حساب آخر عنصر معروض
  get toItem(): number {
    return Math.min(this.currentPage * this.pageSize, this.totalCount);
  }

  get pageNumbers(): (number | string)[] {
    const pages: (number | string)[] = [];
    const total = this.totalPages;
    const current = this.currentPage;

    if (total <= 7) {
      for (let i = 1; i <= total; i++) pages.push(i);
    } else {
      pages.push(1);

      if (current > 3) pages.push('...');

      const start = Math.max(2, current - 1);
      const end = Math.min(total - 1, current + 1);

      for (let i = start; i <= end; i++) pages.push(i);

      if (current < total - 2) pages.push('...');

      pages.push(total);
    }

    return pages;
  }

  onPageClick(page: number | string) {
    if (
      typeof page === 'number' &&
      page !== this.currentPage &&
      page >= 1 &&
      page <= this.totalPages
    ) {
      this.pageChange.emit(page);
    }
  }
}

// how to use it

// <!-- Custom Pagination with Details -->
// <app-pagination
//   *ngIf="pagedResult()"
//   [currentPage]="currentPage()"
//   [totalPages]="pagedResult()?.totalPages || 1"
//   [totalCount]="pagedResult()?.totalCount || 0"
//   [pageSize]="itemsPerPage()"
//   [hasPreviousPage]="pagedResult()?.hasPreviousPage || false"
//   [hasNextPage]="pagedResult()?.hasNextPage || false"
//   (pageChange)="setPage($event)">
// </app-pagination>
