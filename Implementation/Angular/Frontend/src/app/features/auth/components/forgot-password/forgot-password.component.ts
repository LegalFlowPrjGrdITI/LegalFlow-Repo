import { CommonModule } from '@angular/common';
import { Component, inject } from '@angular/core';
import {
  FormControl,
  FormGroup,
  ReactiveFormsModule,
  Validators
} from '@angular/forms';

import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../../services/auth.service';


@Component({
  selector: 'app-forgot-password',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    RouterLink
  ],
  templateUrl: './forgot-password.component.html',
  styleUrl: './forgot-password.component.css'
})
export class ForgotPasswordComponent {


  loading = false;


  private readonly authService = inject(AuthService);

  private readonly router = inject(Router);



  forgotForm = new FormGroup({

    email: new FormControl('', [
      Validators.required,
      Validators.email
    ])

  });



  get f(){
    return this.forgotForm.controls;
  }



  submit(){


    if(this.forgotForm.invalid){

      this.forgotForm.markAllAsTouched();

      return;

    }



    this.loading = true;



    const email = this.forgotForm.value.email!;



    this.authService.sendResetPasswordCode(email)
    .subscribe({

      next:(res)=>{


        console.log(res);



        localStorage.setItem(
          'resetEmail',
          email
        );



        this.loading = false;



        this.router.navigate([
          '/auth/verify-code'
        ]);


      },


      error:(err)=>{

        console.log(err);

        this.loading = false;

      }


    });


  }


}