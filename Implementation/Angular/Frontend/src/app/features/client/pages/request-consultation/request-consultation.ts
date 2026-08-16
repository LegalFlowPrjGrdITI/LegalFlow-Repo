import { Component, OnInit, signal, computed, inject } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, Router } from '@angular/router';
import { LawyerDetails, SpecializationDto } from '../../../consultations/models/consultation.model';
import { ConsultationService, LawyerFeeDto } from '../../services/consultation.service';
import { Button } from '../../../../shared/ui/button/button';

export interface ConsultationTypeOption {
  id: number; 
  name: string;
  icon: string;
}

const MAX_FILE_SIZE_MB = 10;
const ALLOWED_EXTENSIONS = ['pdf', 'doc', 'docx', 'jpg', 'jpeg', 'png'];

@Component({
  selector: 'app-request-consultation',
  templateUrl: './request-consultation.html',
  styleUrls: ['./request-consultation.css'],
  imports: [CommonModule, ReactiveFormsModule, Button],
})
export class RequestConsultationComponent implements OnInit {
  private fb = inject(FormBuilder);
  private consultationService = inject(ConsultationService);
  private route = inject(ActivatedRoute);
  private router = inject(Router);

  consultationForm!: FormGroup;

  lawyerId = signal<string>('');
  selectedLawyer = signal<LawyerDetails | null>(null);
  isLoadingLawyer = signal<boolean>(false);
  lawyerLoadError = signal<boolean>(false);

  lawyerFees = signal<LawyerFeeDto[]>([]);
  isLoadingFees = signal<boolean>(false);

  isSubmitting = signal<boolean>(false);
  submitError = signal<string | null>(null);

  selectedFiles = signal<File[]>([]);
  fileError = signal<string | null>(null);
  isDragging = signal<boolean>(false);

 consultationTypes: ConsultationTypeOption[] = [
    { id: 0, name: 'استشارة مكتوبة', icon: 'bi-file-earmark-text' },
    { id: 1, name: 'مكالمة هاتفية', icon: 'bi-telephone' },
    { id: 2, name: 'اجتماع شخصي', icon: 'bi-people' },
    { id: 3, name: 'فيديو كول', icon: 'bi-camera-video' },
  ];

  selectedFee = computed<LawyerFeeDto | null>(() => {
    const typeId = Number(this.consultationForm?.get('type')?.value);
    if (typeId === undefined || Number.isNaN(typeId)) return null;
    return this.lawyerFees().find((f) => f.type === typeId) ?? null;
  });

  ngOnInit(): void {
    this.initForm();

    const lawyerIdFromRoute = this.route.snapshot.paramMap.get('lawyerId');
    if (lawyerIdFromRoute) {
      this.lawyerId.set(lawyerIdFromRoute);
      this.loadLawyer(lawyerIdFromRoute);
      this.loadFees(lawyerIdFromRoute);
    }
  }

  private initForm(): void {
    this.consultationForm = this.fb.group({
      type: [null, Validators.required],
      description: ['', [Validators.required, Validators.minLength(10)]],
      preferredDate: ['', Validators.required],
      fullName: ['', Validators.required],
      phone: ['', [Validators.required, Validators.pattern(/^01[0125][0-9]{8}$/)]],
      email: ['', [Validators.required, Validators.email]],
      address: ['', Validators.required],
    });
  }

  private loadLawyer(lawyerId: string): void {
    this.isLoadingLawyer.set(true);
    this.lawyerLoadError.set(false);

    this.consultationService.getLawyerById(lawyerId).subscribe({
      next: (lawyer) => {
        this.isLoadingLawyer.set(false);
        this.resolveSpecializations(lawyer);
      },
      error: (err) => {
        console.error('تعذر تحميل بيانات المحامي:', err);
        this.isLoadingLawyer.set(false);
        this.lawyerLoadError.set(true);
        this.selectedLawyer.set(null);
      },
    });
  }

  private resolveSpecializations(lawyer: LawyerDetails): void {
    this.consultationService.getSpecializations().subscribe({
      next: (specs: SpecializationDto[]) => {
        this.selectedLawyer.set(lawyer);
        console.log(lawyer)
      },
      error: () => {
        this.selectedLawyer.set(lawyer);
      },
    });
  }

  private loadFees(lawyerId: string): void {
    this.isLoadingFees.set(true);
    this.consultationService.getLawyerFees(lawyerId).subscribe({
      next: (fees) => {
        this.lawyerFees.set(fees);
        this.isLoadingFees.set(false);
      },
      error: (err) => {
        console.error('تعذر تحميل رسوم الاستشارة:', err);
        this.lawyerFees.set([]);
        this.isLoadingFees.set(false);
      },
    });
  }

