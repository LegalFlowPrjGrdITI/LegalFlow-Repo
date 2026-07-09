import { Component, inject } from '@angular/core';
import { ExternalLoginService } from '../../services/external-login-service';
import { ExternalLogin } from '../external-login/external-login';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [ExternalLogin],
  templateUrl: './login.html',
  styleUrl: './login.css',
})
export class Login {
  
}
