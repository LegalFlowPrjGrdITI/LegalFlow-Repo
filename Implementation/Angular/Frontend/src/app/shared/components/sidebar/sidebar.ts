import { Component, HostListener, inject, OnInit } from '@angular/core';
import { RouterLink, RouterLinkActive } from '@angular/router';
import { NgIcon, provideIcons } from '@ng-icons/core';
import {
  lucideBell,
  lucideCalendarDays,
  lucideFileScan,
  lucideFileSearch,
  lucideFileText,
  lucideFileUp,
  lucideFolderKanban,
  lucideFolderOpen,
  lucideGavel,
  lucideLayoutDashboard,
  lucideLogOut,
  lucideMenu,
  lucideMessageSquare,
  lucideMessageSquareText,
  lucidePanelLeftClose,
  lucidePanelRightOpen,
  lucideScale,
  lucideSettings,
  lucideSparkles,
  lucideUpload,
  lucideUsers,
  lucideUserSearch,
  lucideX,
  lucideCreditCard,
  lucideBarChart3,
  lucidePieChart,
  lucideFileQuestion,
  lucideScrollText,
} from '@ng-icons/lucide';
import { AuthService } from '../../../features/auth/services/auth.service';
import { JwtService } from '../../../features/auth/services/Decode.service'; // اضبط مسار الملف حسب مشروعك

@Component({
  selector: 'app-sidebar',
  standalone: true,
  imports: [RouterLink, RouterLinkActive, NgIcon],
  providers: [
    provideIcons({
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
      lucideFileUp,
      lucideUpload,
      lucideBell,
      lucideUserSearch,
      lucideUsers,
      lucideMessageSquare,
      lucideBarChart3,
      lucidePieChart,
      lucideFileSearch,
      lucideMessageSquareText,
      lucideFolderKanban,
      lucideFileScan,
      lucideGavel,
      lucideCreditCard,
      lucideFileQuestion,
      lucideScrollText,
    }),
  ],
  templateUrl: './sidebar.html',
  styleUrl: './sidebar.css',
})
export class Sidebar implements OnInit {
  private authService = inject(AuthService);
  private jwtService = inject(JwtService);
  private readonly mobileBreakpoint = 1024;

  userRole: string | null = null;
  isDropdownOpen = false;
  isOpen = false;
  isCollapsed = false;
  isMobile = false;

  ngOnInit(): void {
    this.updateViewportState();
    this.userRole = this.jwtService.getRole();
  }

  @HostListener('window:resize')
  onResize(): void {
    this.updateViewportState();
  }

  toggleSidebar(): void {
    if (this.isMobile) {
      this.isOpen = !this.isOpen;
      return;
    }

    this.isCollapsed = !this.isCollapsed;
  }

  handleNavItemClick(): void {
    if (this.isMobile) {
      this.closeSidebar();
    }
  }

  closeSidebar(): void {
    this.isOpen = false;
  }

  logout(): void {
    this.isDropdownOpen = false;
    this.closeSidebar();

    this.authService.logout().subscribe({
      next: () => {},
      error: (err) => console.error(err),
    });
  }

  private updateViewportState(): void {
    const width = typeof window !== 'undefined' ? window.innerWidth : 1200;
    this.isMobile = width <= this.mobileBreakpoint;

    if (!this.isMobile) {
      this.isOpen = false;
    }
  }
}
