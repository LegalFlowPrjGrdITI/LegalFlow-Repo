import { Component, HostListener, inject, OnInit } from '@angular/core';
import { RouterLink, RouterLinkActive } from '@angular/router';
import { NgIcon, provideIcons } from '@ng-icons/core';

import {
  lucideLayoutDashboard,
  lucideUsers,
  lucideBriefcaseBusiness,
  lucideFileText,
  lucideUpload,
  lucideSettings,
  lucideLogOut,
  lucideScale,
  lucideMenu,
  lucideX,
  lucidePanelLeftClose,
  lucidePanelRightOpen
} from '@ng-icons/lucide';

import { AuthService } from '../../../features/auth/services/auth.service';


@Component({

  selector: 'app-admin-sidebar',

  standalone: true,

  imports: [
    RouterLink,
    RouterLinkActive,
    NgIcon
  ],

  providers: [
    provideIcons({
      lucideLayoutDashboard,
      lucideUsers,
      lucideBriefcaseBusiness,
      lucideFileText,
      lucideUpload,
      lucideSettings,
      lucideLogOut,
      lucideScale,
      lucideMenu,
      lucideX,
      lucidePanelLeftClose,
      lucidePanelRightOpen
    })
  ],

  templateUrl: './admin-sidebar.html',

  styleUrl: './admin-sidebar.css'

})
export class AdminSidebar implements OnInit {

  private authService = inject(AuthService);
  private readonly mobileBreakpoint = 1024;

  isOpen = false;
  isCollapsed = false;
  isMobile = false;

  ngOnInit(): void {
    this.updateViewportState();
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
    this.closeSidebar();

    this.authService.logout().subscribe({
      next: () => {},
      error: (err) => console.error(err)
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