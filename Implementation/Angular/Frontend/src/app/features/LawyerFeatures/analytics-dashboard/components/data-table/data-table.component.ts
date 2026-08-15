import { Component, input, output, booleanAttribute } from '@angular/core';
import { StatusBadgeComponent, BadgeTone } from '../status-badge/status-badge.component';
import { EmptyStateComponent } from '../empty-state/empty-state.component';
import { SkeletonLoaderComponent } from '../skeleton-loader/skeleton-loader.component';

export interface DashTableColumn<T> {
  key: keyof T | string;
  label: string;
  type?: 'text' | 'badge' | 'date' | 'number';
  badgeTone?: (row: T) => BadgeTone;
  badgeLabel?: (row: T) => string;
  format?: (row: T) => string;
  width?: string;
}

@Component({
  selector: 'dash-data-table',
  standalone: true,
  imports: [StatusBadgeComponent, EmptyStateComponent, SkeletonLoaderComponent],
  template: `
    @if (loading()) {
      <div class="table-skeleton">
        @for (i of [1, 2, 3, 4, 5]; track i) {
          <dash-skeleton [height]="18" />
        }
      </div>
    } @else if (rows().length === 0) {
      <dash-empty-state [title]="emptyText()" />
    } @else {
      <div class="table-wrap">
        <table class="dash-table">
          <thead>
            <tr>
              @for (col of columns(); track col.key) {
                <th [style.width]="col.width ?? ''">{{ col.label }}</th>
              }
            </tr>
          </thead>
          <tbody>
            @for (row of rows(); track trackKey(row)) {
              <tr (click)="rowClick.emit(row)">
                @for (col of columns(); track col.key) {
                  <td>
                    @if (col.type === 'badge') {
                      <dash-status-badge [label]="badgeLabel(row, col)" [tone]="badgeTone(row, col)" />
                    } @else if (col.type === 'date') {
                      {{ formatDate(row, col) }}
                    } @else if (col.type === 'number') {
                      {{ numberText(row, col) }}
                    } @else {
                      {{ text(row, col) }}
                    }
                  </td>
                }
              </tr>
            }
          </tbody>
        </table>
      </div>
    }
  `,
  styles: [
    `
      .table-wrap {
        overflow-x: auto;
      }
      .dash-table {
        width: 100%;
        border-collapse: collapse;
        font-size: 0.85rem;
      }
      .dash-table thead th {
        background: var(--dashboard-bg, #f5f7fa);
        color: var(--dashboard-text-secondary, #6b7280);
        font-weight: 700;
        font-size: 0.78rem;
        text-align: right;
        padding: 0.65rem 0.9rem;
        border-bottom: 1px solid var(--dashboard-border, #e5e7eb);
        white-space: nowrap;
      }
      .dash-table tbody td {
        padding: 0.7rem 0.9rem;
        color: var(--dashboard-text-primary, #1f2937);
        border-bottom: 1px solid var(--dashboard-border, #e5e7eb);
        vertical-align: middle;
      }
      .dash-table tbody tr {
        transition: background 0.15s;
        cursor: default;
      }
      .dash-table tbody tr:hover {
        background: var(--dashboard-bg, #f5f7fa);
      }
      .table-skeleton {
        display: flex;
        flex-direction: column;
        gap: 0.8rem;
        padding: 1rem 0;
      }
    `,
  ],
})
export class DataTableComponent<T extends { id?: string }> {
  readonly columns = input.required<DashTableColumn<T>[]>();
  readonly rows = input.required<T[]>();
  readonly loading = input(false, { transform: booleanAttribute });
  readonly emptyText = input('لا توجد بيانات');
  readonly rowClick = output<T>();

  trackKey(row: T): string {
    return (row.id ?? JSON.stringify(row)) as string;
  }

  text(row: T, col: DashTableColumn<T>): string {
    if (col.format) return col.format(row);
    const value = row[col.key as keyof T];
    return value === null || value === undefined ? '' : String(value);
  }

  numberText(row: T, col: DashTableColumn<T>): string {
    const value = row[col.key as keyof T] as unknown;
    const n = typeof value === 'number' ? value : Number(value ?? 0);
    return Number.isNaN(n) ? '0' : String(n);
  }

  badgeLabel(row: T, col: DashTableColumn<T>): string {
    if (col.badgeLabel) return col.badgeLabel(row);
    return this.text(row, col);
  }

  badgeTone(row: T, col: DashTableColumn<T>): BadgeTone {
    if (col.badgeTone) return col.badgeTone(row);
    return 'neutral';
  }

  formatDate(row: T, col: DashTableColumn<T>): string {
    const value = row[col.key as keyof T] as unknown as string | null | undefined;
    if (!value) return '—';
    const d = new Date(value);
    return isNaN(d.getTime())
      ? '—'
      : d.toLocaleDateString('ar-EG', { day: '2-digit', month: '2-digit', year: 'numeric' });
  }
}
