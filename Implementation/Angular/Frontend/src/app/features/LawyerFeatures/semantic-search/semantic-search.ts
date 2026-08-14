import { CommonModule } from '@angular/common';
import { Component, OnInit, Pipe, PipeTransform, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { CaseSearchResult } from './Models/CaseSearchResult';
import { CaseSearchService } from './Services/case-search.service';

@Pipe({
  name: 'fixArabicText',
  standalone: true,
})
export class FixArabicTextPipe implements PipeTransform {
  transform(value: string | undefined | null): string {
    if (!value) return '';

    return value
      // إزالة المسافات بين "ا" و "يجار" لتصبح "إيجار" أو "اليجار"
      .replace(/\bا\s+يجار\b/g, 'إيجار')
      .replace(/\bوا\s+نهاء\b/g, 'وإنهاء')
      .replace(/\bا\s+ل/g, 'ال') // دمج الألف واللام المنفصلين
      .replace(/\s+/g, ' ')
      .trim();
  }
}

@Component({
  selector: 'app-semantic-search',
  standalone: true,
  imports: [CommonModule, FormsModule, FixArabicTextPipe],
  templateUrl: './semantic-search.html',
  styleUrl: './semantic-search.css',
})
export class SemanticSearch implements OnInit {
  private readonly STORAGE_KEY = 'legalflow_semantic_search_data';

  searchQuery = signal<string>('');
  searchResults = signal<CaseSearchResult[]>([]);
  isLoading = signal<boolean>(false);
  hasSearched = signal<boolean>(false);

  constructor(
    private caseSearchService: CaseSearchService,
    private router: Router,
  ) {}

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

  // فتح القضية في تبويبة جديدة (New Tab)
  navigateToCase(caseId: string): void {
    if (caseId) {
      const url = this.router.serializeUrl(
        this.router.createUrlTree(['/lawyer/cases/case-details', caseId]),
      );
      window.open(url, '_blank');
    }
  }

  // مسح البيانات وإعادة الضبط
  onReset(): void {
    this.searchQuery.set('');
    this.searchResults.set([]);
    this.hasSearched.set(false);
    this.isLoading.set(false);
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
}
