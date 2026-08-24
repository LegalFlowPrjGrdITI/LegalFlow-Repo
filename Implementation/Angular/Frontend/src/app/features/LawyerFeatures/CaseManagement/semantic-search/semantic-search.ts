import { CommonModule } from '@angular/common';
import { Component, inject, OnInit, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { NgIcon, provideIcons } from '@ng-icons/core';
import {
  lucideArrowRight,
  lucideCircleAlert,
  lucideDownload,
  lucideEye,
  lucideFileText,
  lucidePlus,
  lucideRefreshCw,
  lucideTrash2,
  lucideUpload,
  lucideX,
} from '@ng-icons/lucide';
import { FixArabicTextPipe } from '../../Pipes/FixArabicTextPipe';
import { CaseSearchResult } from '../Models/CaseSearchResult';
import { CaseSearchService } from '../Services/case-search.service';

@Component({
  selector: 'app-semantic-search',
  standalone: true,
  imports: [CommonModule, FormsModule, FixArabicTextPipe, NgIcon],
  providers: [
    provideIcons({
      lucideArrowRight,
      lucideTrash2,
      lucideEye,
      lucideFileText,
      lucideRefreshCw,
      lucideCircleAlert,
      lucidePlus,
      lucideX,
      lucideDownload,
      lucideUpload,
    }),
  ],
  templateUrl: './semantic-search.html',
  styleUrl: './semantic-search.css',
})
export class SemanticSearch implements OnInit {
  private readonly STORAGE_KEY = 'legalflow_semantic_search_data';
  private router = inject(Router);
  private route = inject(ActivatedRoute);

  searchQuery = signal<string>('');
  searchResults = signal<CaseSearchResult[]>([]);
  isLoading = signal<boolean>(false);
  hasSearched = signal<boolean>(false);

  // إعادة بناء فهرس البحث — لازمة للبيانات القديمة
  isReindexing = signal<boolean>(false);
  reindexMessage = signal<string>('');

  constructor(private caseSearchService: CaseSearchService) {}

  ngOnInit(): void {
    this.loadFromLocalStorage();
  }

  onSearch(): void {
    const query = this.searchQuery().trim();
    if (!query) return;

    this.isLoading.set(true);
    this.hasSearched.set(true);

    this.caseSearchService.searchCases(query).subscribe({
      next: (response) => {
        if (response && response.succeeded && response.data) {
          this.searchResults.set(response.data);
        } else {
          this.searchResults.set([]);
        }
        this.isLoading.set(false);
        this.saveToLocalStorage();
      },
      error: (err) => {
        console.error('Error executing semantic search', err);
        this.searchResults.set([]);
        this.isLoading.set(false);
        this.saveToLocalStorage();
      },
    });
  }

  /**
   * بيعيد فهرسة كل قضايا ومستندات المحامي في محرك البحث.
   * القضايا والملفات القديمة اللي اتعملت قبل تفعيل الفهرسة التلقائية
   * مش موجودة في الفهرس، فمش بتظهر في نتايج البحث الذكي.
   */
  onReindex(): void {
    if (this.isReindexing()) return;

    this.isReindexing.set(true);
    this.reindexMessage.set('');

    this.caseSearchService.reindex().subscribe({
      next: (response) => {
        this.isReindexing.set(false);
        this.reindexMessage.set(
          response?.message ?? 'تم بدء إعادة الفهرسة، جرّب البحث بعد دقيقة.',
        );
      },
      error: (err) => {
        this.isReindexing.set(false);
        this.reindexMessage.set(err?.error?.message ?? 'تعذر بدء إعادة الفهرسة.');
      },
    });
  }

  /** تسمية عربية لمصدر المطابقة بدل الاسم الإنجليزي الخام */
  sourceLabel(sourceType: string): string {
    switch (sourceType) {
      case 'CaseSummary':
        return 'بيانات القضية';
      case 'DocumentChunk':
        return 'محتوى مستند';
      case 'KeywordMatch':
        return 'تطابق نصي مباشر';
      default:
        return sourceType || 'غير محدد';
    }
  }

  // الانتقال لتفاصيل القضية في نفس التبويبة.
  // ملاحظة: لا نستخدم window.open('_blank') لأن التوكن مخزّن في ذاكرة التبويبة فقط
  // (TokenStorageService)، فأي تبويبة جديدة تبدأ بدون توكن وتعيد المصادقة عبر كوكي
  // الـ refresh المشتركة، فقد تلتقط جلسة حساب آخر (Client) وتُحوّلك خطأً إلى /client.
  navigateToCase(caseId: string): void {
    if (caseId) {
      this.router.navigate(['/lawyer/cases/case-details', caseId]);
    }
  }

  // مسح البيانات وإعادة الضبط
  onReset(): void {
    this.searchQuery.set('');
    this.searchResults.set([]);
    this.hasSearched.set(false);
    this.isLoading.set(false);
    this.reindexMessage.set('');
    localStorage.removeItem(this.STORAGE_KEY);
  }

  // حفظ البيانات في localStorage
  private saveToLocalStorage(): void {
    const dataToSave = {
      query: this.searchQuery(),
      results: this.searchResults(),
      hasSearched: this.hasSearched(),
    };
    localStorage.setItem(this.STORAGE_KEY, JSON.stringify(dataToSave));
  }

  // استرجاع البيانات عند تحفيز المكون
  private loadFromLocalStorage(): void {
    const savedData = localStorage.getItem(this.STORAGE_KEY);
    if (savedData) {
      try {
        const parsed = JSON.parse(savedData);
        if (parsed.query) this.searchQuery.set(parsed.query);
        if (parsed.results) this.searchResults.set(parsed.results);
        if (parsed.hasSearched !== undefined) this.hasSearched.set(parsed.hasSearched);
      } catch (e) {
        console.error('Failed to parse search data from localStorage', e);
      }
    }
  }

  goBack(): void {
    this.router.navigate(['../'], { relativeTo: this.route });
  }
}
