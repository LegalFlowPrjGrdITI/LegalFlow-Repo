import { Component } from '@angular/core';
import { NgIcon, provideIcons } from '@ng-icons/core';
import {
  lucideBadgeCheck,
  lucideCalendarDays,
  lucideFileText,
  lucideScale,
} from '@ng-icons/lucide';

@Component({
  selector: 'app-dashboard-home',
  standalone: true,
  imports: [NgIcon],
  providers: [
    provideIcons({
      lucideScale,
      lucideBadgeCheck,
      lucideCalendarDays,
      lucideFileText,
    }),
  ],
  templateUrl: './dashboard-home.component.html',
  styleUrl: './dashboard-home.component.css',
})
export class DashboardHomeComponent {}
