import { Component } from '@angular/core';
import { FormBuilder, Validators, ReactiveFormsModule, FormGroup } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { AuthService } from '../../services/auth.service';
import { Router, RouterLink } from '@angular/router';
import { JwtService } from '../../services/Decode.service';
import { ExternalLogin } from "../exteral-login/external-login";

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterLink, ExternalLogin],
  templateUrl: './login.html',
  styleUrls: ['./login.css'],
})
export class Login {

  loginForm!: FormGroup;

  constructor(
    private fb: FormBuilder,
    private auth: AuthService,
    private decode: JwtService,
    private router: Router

  ) {
    // initialize reactive form after FormBuilder is available
    this.loginForm = this.fb.group({
      email: ['', [Validators.required, Validators.email]],
      password: ['', Validators.required]
    });
  }

  login() {

    if (this.loginForm.invalid)
      return;

    this.auth.login(this.loginForm.value).subscribe({
      next: (res) => {
        console.log(res);
        localStorage.setItem("token",res.data.accessToken)
        if(this.decode.getRole()=="Lawyer")
        {
          this.router.navigate(["/dashboard"]);
        }
      },
      error: (err) => {
        console.log(err);
      }
    });

  }
}

