import { CommonModule } from '@angular/common';
import { Component, computed, inject, OnInit, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { Button } from '../../../../shared/ui/button/button';
import { DocumentCategoryDTO } from '../Models/documentCategory.dto';
import { DocumentCategoryService } from '../Services/documentCategory.service';

export interface LibraryDocument {
  id: number;
  name: string;
  type: 'PDF' | 'Word' | 'صور';
  tag: 'حكم' | 'قرار' | 'عقد' | 'وثيقة' | 'مذكرة' | 'صورة';
  caseName: string;
  date: string;
  sizeMb: number;
  selected?: boolean;
}

@Component({
  selector: 'app-case-document-library',
  standalone: true,
  imports: [CommonModule, FormsModule, Button],
  templateUrl: './case-document-library.html',
  styleUrls: ['./case-document-library.css'],
})
export class CaseDocumentLibrary implements OnInit {
  ngOnInit(): void {
    this.loadDocumentCategories();
  }
  private readonly docCategoryService = inject(DocumentCategoryService);
  readonly categories = signal<DocumentCategoryDTO[]>([]);

  private router = inject(Router);
  private route = inject(ActivatedRoute);
  // --- State Signals ---
  searchQuery = signal<string>('');
  selectedTypes = signal<string[]>([]);
  selectedDate = signal<string>('');
  selectedCategory = signal<string>('جميع الأنواع');
  selectedSort = signal<'newest' | 'oldest'>('newest');
  viewMode = signal<'grid' | 'list'>('grid');
  currentPage = signal<number>(1);
  itemsPerPage = signal<number>(8);

  // --- Mock Documents Data ---
  documents = signal<LibraryDocument[]>([
    {
      id: 1,
      name: 'عقد_إيجار_مقر.pdf',
      type: 'PDF',
      tag: 'عقد',
      caseName: 'قضية شركة النور',
      date: '2026-01-15',
      sizeMb: 2.4,
    },
    {
      id: 2,
      name: 'مذكرة_دفاع_أولى.docx',
      type: 'Word',
      tag: 'مذكرة',
      caseName: 'نزاع عقاري #102',
      date: '2026-02-01',
      sizeMb: 1.1,
    },
    {
      id: 3,
      name: 'صورة_تقرير_معاينة.jpg',
      type: 'صور',
      tag: 'صورة',
      caseName: 'دعوى تعويض',
      date: '2026-02-10',
      sizeMb: 4.8,
    },
    {
      id: 4,
      name: 'حكم_ابتدائي_نهائي.pdf',
      type: 'PDF',
      tag: 'حكم',
      caseName: 'قضية رقم 405',
      date: '2025-11-20',
      sizeMb: 3.2,
    },
    {
      id: 5,
      name: 'وثيقة_ملكية_أرض.pdf',
      type: 'PDF',
      tag: 'وثيقة',
      caseName: 'نزاع عقاري #102',
      date: '2025-12-05',
      sizeMb: 5.0,
    },
    {
      id: 6,
      name: 'قرار_محكمة_استئناف.pdf',
      type: 'PDF',
      tag: 'قرار',
      caseName: 'استئناف تجاري',
      date: '2026-01-28',
      sizeMb: 1.8,
    },
  ]);

  // --- Computed Filters & Sorting ---
  filteredDocuments = computed(() => {
    let result = this.documents();

    // 1. Text Search Filter
    const query = this.searchQuery().trim().toLowerCase();
    if (query) {
      result = result.filter(
        (doc) =>
          doc.name.toLowerCase().includes(query) || doc.caseName.toLowerCase().includes(query),
      );
    }

    // 2. File Type Filter
    const types = this.selectedTypes();
    if (types.length > 0) {
      result = result.filter((doc) => types.includes(doc.type));
    }

    // 3. Date Filter
    const date = this.selectedDate();
    if (date) {
      result = result.filter((doc) => doc.date === date);
    }

    // 4. Category Filter
    const category = this.selectedCategory();
    if (category !== 'جميع الأنواع') {
      result = result.filter((doc) => {
        if (category === 'مذكرات') return doc.tag === 'مذكرة';
        if (category === 'عقود') return doc.tag === 'عقد';
        if (category === 'أحكام') return doc.tag === 'حكم' || doc.tag === 'قرار';
        return true;
      });
    }

    // 5. Sorting
    const sort = this.selectedSort();
    result = [...result].sort((a, b) => {
      const dateA = new Date(a.date).getTime();
      const dateB = new Date(b.date).getTime();
      return sort === 'newest' ? dateB - dateA : dateA - dateB;
    });

    return result;
  });

  // --- Computed Pagination ---
  totalPages = computed(() => {
    return Math.ceil(this.filteredDocuments().length / this.itemsPerPage()) || 1;
  });

  paginatedDocuments = computed(() => {
    const page = this.currentPage();
    const perPage = this.itemsPerPage();
    const start = (page - 1) * perPage;
    return this.filteredDocuments().slice(start, start + perPage);
  });

  // ----------------------------- Load document Categories -----------------------------
  loadDocumentCategories() {
    this.docCategoryService.getAllDocumentCategory().subscribe({
      next: (response) => {
        if (response.succeeded) {
          this.categories.set(response.data);
        } else {
          console.error('Failed to load document categories:', response.message);
        }
      },
      error: (error) => {
        console.error('Error loading document categories:', error);
      },
    });
  }

  // --- Component Actions ---
  toggleTypeFilter(type: string) {
    const currentTypes = this.selectedTypes();
    if (currentTypes.includes(type)) {
      this.selectedTypes.set(currentTypes.filter((t) => t !== type));
    } else {
      this.selectedTypes.set([...currentTypes, type]);
    }
    this.currentPage.set(1);
  }

  resetFilters() {
    this.searchQuery.set('');
    this.selectedTypes.set([]);
    this.selectedDate.set('');
    this.selectedCategory.set('جميع الأنواع');
    this.selectedSort.set('newest');
    this.currentPage.set(1);
  }

  setPage(page: number) {
    if (page >= 1 && page <= this.totalPages()) {
      this.currentPage.set(page);
    }
  }

  // Navigate to Upload route: /lawyer/docLib/upload
  navigateToUpload() {
    this.router.navigate(['upload'], { relativeTo: this.route });
    // Alternatively: this.router.navigate(['/lawyer/docLib/upload']);
  }

  // Navigate to Semantic Search route: /lawyer/docLib/search-for-case
  navigateToSemanticSearch() {
    this.router.navigate(['search-for-case'], { relativeTo: this.route });
    // Alternatively: this.router.navigate(['/lawyer/docLib/search-for-case']);
  }

  // Signal لمتابعة حالة إظهار/إخفاء لوحة الفلاتر (لو حابب تفتح Sidebar)
  isFilterPanelOpen = signal<boolean>(false);

  toggleFilterPanel(): void {
    // 1. فتح أو إغلاق لوحة الفلاتر
    this.isFilterPanelOpen.update((prev) => !prev);

    // 2. أو يمكنك إضافة منطق تطبيق الفلترة مباشرة هنا
    console.log('Filter button clicked. Panel state:', this.isFilterPanelOpen());
  }
}
