import { CommonModule } from '@angular/common';
import {
  ChangeDetectorRef,
  Component,
  inject,
  OnInit
} from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterModule } from '@angular/router';

import { LawyerSearch } from '../../models/lawyer-search';
import { SpecializationDto } from '../../models/specialization-dto';
import { LawyerService } from '../../services/lawyer-service';

@Component({
  selector: 'app-lawyer-search',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    RouterModule
  ],
  templateUrl: './search-lawyer.html',
  styleUrl: './search-lawyer.css',
})
export class SearchLawyer implements OnInit {

  private readonly cdr = inject(ChangeDetectorRef);
  private readonly lawyerService = inject(LawyerService);

  // =========================================================
  // Lawyers
  // =========================================================

  lawyers: LawyerSearch[] = [];

  // =========================================================
  // Specializations
  // =========================================================

  specializations: SpecializationDto[] = [];

  // =========================================================
  // Search
  // =========================================================

  search = '';

  selectedGovernment = '';

  selectedSpecialization = '';

  // =========================================================
  // Experience
  // =========================================================

  minExperience = 0;

  maxExperience = 30;

  // =========================================================
  // Rating
  // =========================================================

  selectedRating: number | null = null;

  // =========================================================
  // Price
  // =========================================================

  minRate = 0;

  maxRate = 5000;

  // =========================================================
  // Availability
  // =========================================================

  availability: boolean | null = null;

  // =========================================================
  // Sorting
  // =========================================================

  /*
   * Backend enum:
   *
   * Name = 1
   * HighestRating = 2
   * MostExperienced = 3
   */

  sortBy = 2;

  // =========================================================
  // Pagination
  // =========================================================

  currentPage = 1;

  pageSize = 10;

  totalPages = 0;

  totalCount = 0;

  // =========================================================
  // UI State
  // =========================================================

  loading = false;

  errorMessage = '';

  // =========================================================
  // Init
  // =========================================================

  ngOnInit(): void {

    this.loadSpecializations();

    this.loadLawyers();
  }

  // =========================================================
  // Load Specializations
  // =========================================================

  loadSpecializations(): void {

    this.lawyerService
      .getAll()
      .subscribe({

        next: (response) => {

          this.specializations = response;

        },

        error: (error) => {

          console.error(
            'Failed to load specializations:',
            error
          );

        }

      });
  }

  // =========================================================
  // Load Lawyers
  // =========================================================

  loadLawyers(): void {

    console.log('LOAD LAWYERS');

    this.loading = true;

    this.errorMessage = '';

    this.lawyerService
      .getSearchableLawyers({

        search: this.search,

        government:
          this.selectedGovernment || undefined,

        specializationId:
          this.selectedSpecialization || undefined,

        minExperience:
          this.minExperience > 0
            ? this.minExperience
            : undefined,

        maxExperience:
          this.maxExperience < 30
            ? this.maxExperience
            : undefined,

        minRate:
          this.minRate > 0
            ? this.minRate
            : undefined,

        maxRate:
          this.maxRate < 5000
            ? this.maxRate
            : undefined,

        availability:
          this.availability ?? undefined,

        sortBy:
          this.sortBy,

        pageNumber:
          this.currentPage,

        pageSize:
          this.pageSize

      })
      .subscribe({

        next: (response) => {

          console.log(
            'LAWYERS RESPONSE:',
            response
          );

          console.log(
            'LAWYERS DATA:',
            response.data
          );

          this.lawyers =
            response.data ?? [];

          this.currentPage =
            response.currentPage ?? 1;

          this.totalPages =
            response.totalPages ?? 0;

          this.totalCount =
            response.totalCount ?? 0;

          this.loading = false;

          this.cdr.detectChanges();

        },

        error: (error) => {

          console.error(
            'Failed to load lawyers:',
            error
          );

          this.lawyers = [];

          this.errorMessage =
            'حدث خطأ أثناء تحميل المحامين';

          this.loading = false;

          this.cdr.detectChanges();

        }

      });
  }

  // =========================================================
  // Search
  // =========================================================

  searchLawyers(): void {

    this.currentPage = 1;

    this.loadLawyers();
  }

  // =========================================================
  // Government
  // =========================================================

  governmentChanged(): void {

    this.currentPage = 1;

    this.loadLawyers();
  }

  // =========================================================
  // Specialization
  // =========================================================

  specializationChanged(): void {

    this.currentPage = 1;

    this.loadLawyers();
  }

  // =========================================================
  // Experience
  // =========================================================

  experienceChanged(): void {

    this.currentPage = 1;

    this.loadLawyers();
  }

  // =========================================================
  // Rating
  // =========================================================

  ratingChanged(
    rating: number
  ): void {

    this.selectedRating = rating;

    /*
     * Currently the backend doesn't have
     * MinRating in GetSearchableLawyersQuery.
     *
     * So this is only stored on the frontend
     * until we add the backend filter.
     */

    this.currentPage = 1;

    this.loadLawyers();
  }

  // =========================================================
  // Price
  // =========================================================

  priceChanged(): void {

    this.currentPage = 1;

    this.loadLawyers();
  }

  // =========================================================
  // Sorting
  // =========================================================

  sortChanged(): void {

    this.currentPage = 1;

    this.loadLawyers();
  }

  // =========================================================
  // Pagination
  // =========================================================

  goToPage(
    page: number
  ): void {

    if (
      page < 1 ||
      page > this.totalPages ||
      page === this.currentPage
    ) {
      return;
    }

    this.currentPage = page;

    this.loadLawyers();
  }

  nextPage(): void {

    if (
      this.currentPage >=
      this.totalPages
    ) {
      return;
    }

    this.currentPage++;

    this.loadLawyers();
  }

  previousPage(): void {

    if (this.currentPage <= 1) {
      return;
    }

    this.currentPage--;

    this.loadLawyers();
  }

  // =========================================================
  // Reset Filters
  // =========================================================

  resetFilters(): void {

    this.search = '';

    this.selectedGovernment = '';

    this.selectedSpecialization = '';

    this.minExperience = 0;

    this.maxExperience = 30;

    this.selectedRating = null;

    this.minRate = 0;

    this.maxRate = 5000;

    this.availability = null;

    this.sortBy = 2;

    this.currentPage = 1;

    this.loadLawyers();
  }

  // =========================================================
  // Rating Stars
  // =========================================================

  getRatingStars(
    rate: number
  ): string {

    const roundedRate =
      Math.round(rate);

    const filled =
      Math.min(
        Math.max(
          roundedRate,
          0
        ),
        5
      );

    return (
      '★'.repeat(filled) +
      '☆'.repeat(5 - filled)
    );
  }

  // =========================================================
  // Lawyer Image
  // =========================================================

  getLawyerImage(
    imageUrl: string | null
  ): string {

    if (
      imageUrl &&
      imageUrl.trim().length > 0
    ) {
      return imageUrl;
    }

    return 'assets/images/default-lawyer.jpg';
  }

  // =========================================================
  // Specializations Display
  // =========================================================

  getSpecializations(
    specializations: string[]
  ): string {

    if (
      !specializations ||
      specializations.length === 0
    ) {
      return 'محامي';
    }

    return specializations.join('، ');
  }

  // =========================================================
  // Track By
  // =========================================================

  trackByLawyerId(
    index: number,
    lawyer: LawyerSearch
  ): string {

    return lawyer.id;
  }

  // =========================================================
  // Pagination Array
  // =========================================================

  get pages(): number[] {

    return Array.from(
      {
        length: this.totalPages
      },
      (_, index) =>
        index + 1
    );
  }
}