import { Component, input } from '@angular/core';

export type BadgeTone = 'navy' | 'teal' | 'success' | 'warning' | 'danger' | 'neutral' | 'info' | 'accent';

@Component({
  selector: 'dash-status-badge',
  standalone: true,
  template: `<span class="badge" [class]="toneClass()">{{ label() }}</span>`,
  styles: [
    `
      .badge {
        display: inline-flex;
        align-items: center;
        gap: 0.25rem;
        padding: 0.2rem 0.6rem;
        border-radius: 999px;
        font-size: 0.75rem;
        font-weight: 700;
        white-space: nowrap;
      }
      .badge.navy {
        background: #e3eaf2;
        color: #173b63;
      }
      .badge.teal {
        background: #dff7f3;
        color: #0e9488;
      }
      .badge.success {
        background: #d9f4ea;
        color: #0d8a5f;
      }
      .badge.warning {
        background: #fdf0d0;
        color: #b57d00;
      }
      .badge.danger {
        background: #fde2e2;
        color: #c0343f;
      }
      .badge.neutral {
        background: #eef1f5;
        color: #5b6574;
      }
      .badge.info {
        background: #dbeafe;
        color: #1d4ed8;
      }
      .badge.accent {
        background: var(--dashboard-accent-light, #dff7f3);
        color: var(--dashboard-accent, #16b9a5);
      }
    `,
  ],
})
export class StatusBadgeComponent {
  readonly label = input.required<string>();
  readonly tone = input<BadgeTone>('neutral');

  toneClass(): string {
    const t = this.tone();
    return t ?? 'neutral';
  }
}
