import { Component, input } from '@angular/core';
import { NgIcon, provideIcons } from '@ng-icons/core';
import { lucideInfo } from '@ng-icons/lucide';

@Component({
  selector: 'dash-chart-card',
  standalone: true,
  imports: [NgIcon],
  providers: [provideIcons({ lucideInfo })],
  template: `
    <div class="chart-card">
      <div class="chart-card-header">
        <div>
          <h3 class="chart-card-title">{{ title() }}</h3>
          @if (subtitle()) {
            <p class="chart-card-subtitle">{{ subtitle() }}</p>
          }
        </div>
        @if (hint()) {
          <ng-icon name="lucideInfo" size="16" class="chart-hint" title="{{ hint() }}" />
        }
      </div>
      <div class="chart-card-body">
        <ng-content />
      </div>
    </div>
  `,
  styles: [
    `
      .chart-card {
        background: var(--dashboard-card, #fff);
        border: 1px solid var(--dashboard-border, #e5e7eb);
        border-radius: 14px;
        padding: 1rem 1.1rem;
        box-shadow: var(--dashboard-shadow, none);
        display: flex;
        flex-direction: column;
      }
      .chart-card-header {
        display: flex;
        align-items: flex-start;
        justify-content: space-between;
        gap: 0.5rem;
        margin-bottom: 0.5rem;
      }
      .chart-card-title {
        font-size: 0.95rem;
        font-weight: 700;
        color: var(--dashboard-text-primary, #1f2937);
      }
      .chart-card-subtitle {
        font-size: 0.78rem;
        color: var(--dashboard-text-secondary, #6b7280);
      }
      .chart-hint {
        color: var(--dashboard-text-secondary, #6b7280);
        cursor: help;
        flex-shrink: 0;
      }
      .chart-card-body {
        flex: 1;
        min-height: 0;
      }
    `,
  ],
})
export class ChartCardComponent {
  readonly title = input.required<string>();
  readonly subtitle = input<string>('');
  readonly hint = input<string>('');
}
