import { CommonModule } from '@angular/common';
import { Component, inject } from '@angular/core';
import {
  FormControl,
  FormGroup,
  ReactiveFormsModule,
  Validators
} from '@angular/forms';
import { Router } from '@angular/router';
import { AuthService } from '../../services/auth.service';


@Component({
  selector:'app-verify-code',
  standalone:true,
  imports:[
    CommonModule,
    ReactiveFormsModule
  ],
  templateUrl:'./verify-code.html',
  styleUrl:'./verify-code.css'
})
export class VerifyCode {


  loading=false;


  private readonly authService = inject(AuthService);

  private readonly router = inject(Router);



  verifyForm = new FormGroup({

    code:new FormControl('',[
      Validators.required
    ])

  });



  get f(){

    return this.verifyForm.controls;

  }




  submit(){


    if(this.verifyForm.invalid){

      this.verifyForm.markAllAsTouched();

      return;

    }



    this.loading=true;



    const email =
      localStorage.getItem('resetEmail');



    const code =
      this.verifyForm.value.code!;



    this.authService
    .confirmResetPasswordCode(email!,code)
    .subscribe({

      next:(res)=>{


        console.log(res);


        this.loading=false;



        this.router.navigate([
          '/auth/reset-password'
        ]);


      },


      error:(err)=>{


        console.log(err);

        this.loading=false;


      }


    });



  }


}