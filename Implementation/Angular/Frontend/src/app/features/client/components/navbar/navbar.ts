import { Component, OnInit } from '@angular/core';
import { Router, RouterLink, RouterLinkActive } from '@angular/router';
import { JwtService } from '../../../auth/services/Decode.service';
import { AuthService } from '../../../auth/services/auth.service';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-navbar',
  standalone: true,
  imports: [
    CommonModule,
    RouterLink,
    RouterLinkActive
  ],
  templateUrl: './navbar.html',
  styleUrl: './navbar.css',
})
export class Navbar implements OnInit {

  notificationCount = 3;
  showMenu = false;

  userName = '';
  role = '';
  avatarLetter = '';


  constructor(
    private jwtService: JwtService,
    private router: Router,
    private authService: AuthService
  ) { }



  ngOnInit(): void {

    this.userName = this.jwtService.getUserName() ?? '';

    this.role = this.jwtService.getRole() ?? '';


    this.avatarLetter =
      this.userName.charAt(0).toUpperCase();

  }

  toggleMenu() {

    this.showMenu = !this.showMenu;

  }


  logout() {

    localStorage.removeItem('token');
    localStorage.removeItem('refreshToken');

    this.router.navigate(['/login']);

  }

}