import { Component, HostListener, inject, OnInit } from '@angular/core';
import { RouterLink, RouterLinkActive } from '@angular/router';
import { NgIcon, provideIcons } from '@ng-icons/core';
import {
  lucideChevronDown,
  lucideBell,
  lucideCalendarDays,
  lucideFileScan,
  lucideFileText,
  lucideFolderKanban,
  lucideFolderOpen,
  lucideLayoutDashboard,
  lucideLogOut,
  lucideMenu,
  lucideMessageSquare,
  lucidePanelLeftClose,
  lucidePanelRightOpen,
  lucideScale,
  lucideSettings,
  lucideSparkles,
  lucideUsers,
  lucideUserSearch,
  lucideX,
  lucideCreditCard,
  lucideBarChart3,
  lucideFileQuestion,
} from '@ng-icons/lucide';
import { AuthService } from '../../../features/auth/services/auth.service';
import { JwtService } from '../../../features/auth/services/Decode.service';

@Component({
  selector: 'app-sidebar',
  standalone: true,
  imports: [RouterLink, RouterLinkActive, NgIcon],
  providers: [
    provideIcons({
      lucideChevronDown,
      lucideLayoutDashboard,
      lucideFolderOpen,
      lucideFileText,
      lucideSparkles,
      lucideCalendarDays,
      lucideSettings,
      lucideScale,
      lucideMenu,
      lucideX,
      lucidePanelLeftClose,
      lucidePanelRightOpen,
      lucideLogOut,
      lucideUserSearch,
      lucideUsers,
      lucideMessageSquare,
      lucideBarChart3,
      lucideFolderKanban,
      lucideFileScan,
      lucideCreditCard,
      lucideFileQuestion,
      lucideBell,
    }),
  ],
  templateUrl: './sidebar.html',
  styleUrl: './sidebar.css',
})
export class Sidebar implements OnInit {
  private authService = inject(AuthService);
  private jwtService = inject(JwtService);
  private readonly mobileBreakpoint = 1024;
  private readonly collapseBreakpoint = 768;
  private wasSmall = false;

  userRole: string | null = null;
  isSupervisor = true;
  isOpen = false;
  isCollapsed = false;
  isMobile = false;

  // حالة فتح وإغلاق المجموعات
  expandedGroups: { [key: string]: boolean } = {
    cases: false,
    aiTools: false,
    management: false,
  };

  ngOnInit(): void {
    this.updateViewportState();
    this.userRole = this.jwtService.getRole();
    this.isSupervisor = this.jwtService.getIsSupervisor();
  }

  @HostListener('window:resize')
  onResize(): void {
    this.updateViewportState();
  }

  toggleGroup(groupKey: string): void {
    if (this.isCollapsed) {
      this.isCollapsed = false; // افتح الـ sidebar لو كان مطوي عند الضغط على مجموعة
    }
    this.expandedGroups[groupKey] = !this.expandedGroups[groupKey];
  }

  toggleSidebar(): void {
    this.isCollapsed = !this.isCollapsed;
  }

  handleNavItemClick(): void {
    if (this.isMobile) {
      this.isCollapsed = true;
    }
  }

  closeSidebar(): void {
    this.isCollapsed = true;
  }

  logout(): void {
    this.closeSidebar();
    this.authService.logout().subscribe({
      next: () => {},
      error: (err) => console.error(err),
    });
  }

  private updateViewportState(): void {
    const width = typeof window !== 'undefined' ? window.innerWidth : 1200;
    this.isMobile = width <= this.mobileBreakpoint;
    const isSmall = width <= this.collapseBreakpoint;

    if (isSmall && !this.wasSmall) {
      this.isCollapsed = true;
    }

    if (!isSmall && this.wasSmall) {
      this.isCollapsed = false;
    }

    this.wasSmall = isSmall;

    if (!this.isMobile) {
      this.isOpen = false;
    }
  }
}
