import { CommonModule } from '@angular/common';
import { Component, OnInit, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';

import { SessionService } from '../../services/session.service';

import { AddSessionRequest, SessionStatus, SessionType } from '../../models/session.model';

import { timeRangeValidator } from '../../../../core/validators/time-range.validator';

@Component({
  selector: 'app-add-session',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './add-session.component.html',
  styleUrl: './add-session.component.css',
})
export class AddSession implements OnInit {
  isEditMode = false;

  sessionId!: string;

  returnToCaseId: string | null = null;

  returnUrl: string | null = null;

  private fb = inject(FormBuilder);

  sessionForm = this.fb.group(
    {
      caseId: ['', Validators.required],
      number: ['', Validators.required],
      title: ['', Validators.required],
      type: [SessionType.CourtSession, Validators.required],
      notes: [''],
      location: [''],
      status: [SessionStatus.Scheduled, Validators.required],
      date: ['', Validators.required],
      startAt: ['', Validators.required],
      endAt: ['', Validators.required],
    },
    { validators: timeRangeValidator },
  );

  cases: any[] = [];

  loading = signal(false);

  errorMessage = '';

  constructor(
    private sessionService: SessionService,
    private router: Router,
    private route: ActivatedRoute,
  ) {}

  ngOnInit(): void {
    this.sessionId = this.route.snapshot.paramMap.get('id')!;

    this.returnToCaseId = this.route.snapshot.queryParamMap.get('caseId');

    this.returnUrl = this.route.snapshot.queryParamMap.get('returnUrl');

    if (this.sessionId) {
      this.isEditMode = true;

      this.loadSession();
    }

    this.loadCases();
  }

  loadSession(): void {
    this.sessionService.getById(this.sessionId).subscribe({
      next: (res) => {
        const data = res.data;

        this.sessionForm.patchValue({
          caseId: data.caseId,

          number: data.number,

          title: data.title,

          type: data.type,

          notes: data.notes,

          location: data.location,

          status: data.status,

          date: data.date,

          startAt: this.formatTimeInput(data.startAt),

          endAt: this.formatTimeInput(data.endAt),
        });
      },

      error: (err) => {
        console.log(err);

        this.errorMessage = 'حدث خطأ أثناء تحميل بيانات الجلسة';
      },
    });
  }

  formatTimeInput(date: string): string {
    const d = new Date(date);

    return d.toTimeString().substring(0, 5);
  }

  loadCases(): void {
    this.sessionService.getCases().subscribe({
      next: (res) => {
        this.cases = res.data.data;

        if (
          this.returnToCaseId &&
          !this.isEditMode &&
          this.cases.some((c) => c.id === this.returnToCaseId)
        ) {
          this.sessionForm.patchValue({
            caseId: this.returnToCaseId,
          });
        }
      },

      error: (err) => {
        console.log(err);

        this.errorMessage = 'حدث خطأ أثناء تحميل القضايا';
      },
    });
  }
submit(): void {
  if (this.sessionForm.invalid) {
    this.sessionForm.markAllAsTouched();
    return;
  }

  this.loading.set(true);

  const formValue = this.sessionForm.value;

  const data: any = {
    ...formValue,
    type: Number(formValue.type),      // تحويل type إلى رقم
    status: Number(formValue.status),  // تحويل status إلى رقم
    startAt: `${formValue.date}T${formValue.startAt}:00`,
    endAt: `${formValue.date}T${formValue.endAt}:00`,
  };

  if (this.isEditMode) {
    data.id = this.sessionId;

    this.sessionService.editSession(data).subscribe({
      next: (res) => {
        console.log(res);
        this.loading.set(false);
        this.navigateBack();
      },
      error: (err) => {
        console.log(err);
        this.errorMessage = 'حدث خطأ أثناء تعديل الجلسة';
        this.loading.set(false);
      },
    });
  } else {
    this.sessionService.addSession(data as AddSessionRequest).subscribe({
      next: (res) => {
        console.log(res);
        this.loading.set(false);
        this.navigateBack();
      },
      error: (err) => {
        console.log(err);
        this.errorMessage = 'حدث خطأ أثناء إضافة الجلسة';
        this.loading.set(false);
      },
    });
  }
}
  cancel(): void {
    this.navigateBack();
  }

  private navigateBack(): void {
    if (this.returnUrl) {
      this.router.navigateByUrl(this.returnUrl);
    } else if (this.returnToCaseId) {
      this.router.navigate([`/lawyer/cases/edit-case/${this.returnToCaseId}`], {
        relativeTo: this.route,
      });
    } else {
      this.router.navigate(['/lawyer/sessions'], { relativeTo: this.route });
    }
  }
}
// this.router.navigate(['search-for-case'], { relativeTo: this.route });
