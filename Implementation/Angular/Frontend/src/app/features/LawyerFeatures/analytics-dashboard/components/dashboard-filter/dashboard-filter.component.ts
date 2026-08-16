import { Component, OnInit, input, output } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { NgIcon, provideIcons } from '@ng-icons/core';
import { lucideSearch, lucideX } from '@ng-icons/lucide';

export interface DashFilterOption {
  value: string;
  label: string;
}

export interface DashboardFilterState {
  search: string;
  [key: string]: string;
}

@Component({
  selector: 'dash-dashboard-filter',
  standalone: true,
  imports: [FormsModule, NgIcon],
  providers: [provideIcons({ lucideSearch, lucideX })],
  template: `
    <div class="filter-bar">
      <div class="filter-search">
        <ng-icon name="lucideSearch" size="16" />
        <input
          type="text"
          [placeholder]="searchPlaceholder()"
          [(ngModel)]="searchValue"
          (ngModelChange)="onSearch($event)"
        />
        @if (searchValue) {
          <button type="button" class="filter-clear" (click)="clearSearch()">
            <ng-icon name="lucideX" size="14" />
          </button>
        }
      </div>

      @for (select of selects(); track select.key) {
        <select
          class="filter-select"
          [(ngModel)]="selectValues[select.key]"
          (ngModelChange)="onChange()"
        >
          <option value="">{{ select.placeholder }}</option>
          @for (opt of select.options; track opt.value) {
            <option [value]="opt.value">{{ opt.label }}</option>
          }
        </select>
      }

      <button type="button" class="filter-reset" (click)="reset()">إعادة تعيين</button>
    </div>
  `,
  styles: [
    `
      .filter-bar {
        display: flex;
        gap: 0.6rem;
        flex-wrap: wrap;
        align-items: center;
        background: var(--dashboard-card, #fff);
        border: 1px solid var(--dashboard-border, #e5e7eb);
        border-radius: 12px;
        padding: 0.6rem;
        margin-bottom: 1.25rem;
      }
      .filter-search {
        position: relative;
        display: flex;
        align-items: center;
        flex: 1 1 220px;
        min-width: 200px;
      }
      .filter-search ng-icon {
        position: absolute;
        right: 0.7rem;
        color: var(--dashboard-text-secondary, #6b7280);
      }
      .filter-search input {
        width: 100%;
        padding: 0.5rem 2.1rem 0.5rem 1.9rem;
        border: 1px solid var(--dashboard-border, #e5e7eb);
        border-radius: 9px;
        font-family: inherit;
        font-size: 0.85rem;
        background: var(--dashboard-bg, #f5f7fa);
        color: var(--dashboard-text-primary, #1f2937);
        outline: none;
      }
      .filter-search input:focus {
        border-color: var(--dashboard-accent, #16b9a5);
      }
      .filter-clear {
        position: absolute;
        left: 0.5rem;
        border: none;
        background: transparent;
        color: var(--dashboard-text-secondary, #6b7280);
        cursor: pointer;
        display: flex;
      }
      .filter-select {
        padding: 0.5rem 0.7rem;
        border: 1px solid var(--dashboard-border, #e5e7eb);
        border-radius: 9px;
        font-family: inherit;
        font-size: 0.85rem;
        background: var(--dashboard-bg, #f5f7fa);
        color: var(--dashboard-text-primary, #1f2937);
        outline: none;
      }
      .filter-reset {
        border: none;
        background: var(--dashboard-accent-light, #dff7f3);
        color: var(--dashboard-accent, #0e9488);
        font-family: inherit;
        font-weight: 700;
        font-size: 0.82rem;
        padding: 0.5rem 1rem;
        border-radius: 9px;
        cursor: pointer;
        transition: opacity 0.2s;
      }
      .filter-reset:hover {
        opacity: 0.85;
      }
    `,
  ],
})
export class DashboardFilterComponent implements OnInit {
  readonly searchPlaceholder = input('بحث...');
  readonly selects = input<{ key: string; placeholder: string; options: DashFilterOption[] }[]>([]);
  readonly initialState = input<DashboardFilterState>({ search: '' });
  readonly filterChange = output<DashboardFilterState>();

  searchValue = '';

  readonly selectValues: Record<string, string> = {};

  ngOnInit(): void {
    const state = this.initialState();
    this.searchValue = state['search'] ?? '';
    for (const s of this.selects()) {
      this.selectValues[s.key] = state[s.key] ?? '';
    }
  }

  onSearch(value: string): void {
    this.selectValues['search'] = value;
    this.emit();
  }

  onChange(): void {
    this.emit();
  }

  clearSearch(): void {
    this.searchValue = '';
    this.selectValues['search'] = '';
    this.emit();
  }

  reset(): void {
    this.searchValue = '';
    for (const key of Object.keys(this.selectValues)) {
      this.selectValues[key] = '';
    }
    this.emit();
  }

  private emit(): void {
    const state: DashboardFilterState = { search: this.selectValues['search'] ?? '' };
    for (const s of this.selects()) {
      state[s.key] = this.selectValues[s.key] ?? '';
    }
    this.filterChange.emit(state);
  }
}
