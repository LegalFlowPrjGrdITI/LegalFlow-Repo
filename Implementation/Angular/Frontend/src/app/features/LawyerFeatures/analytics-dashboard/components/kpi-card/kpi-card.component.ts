import { Component, input } from '@angular/core';
import { NgIcon, provideIcons } from '@ng-icons/core';
import { lucideArrowDownRight, lucideArrowUpRight, lucideFileText, lucideScale } from '@ng-icons/lucide';

export type KpiTone = 'navy' | 'teal' | 'success' | 'warning' | 'danger' | 'neutral';

@Component({
  selector: 'dash-kpi-card',
  standalone: true,
  imports: [NgIcon],
  providers: [provideIcons({ lucideFileText, lucideScale, lucideArrowUpRight, lucideArrowDownRight })],
  template: `
    <div class="kpi-card" [class]="'tone-' + tone()">
      <div class="kpi-icon"><ng-icon [name]="icon()" size="22" /></div>
      <div class="kpi-body">
        <p class="kpi-title">{{ title() }}</p>
        <p class="kpi-value">{{ value() }}{{ suffix() }}</p>
        @if (subtitle()) {
          <p class="kpi-subtitle">{{ subtitle() }}</p>
        }
      </div>
      @if (trend() !== null && trend() !== undefined) {
        <div class="kpi-trend" [class.negative]="(trend() ?? 0) < 0">
          <ng-icon
            [name]="(trend() ?? 0) >= 0 ? 'lucideArrowUpRight' : 'lucideArrowDownRight'"
            size="14"
          />
          {{ (trend() ?? 0) >= 0 ? '+' : '' }}{{ trend() }}%
        </div>
      }
    </div>
  `,
  styles: [
    `
      .kpi-card {
        background: var(--dashboard-card, #fff);
        border: 1px solid var(--dashboard-border, #e5e7eb);
        border-radius: 14px;
        padding: 1.1rem 1.2rem;
        display: flex;
        align-items: center;
        gap: 0.9rem;
        box-shadow: var(--dashboard-shadow, none);
        position: relative;
        min-height: 96px;
      }
      .kpi-icon {
        width: 48px;
        height: 48px;
        border-radius: 12px;
        display: flex;
        align-items: center;
        justify-content: center;
        flex-shrink: 0;
        background: var(--dashboard-accent-light, #dff7f3);
        color: var(--dashboard-accent, #16b9a5);
      }
      .tone-navy .kpi-icon {
        background: #e3eaf2;
        color: #173b63;
      }
      .tone-teal .kpi-icon {
        background: #dff7f3;
        color: #0e9488;
      }
      .tone-success .kpi-icon {
        background: #d9f4ea;
        color: #0d8a5f;
      }
      .tone-warning .kpi-icon {
        background: #fdf0d0;
        color: #b57d00;
      }
      .tone-danger .kpi-icon {
        background: #fde2e2;
        color: #c0343f;
      }
      .tone-neutral .kpi-icon {
        background: #eef1f5;
        color: #5b6574;
      }
      .kpi-body {
        min-width: 0;
        flex: 1;
      }
      .kpi-title {
        font-size: 0.8rem;
        font-weight: 600;
        color: var(--dashboard-text-secondary, #6b7280);
        margin-bottom: 0.15rem;
      }
      .kpi-value {
        font-size: 1.6rem;
        font-weight: 800;
        color: var(--dashboard-text-primary, #1f2937);
        line-height: 1.2;
      }
      .kpi-subtitle {
        font-size: 0.75rem;
        color: var(--dashboard-text-secondary, #6b7280);
      }
      .kpi-trend {
        position: absolute;
        top: 0.6rem;
        left: 0.8rem;
        display: inline-flex;
        align-items: center;
        gap: 0.15rem;
        font-size: 0.72rem;
        font-weight: 700;
        color: var(--dashboard-success, #20b486);
        background: #d9f4ea;
        padding: 0.15rem 0.4rem;
        border-radius: 999px;
      }
      .kpi-trend.negative {
        color: var(--dashboard-danger, #dc3545);
        background: #fde2e2;
      }
    `,
  ],
})
export class KpiCardComponent {
  readonly title = input.required<string>();
  readonly value = input.required<number>();
  readonly icon = input('lucideFileText');
  readonly tone = input<KpiTone>('navy');
  readonly subtitle = input<string>('');
  readonly suffix = input<string>('');
  readonly trend = input<number | null>(null);
}