  getTypeLabel(type: number): string {
    return this.consultationTypes.find((t) => t.id === type)?.name ?? '—';
  }

  
  onFileInputChange(event: Event): void {
    const input = event.target as HTMLInputElement;
    if (input.files) {
      this.handleFiles(Array.from(input.files));
      input.value = '';
    }
  }

  onDrop(event: DragEvent): void {
    event.preventDefault();
    this.isDragging.set(false);
    if (event.dataTransfer?.files) {
      this.handleFiles(Array.from(event.dataTransfer.files));
    }
  }

  onDragOver(event: DragEvent): void {
    event.preventDefault();
    this.isDragging.set(true);
  }

  onDragLeave(): void {
    this.isDragging.set(false);
  }

  private handleFiles(files: File[]): void {
    this.fileError.set(null);
    const validFiles: File[] = [];

    for (const file of files) {
      const ext = file.name.split('.').pop()?.toLowerCase() ?? '';
      if (!ALLOWED_EXTENSIONS.includes(ext)) {
        this.fileError.set(`نوع الملف "${file.name}" غير مدعوم.`);
        continue;
      }
      if (file.size > MAX_FILE_SIZE_MB * 1024 * 1024) {
        this.fileError.set(`الملف "${file.name}" أكبر من ${MAX_FILE_SIZE_MB} ميجابايت.`);
        continue;
      }
      validFiles.push(file);
    }

    if (validFiles.length) {
      this.selectedFiles.update((current) => [...current, ...validFiles]);
    }
  }

  removeFile(index: number): void {
    this.selectedFiles.update((files) => files.filter((_, i) => i !== index));
  }

  formatFileSize(bytes: number): string {
    if (bytes < 1024) return `${bytes} بايت`;
    if (bytes < 1024 * 1024) return `${(bytes / 1024).toFixed(0)} كيلوبايت`;
    return `${(bytes / (1024 * 1024)).toFixed(1)} ميجابايت`;
  }

  
  onSubmit(): void {
    this.submitError.set(null);

    if (!this.lawyerId()) {
      this.submitError.set('تعذر تحديد المحامي، برجاء العودة واختيار محامٍ مرة أخرى.');
      return;
    }

    if (this.consultationForm.invalid) {
      this.consultationForm.markAllAsTouched();
      return;
    }

    const formValue = this.consultationForm.value;
    const preferredDateTime: string = formValue.preferredDate;
    const [datePart, timePart] = preferredDateTime ? preferredDateTime.split('T') : ['', ''];

    const formData = new FormData();
    formData.append('LawyerId', this.lawyerId());
    formData.append('Type', String(formValue.type));
    formData.append('Description', formValue.description);
    formData.append('PreferredDate', datePart || '');
    formData.append('PreferredTime', timePart || '');
    formData.append('FullName', formValue.fullName);
    formData.append('Phone', formValue.phone);
    formData.append('Email', formValue.email || '');
    formData.append('Address', formValue.address || '');

    this.selectedFiles().forEach((file) => {
      formData.append('Attachments', file, file.name);
    });

    this.isSubmitting.set(true);

    this.consultationService.addConsultation(formData).subscribe({
      next: (res: any) => {
        this.isSubmitting.set(false);
        const consultationId = res?.data ?? res?.id ?? null;

        this.router.navigate(['/client/consultation-loading'], {
          queryParams: {
            consultationId,
            lawyerId: this.lawyerId(),
            type: formValue.type,
          },
        });
      },
      error: (err) => {
        console.error('خطأ أثناء إرسال طلب الاستشارة:', err);
        this.isSubmitting.set(false);
        this.submitError.set('حدث خطأ أثناء إرسال طلب الاستشارة، برجاء المحاولة مرة أخرى.');
      },
    });
  }

  onCancel(): void {
    this.router.navigate(['/client/lawyers']);
  }
  readonly defaultAvatar = 'assets/images/lawyer.jpg';

getLawyerImage(): string {
  const lawyer = this.selectedLawyer();
  const rawUrl =  lawyer?.imageUrl;

  if (!rawUrl || rawUrl.trim() === '') {
    return this.defaultAvatar;
  }

  return rawUrl;
}

onImageError(event: Event): void {
  const imgElement = event.target as HTMLImageElement;
  imgElement.src = this.defaultAvatar;
}
}