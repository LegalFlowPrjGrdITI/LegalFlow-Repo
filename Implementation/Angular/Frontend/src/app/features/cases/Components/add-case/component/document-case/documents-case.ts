import { CommonModule } from '@angular/common';
import { Component, EventEmitter, Input, Output, signal } from '@angular/core';
import { FormGroup, ReactiveFormsModule } from '@angular/forms';

import { UiCardComponent } from '../../../../shared/ui-card/ui-card';
import { UiTipsCardComponent } from '../../../../shared/ui-tips-card/ui-tips-card';
import { UiCaseSummaryCardComponent } from '../../../../shared/ui-summary/ui-summary-card';
// import { UiCaseSummaryCardComponent } from '../../../../shared/ui-case-summary-card/ui-case-summary-card';

@Component({
  selector: 'app-documents',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    UiCardComponent,
    UiTipsCardComponent,
    UiCaseSummaryCardComponent
  ],
  templateUrl: './documents-case.html',
  styleUrl: './documents-case.css'
})
export class DocumentsComponent {

  @Input({ required: true })
  documentsForm!: FormGroup;

  @Input({ required: true })
  basicInformationForm!: FormGroup;

  @Input({ required: true })
  clientInformationForm!: FormGroup;

  @Output()
  filesChange = new EventEmitter<File[]>();

  // uploadedFiles: File[] = [];
  uploadedFiles = signal<File[]>([]);

  tips = [

    'قم برفع المستندات بصيغة PDF أو Word.',

    'تأكد من وضوح الملفات.',

    'يمكنك إضافة أكثر من مستند.'

  ];

  onFilesSelected(event: Event) {

    const input = event.target as HTMLInputElement;

    if (!input.files) return;

    // this.uploadedFiles.push(...Array.from(input.files));
    this.uploadedFiles.update(files => [
              ...files,
              ...Array.from(input.files ?? [])
                ]);

       this.documentsForm.patchValue({
    documents: [...this.uploadedFiles()]
  });

       this.filesChange.emit([...this.uploadedFiles()]);

  }

  remove(index: number) {

    this.uploadedFiles.update(files =>
    files.filter((_, i) => i !== index)
  );

  this.documentsForm.patchValue({
    documents: [...this.uploadedFiles()]})

    this.filesChange.emit([...this.uploadedFiles()]);

    // this.uploadedFiles.update(files => files.filter((_, i) => i !== index));

  }

}