import { CommonModule } from '@angular/common';
import { Component, ElementRef, HostListener, inject } from '@angular/core';
import { Router } from '@angular/router';
import { NgIcon, provideIcons } from '@ng-icons/core';
import {
  lucideBell,
  lucideChevronDown,
  lucideLogOut,
  lucideSearch,
  lucideUser,
} from '@ng-icons/lucide';
import { AuthService } from '../../../features/auth/services/auth.service';
import { CurrentUserService } from '../../../features/auth/services/current-user.service';

@Component({
  selector: 'app-navbar',
  standalone: true,
  imports: [CommonModule, NgIcon],
  providers: [
    provideIcons({
      lucideSearch,
      lucideBell,
      lucideChevronDown,
      lucideUser,
      lucideLogOut,
    }),
  ],
  templateUrl: './navbar.html',
  styleUrl: './navbar.css',
})
export class Navbar {
  currentUser = inject(CurrentUserService);

  private authService = inject(AuthService);
  private router = inject(Router);
  private elementRef = inject(ElementRef);

  isDropdownOpen = false;

  toggleDropdown() {
    this.isDropdownOpen = !this.isDropdownOpen;
  }

  logout() {
    this.isDropdownOpen = false;

    this.authService.logout().subscribe({
      next: () => {},
      error: (err) => console.error(err),
    });
  }

  goToProfile() {
    this.isDropdownOpen = false;
    this.router.navigate(['/settings']);
  }

  @HostListener('document:click', ['$event'])
  onDocumentClick(event: MouseEvent) {
    if (!this.elementRef.nativeElement.contains(event.target)) {
      this.isDropdownOpen = false;
    }
  }
}
