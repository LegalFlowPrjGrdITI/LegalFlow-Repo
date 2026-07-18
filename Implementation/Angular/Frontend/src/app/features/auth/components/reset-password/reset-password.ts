import { CommonModule } from '@angular/common';
import { Component, inject } from '@angular/core';

import {
    AbstractControl,
    FormControl,
    FormGroup,
    ReactiveFormsModule,
    ValidationErrors,
    Validators
} from '@angular/forms';

import { Router, RouterLink } from '@angular/router';

import { AuthService } from '../../services/auth.service';



function passwordMatchValidator(
    control: AbstractControl
): ValidationErrors | null {


    const password =
        control.get('password')?.value;


    const confirmPassword =
        control.get('confirmPassword')?.value;



    if (!password || !confirmPassword) {

        return null;

    }



    return password === confirmPassword

        ? null

        : {
            passwordMismatch: true
        };

}





@Component({

    selector: 'app-reset-password',

    standalone: true,

    imports: [
        CommonModule,
        ReactiveFormsModule,
        RouterLink
    ],

    templateUrl: './reset-password.html',

    styleUrl: './reset-password.css'

})

export class ResetPassword {



    loading = false;



    private readonly authService =
        inject(AuthService);



    private readonly router =
        inject(Router);





    resetForm = new FormGroup(

        {


            password: new FormControl('', [

                Validators.required,

                Validators.minLength(6)

            ]),



            confirmPassword: new FormControl('', [

                Validators.required

            ])



        },


        {

            validators: passwordMatchValidator

        }


    );





    get f() {

        return this.resetForm.controls;

    }






    submit() {



        if (this.resetForm.invalid) {


            this.resetForm.markAllAsTouched();


            return;


        }





        const email =

            localStorage.getItem('resetEmail');






        const data = {

            Email: email,

            Password: this.resetForm.value.password,

            ConfirmPassword: this.resetForm.value.confirmPassword

        };






        this.loading = true;






        console.log('RESET DATA', data);

        this.authService

            .resetPassword(data)

            .subscribe({

                next: (res) => {

                    this.loading = false;

                    localStorage.removeItem('resetEmail');
                    localStorage.removeItem('token');
                    localStorage.removeItem('refreshToken');

                    this.router.navigate([
                        '/auth/login'
                    ]);

                },





                error: (err) => {

                    console.log(err);

                    this.loading = false;

                    alert('حدث خطأ');

                }





            });




    }




}