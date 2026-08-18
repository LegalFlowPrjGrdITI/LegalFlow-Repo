import { CommonModule } from '@angular/common';
import { ChangeDetectorRef, Component, inject, OnInit } from '@angular/core';
import { ConfirmModal } from '../../../../shared/ui/confirm-modal/confirm-modal';
import { ToastService } from '../../../../shared/ui/toast/toast.service';
import { AdminLawFile } from '../../models/admin-user.model';
import { AdminDocumentService } from '../../services/admin-document.service';

@Component({
  selector: 'app-law-files-management',
  standalone: true,
  templateUrl: './law-files-management.html',
  imports: [CommonModule, ConfirmModal],
  styleUrls: ['./law-files-management.css'],
})
export class LawFilesManagement implements OnInit {
  files: AdminLawFile[] = [];
  private readonly _toast = inject(ToastService);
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

  // Modal Control
  isDeleteModalOpen = false;
  selectedFileIdToDelete: string | null = null;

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

  // فتح نافذة التأكيد وتحديد الـ id المطلوب حذفه
  openDeleteModal(id: string) {
    this.selectedFileIdToDelete = id;
    this.isDeleteModalOpen = true;
  }

  // إغلاق النافذة
  closeDeleteModal() {
    this.isDeleteModalOpen = false;
    this.selectedFileIdToDelete = null;
  }

  // التنفيذ الفعلي للحذف عند الضغط على تأكيد في الـ Modal
  confirmDelete() {
    if (!this.selectedFileIdToDelete) return;

    const id = this.selectedFileIdToDelete;
    this.closeDeleteModal();

    this.adminDocumentService.deleteFile(id).subscribe({
      next: () => {
        this.loadFiles();
        this._toast.show('تم حذف هذا الملف من المرجع القانوي', 'success');
      },
      error: (err: any) => {
        this._toast.show('فشل في حذف هذا الملف من المرجع القانوي', 'error');
      },
    });
  }
}
