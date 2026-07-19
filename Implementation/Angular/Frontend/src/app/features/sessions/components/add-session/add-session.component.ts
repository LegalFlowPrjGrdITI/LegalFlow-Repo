import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import {
  FormBuilder,
  FormGroup,
  ReactiveFormsModule,
  Validators
} from '@angular/forms';
import { Router } from '@angular/router';

import { SessionService } from '../../services/session.service';
import {
  SessionStatus,
  SessionType,
  AddSessionRequest
} from '../../models/session.model';



@Component({
  selector: 'app-add-session',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule
  ],
  templateUrl: './add-session.component.html',
  styleUrl: './add-session.component.css'
})
export class AddSession implements OnInit {


  sessionForm!: FormGroup;

  cases: any[] = [];

  loading = false;

  errorMessage = '';



  constructor(
    private fb: FormBuilder,
    private sessionService: SessionService,
    private router: Router
  ) {}



  ngOnInit(): void {


    this.sessionForm = this.fb.group({

      caseId: [
        '',
        Validators.required
      ],


      number: [
        '',
        Validators.required
      ],


      title: [
        '',
        Validators.required
      ],


      type: [
        SessionType.CourtSession,
        Validators.required
      ],


      notes: [
        ''
      ],


      location: [
        ''
      ],


      status: [
        SessionStatus.Scheduled,
        Validators.required
      ],


      date: [
        '',
        Validators.required
      ],


      startAt: [
        '',
        Validators.required
      ],


      endAt: [
        '',
        Validators.required
      ]

    });



    this.loadCases();

  }





  loadCases(): void {


    this.sessionService.getCases()
      .subscribe({

        next: (res) => {

          this.cases = res.data;

        },


        error: (err) => {

          console.log(err);

          this.errorMessage =
            'حدث خطأ أثناء تحميل القضايا';

        }

      });


  }






  submit(): void {


    if (this.sessionForm.invalid) {

      this.sessionForm.markAllAsTouched();

      return;

    }



    this.loading = true;

    const formValue = this.sessionForm.value;



    const data: AddSessionRequest = {

      ...formValue,


      startAt:
        `${formValue.date}T${formValue.startAt}:00`,


      endAt:
        `${formValue.date}T${formValue.endAt}:00`

    };



    this.sessionService
      .addSession(data)
      .subscribe({

        next: (res) => {

          console.log(res);


          this.loading = false;


          this.router.navigate(['/calendar']);

        },


        error: (err) => {

          console.log(err);


          this.errorMessage =
            'حدث خطأ أثناء إضافة الجلسة';


          this.loading = false;

        }

      });


  }





  cancel(): void {

    this.router.navigate(['/calendar']);

  }


}