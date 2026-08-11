import { Component, OnInit, inject } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { JwtService } from '../../services/Decode.service';

@Component({
  selector: 'app-auth-callback',
  standalone: true,
  template: `<div class="loading-spinner">جاري تسجيل الدخول والتوجيه...</div>`,
})
export class AuthCallbackComponent implements OnInit {
  private route = inject(ActivatedRoute);
  private jwtToken = inject(JwtService);
  private router = inject(Router);

  ngOnInit(): void {
    this.route.queryParams.subscribe((params) => {
      const token = params['token'];
      const role = params['role'];

      if (token) {
        this.jwtToken.saveTokens(token);
        this.navigateByUserRole(role);
      } else {
        this.router.navigate(['/login']);
      }
    });
  }

  private navigateByUserRole(role: string): void {
    switch (role) {
      case 'Admin':
        this.router.navigate(['/admin']);
        break;
      case 'Lawyer':
        this.router.navigate(['/lawyer/dashboard']);
        break;
      case 'Client':
        this.router.navigate(['/client/dashboard-client']);
        break;
      default:
        this.router.navigate(['/']);
        break;
    }
  }
}
