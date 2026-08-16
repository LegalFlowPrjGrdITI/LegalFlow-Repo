import { Component, input } from '@angular/core';

@Component({
  selector: 'dash-empty-state',
  standalone: true,
  template: `
    <div class="empty-state">
      <div class="empty-state-icon">@if (icon()) { {{ icon() }} } @else { &#9674; }</div>
      <p class="empty-state-title">{{ title() }}</p>
      @if (subtitle()) {
        <p class="empty-state-subtitle">{{ subtitle() }}</p>
      }
    </div>
  `,
  styles: [
    `
      .empty-state {
        display: flex;
        flex-direction: column;
        align-items: center;
        justify-content: center;
        gap: 0.5rem;
        padding: 3rem 1.5rem;
        text-align: center;
      }
      .empty-state-icon {
        width: 52px;
        height: 52px;
        border-radius: 50%;
        background: var(--dashboard-accent-light, #dff7f3);
        color: var(--dashboard-accent, #16b9a5);
        display: flex;
        align-items: center;
        justify-content: center;
        font-size: 1.6rem;
      }
      .empty-state-title {
        font-weight: 700;
        color: var(--dashboard-text-primary, #1f2937);
      }
      .empty-state-subtitle {
        font-size: 0.875rem;
        color: var(--dashboard-text-secondary, #6b7280);
        max-width: 360px;
      }
    `,
  ],
})
export class EmptyStateComponent {
  readonly title = input.required<string>();
  readonly subtitle = input<string>('');
  readonly icon = input<string>('');
}
