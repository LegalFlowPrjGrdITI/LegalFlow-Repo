import { Component, inject, input } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { DashboardHeaderComponent } from '../dashboard-header/dashboard-header.component';
import {
  DashboardNavigationComponent,
  DashNavItem,
} from '../dashboard-navigation/dashboard-navigation.component';
import { DataRefreshService } from '../../services/data-refresh.service';
import { ANALYTICS_NAV_ITEMS } from '../../analytics-nav';

@Component({
  selector: 'dash-dashboard-shell',
  standalone: true,
  imports: [RouterOutlet, DashboardHeaderComponent, DashboardNavigationComponent],
  template: `
    <div class="dash-page">
      <dash-dashboard-header [title]="title()" [subtitle]="subtitle()" [showRefresh]="true" (refresh)="onRefresh()" />
      <dash-dashboard-navigation [items]="items()" />
      <router-outlet />
    </div>
  `,
  styles: [
    `
      :host {
        display: block;
      }
    `,
  ],
})
export class DashboardShellComponent {
  readonly title = input('لوحة التحليل');
  readonly subtitle = input('');
  readonly items = input<DashNavItem[]>(ANALYTICS_NAV_ITEMS);

  private readonly dataRefreshService = inject(DataRefreshService);

  onRefresh(): void {
    this.dataRefreshService.trigger();
  }
}
