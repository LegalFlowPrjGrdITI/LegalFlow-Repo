import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { CurrentUserService } from '../../services/current-user.service';
import { AuthService } from '../../../features/auth/services/auth.service'; 
import { Router } from '@angular/router';
// import { Component } from '@angular/core';

// @Component({
//   selector: 'app-navbar',
//   imports: [],
//   templateUrl: './navbar.html',
//   styleUrl: './navbar.css',
// })
// export class Navbar {}

// import { Component } from '@angular/core';
import { NgIcon, provideIcons } from '@ng-icons/core';
import { lucideBell, lucideSearch } from '@ng-icons/lucide';

@Component({
  selector: 'app-navbar',
  standalone: true,
  imports: [CommonModule,NgIcon],
  providers: [
    provideIcons({
      lucideSearch,
      lucideBell,
    }),
  ],
  templateUrl: './navbar.html',
  styleUrl: './navbar.css',
})
export class Navbar {

  currentUser = inject(CurrentUserService);

  private authService = inject(AuthService);
  private router = inject(Router);


  isDropdownOpen = false;


  toggleDropdown(){

    this.isDropdownOpen = !this.isDropdownOpen;

  }


  logout(){

    this.authService.logout();

  }


  goToProfile(){

    this.router.navigate(['/profile']);

  }

}