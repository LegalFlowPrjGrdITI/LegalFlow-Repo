import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../../services/auth.service';
import { JwtService } from '../../services/Decode.service';
import { ExternalLogin } from '../exteral-login/external-login';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    RouterLink,
    ExternalLogin
  ],
  templateUrl: './login.html',
  styleUrls: ['./login.css'],
})
export class Login {

  errorMessage = '';
  loading = false;


  loginForm!: FormGroup;


  constructor(
    private fb: FormBuilder,
    private auth: AuthService,
    private decode: JwtService,
    private router: Router

  ) {

    this.loginForm = this.fb.group({

      email: [
        '',
        [
          Validators.required,
          Validators.email
        ]
      ],

      password: [
        '',
        Validators.required
      ]


    });

  }



  login() {


    if (this.loginForm.invalid) {

      return;

    }


    this.loading = true;
    this.errorMessage = '';



    this.auth.login(this.loginForm.value).subscribe({


      next: (res) => {


        console.log(res);


        this.loading = false;


        localStorage.setItem(
          "token",
          res.data.accessToken
        );



        const role = this.decode.getRole();



        switch (role) {


          case 'Lawyer':

            this.router.navigate(['/dashboard']);

            break;



          case 'Client':

            this.router.navigate(['/client']);

            break;



          case 'Admin':

            this.router.navigate(['/admin']);

            break;



          default:

            this.router.navigate(['/auth/login']);

            break;

        }


      },




      error: (err) => {
        console.log(err.error.errors);

        console.log(err);

        this.loading = false;

        if (err.error?.message) {
          this.errorMessage = "البريد الإلكتروني أو كلمة المرور غير صحيحة";
        }
        else {
          this.errorMessage = "حدث خطأ أثناء تسجيل الدخول";
        }

      }



    });


  }


}

