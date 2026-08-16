import { Component, input, output } from '@angular/core';
import { NgIcon, provideIcons } from '@ng-icons/core';
import { lucideRefreshCw } from '@ng-icons/lucide';

@Component({
  selector: 'dash-dashboard-header',
  standalone: true,
  imports: [NgIcon],
  providers: [provideIcons({ lucideRefreshCw })],
  template: `
    <div class="dash-header">
      <div>
        <h3 class="dash-header-title">{{ title() }}</h3>
        @if (subtitle()) {
          <p class="dash-header-subtitle">{{ subtitle() }}</p>
        }
      </div>
      @if (showRefresh()) {
        <button class="btn-refresh" type="button" (click)="refresh.emit()">
          <ng-icon name="lucideRefreshCw" size="16" /> تحديث البيانات
        </button>
      }
    </div>
  `,
  styles: [
    `
      .dash-header {
        display: flex;
        align-items: flex-start;
        justify-content: space-between;
        gap: 1rem;
        flex-wrap: wrap;
        margin-bottom: 1.25rem;
      }
      .dash-header-title {
        font-size: 1.35rem;
        font-weight: 800;
        color: var(--dashboard-text-primary, #1f2937);
        margin: 0;
      }
      .dash-header-subtitle {
        margin-top: 0.2rem;
        font-size: 0.85rem;
        color: var(--dashboard-text-secondary, #6b7280);
      }
      .btn-refresh {
        display: inline-flex;
        align-items: center;
        gap: 0.4rem;
        border: 1px solid var(--dashboard-border, #e5e7eb);
        background: var(--dashboard-card, #fff);
        color: var(--dashboard-primary, #173b63);
        font-family: inherit;
        font-weight: 700;
        font-size: 0.82rem;
        padding: 0.45rem 1rem;
        border-radius: 9px;
        cursor: pointer;
        transition: all 0.2s;
      }
      .btn-refresh:hover {
        background: var(--dashboard-primary, #173b63);
        color: #fff;
      }
    `,
  ],
})
export class DashboardHeaderComponent {
  readonly title = input.required<string>();
  readonly subtitle = input<string>('');
  readonly showRefresh = input(false);
  readonly refresh = output<void>();
}
