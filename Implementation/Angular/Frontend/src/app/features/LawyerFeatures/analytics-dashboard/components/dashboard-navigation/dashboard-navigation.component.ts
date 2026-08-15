import { Component, input } from '@angular/core';
import { RouterLink, RouterLinkActive } from '@angular/router';

export interface DashNavItem {
  path: string;
  label: string;
}

@Component({
  selector: 'dash-dashboard-navigation',
  standalone: true,
  imports: [RouterLink, RouterLinkActive],
  template: `
    <nav class="dash-nav">
      @for (item of items(); track item.path) {
        <a
          class="dash-nav-item"
          [routerLink]="item.path === '' ? ['.'] : item.path"
          routerLinkActive="active"
          [routerLinkActiveOptions]="{ exact: item.path === '' }"
        >
          {{ item.label }}
        </a>
      }
    </nav>
  `,
  styles: [
    `
      .dash-nav {
        display: flex;
        gap: 0.35rem;
        flex-wrap: wrap;
        background: var(--dashboard-card, #fff);
        border: 1px solid var(--dashboard-border, #e5e7eb);
        border-radius: 12px;
        padding: 0.4rem;
        margin-bottom: 1.25rem;
      }
      .dash-nav-item {
        padding: 0.5rem 1rem;
        border-radius: 9px;
        font-size: 0.85rem;
        font-weight: 700;
        color: var(--dashboard-text-secondary, #6b7280);
        text-decoration: none;
        transition: all 0.2s;
      }
      .dash-nav-item:hover {
        background: var(--dashboard-bg, #f5f7fa);
        color: var(--dashboard-primary, #173b63);
      }
      .dash-nav-item.active {
        background: var(--dashboard-primary, #173b63);
        color: #fff;
      }
    `,
  ],
})
export class DashboardNavigationComponent {
  readonly items = input.required<DashNavItem[]>();
}
