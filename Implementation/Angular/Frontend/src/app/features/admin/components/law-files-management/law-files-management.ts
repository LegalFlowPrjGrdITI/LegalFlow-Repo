import { CommonModule } from '@angular/common';
import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { AdminLawFile } from '../../models/admin-user.model';
import { AdminDocumentService } from '../../services/admin-document.service';

@Component({
  selector: 'app-law-files-management',
  templateUrl: './law-files-management.html',
  imports: [CommonModule],
  styleUrls: ['./law-files-management.css'],
})
export class LawFilesManagement implements OnInit {
  files: AdminLawFile[] = [];

  // statistics
  processingFilesCount = 0;
  completedFilesCount = 0;

  // search
  searchText: string = '';

  // pagination
  currentPage = 1;
  pageSize = 10;
  totalPages = 0;
  totalCount = 0;

  constructor(
    private adminDocumentService: AdminDocumentService,
    private cdr: ChangeDetectorRef,
  ) {}

  ngOnInit(): void {
    this.loadFiles();
  }

  loadFiles() {
    this.adminDocumentService
      .getLawFiles(this.currentPage, this.pageSize, this.searchText)
      .subscribe({
        next: (res: any) => {
          this.files = res.data;

          this.currentPage = res.currentPage;

          this.totalPages = res.totalPages;

          this.totalCount = res.totalCount;

          this.calculateStatistics();

          this.cdr.detectChanges();
        },

        error: (err: any) => {
          console.log(err);
        },
      });
  }

  calculateStatistics() {
    this.processingFilesCount = this.files.filter((x) => x.status === 'Processing').length;

    this.completedFilesCount = this.files.filter(
      (x) => x.status === 'Completed' || x.status === 'مكتمل' || x.status === 'مكتملة',
    ).length;
  }

  search() {
    this.currentPage = 1;

    this.loadFiles();
  }

  changePage(page: number) {
    if (page < 1 || page > this.totalPages) return;

    this.currentPage = page;

    this.loadFiles();
  }

  deleteFile(id: string) {
    if (!confirm('هل تريد حذف الملف؟')) return;

    this.adminDocumentService.deleteFile(id).subscribe({
      next: () => {
        this.loadFiles();
      },

      error: (err: any) => {
        console.log(err);
      },
    });
  }
}
