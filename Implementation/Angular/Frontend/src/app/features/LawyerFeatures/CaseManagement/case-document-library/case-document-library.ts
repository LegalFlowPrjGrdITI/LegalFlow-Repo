import { CommonModule } from '@angular/common';
import { Component, inject, OnInit, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { PagedResult } from '../../../../core/models/Response/response-result';
import { Button } from '../../../../shared/ui/button/button';
import { Pagination } from '../../../../shared/ui/pagination/pagination';
import { AIAgentRAGService } from '../../Services/aiRagAgentservice';
import { DocumentService } from '../../Services/document.service';
import { CaseDocumentResponse } from '../Models/case-documents.model';
import { DocumentCategoryDTO } from '../Models/documentCategory.dto';
import { DocumentCategoryService } from '../Services/documentCategory.service';
import { ConfirmModal } from '../../../../shared/ui/confirm-modal/confirm-modal';

@Component({
  selector: 'app-case-document-library',
  standalone: true,
  imports: [CommonModule, FormsModule, Button, Pagination,ConfirmModal],
  templateUrl: './case-document-library.html',
  styleUrls: ['./case-document-library.css'],
})
export class CaseDocumentLibrary implements OnInit {
  private readonly _aIAgentRAGService = inject(AIAgentRAGService);
  private readonly docCategoryService = inject(DocumentCategoryService);
  private readonly docService = inject(DocumentService);
  private readonly router = inject(Router);
  private readonly route = inject(ActivatedRoute);

  // --- State Signals ---
  readonly categories = signal<DocumentCategoryDTO[]>([]);
  readonly pagedResult = signal<PagedResult<CaseDocumentResponse> | null>(null);
  readonly isLoading = signal<boolean>(false);
  readonly isAISearchMode = signal<boolean>(false); // تتبع هل العرض الحالي ناتج عن بحث الذكاء الاصطناعي أم لا

  // --- Modal Signals ---
  readonly isDeleteModalOpen = signal<boolean>(false);
  readonly selectedDocToDelete = signal<CaseDocumentResponse | null>(null);

  // --- Filter & Pagination Signals ---
  searchQuery = signal<string>('');
  selectedTypes = signal<string[]>([]);
  selectedDate = signal<string>('');
  selectedCategory = signal<string>('جميع الأنواع');
  selectedSort = signal<'newest' | 'oldest'>('newest');
  viewMode = signal<'grid' | 'list'>('grid');
  currentPage = signal<number>(1);
  itemsPerPage = signal<number>(8);
  isFilterPanelOpen = signal<boolean>(false);

  ngOnInit(): void {
    this.loadDocumentCategories();
    this.loadCaseDocuments();
  }

  // --- Load Normal Documents from Database ---
  loadCaseDocuments() {
    this.isAISearchMode.set(false);
    this.isLoading.set(true);

    this.docService
      .getMyCaseDocuments({
        pageIndex: this.currentPage(),
        pageSize: this.itemsPerPage(),
        searchQuery: this.searchQuery(),
        selectedTypes: this.selectedTypes(),
        selectedDate: this.selectedDate(),
        categoryName: this.selectedCategory(),
        sortOrder: this.selectedSort(),
      })
      .subscribe({
        next: (response) => {
          if (response.succeeded) {
            this.pagedResult.set(response.data);
          } else {
            console.error('Failed to load documents:', response.message);
          }
          this.isLoading.set(false);
        },
        error: (error) => {
          console.error('Error loading documents:', error);
          this.isLoading.set(false);
        },
      });
  }

  // --- AI Document Vector Search ---
  onSearchSubmit(page: number = 1) {
    if (!this.searchQuery().trim()) {
      this.loadCaseDocuments();
      return;
    }

    this.isAISearchMode.set(true);
    this.currentPage.set(page);
    this.isLoading.set(true);

    this._aIAgentRAGService
      .searchDocuments(this.searchQuery(), this.currentPage(), this.itemsPerPage())
      .subscribe({
        next: (res) => {
          if (res.succeeded) {
            this.pagedResult.set(res.data);
          }
          this.isLoading.set(false);
        },
        error: (err) => {
          console.error('خطأ أثناء البحث:', err);
          this.isLoading.set(false);
        },
      });
  }

  // --- تطبيق الفلاتر عند إدخال شروط بحث جديدة ---
  applyFilters() {
    this.currentPage.set(1);
    this.loadCaseDocuments();
  }

  // --- التنقل بين الصفحات ---
  setPage(page: number) {
    const totalPages = this.pagedResult()?.totalPages || 1;
    if (page >= 1 && page <= totalPages) {
      this.currentPage.set(page);

      // إذا كنا في وضع البحث الذكي نعيد جلب صفحة البحث الذكي، وإلا نجلب المستندات العادية
      if (this.isAISearchMode()) {
        this.onSearchSubmit(page);
      } else {
        this.loadCaseDocuments();
      }
    }
  }

  // --- Component Actions ---
  toggleTypeFilter(type: string) {
    const currentTypes = this.selectedTypes();
    if (currentTypes.includes(type)) {
      this.selectedTypes.set(currentTypes.filter((t) => t !== type));
    } else {
      this.selectedTypes.set([...currentTypes, type]);
    }
  }

  resetFilters() {
    this.searchQuery.set('');
    this.selectedTypes.set([]);
    this.selectedDate.set('');
    this.selectedCategory.set('جميع الأنواع');
    this.selectedSort.set('newest');
    this.currentPage.set(1);
    this.loadCaseDocuments();
  }

  loadDocumentCategories() {
    this.docCategoryService.getAllDocumentCategory().subscribe({
      next: (response) => {
        if (response.succeeded) {
          this.categories.set(response.data);
        }
      },
      error: (error) => console.error('Error loading categories:', error),
    });
  }

  getFileTypeClass(extention: string | undefined): string {
    if (!extention) return '';
    const ext = extention.toLowerCase();
    if (ext.includes('pdf')) return 'pdf';
    if (ext.includes('doc')) return 'word';
    if (ext.includes('jpg') || ext.includes('png') || ext.includes('jpeg')) return 'image';
    return '';
  }

  formatFileSize(bytes: number): string {
    if (!bytes) return '0';
    return (bytes / (1024 * 1024)).toFixed(2);
  }

  // أضف هذه الدالة داخل كلاس CaseDocumentLibrary[cite: 2]

// --- فتح نافذة تأكيد الحذف ---
  openDeleteModal(doc: CaseDocumentResponse): void {
    this.selectedDocToDelete.set(doc);
    this.isDeleteModalOpen.set(true);
  }

  // --- إغلاق نافذة الحذف ---
  closeDeleteModal(): void {
    this.isDeleteModalOpen.set(false);
    this.selectedDocToDelete.set(null);
  }

  // --- تنفيذ عملية الحذف بعد التأكيد ---
  confirmDelete(): void {
    const doc = this.selectedDocToDelete();
    if (!doc) return;

    this.isLoading.set(true);
    this.docService.deleteCaseDocument(doc.id).subscribe({
      next: (response) => {
        if (response.succeeded) {
          this.closeDeleteModal();
          if (this.isAISearchMode()) {
            this.onSearchSubmit(this.currentPage());
          } else {
            this.loadCaseDocuments();
          }
        } else {
          console.error('فشل عملية الحذف:', response.message);
          this.isLoading.set(false);
        }
      },
      error: (error) => {
        console.error('خطأ أثناء الحذف:', error);
        this.isLoading.set(false);
      }
    });
  }
  downloadDocument(doc: CaseDocumentResponse): void {
    if (!doc.id) return;

    this.docService.getDocumentFile(doc.id).subscribe({
      next: (blob) => {
        const url = window.URL.createObjectURL(blob);
        const a = document.createElement('a');
        a.href = url;
        a.download = doc.fileName || 'document'; // استخدام اسم الملف الأصلي
        document.body.appendChild(a);
        a.click();
        document.body.removeChild(a);
        window.URL.revokeObjectURL(url);
      },
      error: (err) => console.error('خطأ أثناء تحميل الملف:', err),
    });
  }
  // دالة معاينة الملف في تبويب جديد (New Tab)
  previewDocument(documentId: string): void {
    if (!documentId) return;

    this.docService.getDocumentFile(documentId).subscribe({
      next: (blob) => {
        const fileUrl = window.URL.createObjectURL(blob);
        window.open(fileUrl, '_blank');
      },
      error: (err) => console.error('خطأ أثناء معاينة الملف:', err),
    });
  }
  // ---------------------------- navigate
  navigateToUpload() {
    this.router.navigate(['upload'], { relativeTo: this.route });
  }

  navigateToSemanticSearch() {
    this.router.navigate(['search-for-case'], { relativeTo: this.route });
  }

  toggleFilterPanel(): void {
    this.isFilterPanelOpen.update((prev) => !prev);
  }
}
