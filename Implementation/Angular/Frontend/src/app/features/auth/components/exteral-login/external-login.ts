import { Component, inject } from '@angular/core';
import { ExternalLoginService } from '../../services/external-login-service';

@Component({
  selector: 'app-external-login',
  standalone: true,
  imports: [],
  templateUrl: './external-login.html',
  styleUrl: './external-login.css',
})
export class ExternalLogin {
  private readonly externalLoginService = inject(ExternalLoginService);

  providers = [
    {
      id: 'Google',
      name: 'جوجل',
      icon: 'fab fa-google',
    },
    {
      id: 'Facebook',
      name: 'فيس بوك',
      icon: 'fab fa-facebook-f',
    },
  ];

  login(provider: string) {
   const res =  this.externalLoginService.login(provider);
   console.log("external login " ,res)
  }
}
