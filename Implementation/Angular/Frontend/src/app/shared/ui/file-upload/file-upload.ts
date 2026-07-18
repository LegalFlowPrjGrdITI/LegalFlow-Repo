import { Component, EventEmitter, Input, Output } from '@angular/core';
import { CommonModule } from '@angular/common';
import { NgIcon, provideIcons } from '@ng-icons/core';
import {
  lucideUpload,
  lucideFileText,
  lucideImage,
  lucideFile,
  lucideTrash2,
} from '@ng-icons/lucide';

export interface UploadedFileItem {
  file: File;
  icon: 'lucideFileText' | 'lucideImage' | 'lucideFile';
}

@Component({
  selector: 'app-file-upload',
  providers: [
    provideIcons({ lucideUpload, lucideFileText, lucideImage, lucideFile, lucideTrash2 }),
  ],
  imports: [CommonModule, NgIcon],
  templateUrl: './file-upload.html',
  styleUrl: './file-upload.css',
})
export class FileUpload {
  @Input() hint = 'يدعم ملفات PDF، Word، الصور (حتى 10 ميجا لكل ملف)';
  @Output() filesSelected = new EventEmitter<File[]>();
  @Input() validation: any;
  isDragOver = false;
  uploadedFiles: UploadedFileItem[] = [];

  onDragOver(event: DragEvent): void {
    event.preventDefault();
    this.isDragOver = true;
  }

  onDragLeave(event: DragEvent): void {
    event.preventDefault();
    this.isDragOver = false;
  }

  onDrop(event: DragEvent): void {
    event.preventDefault();
    this.isDragOver = false;
    this.addFiles(Array.from(event.dataTransfer?.files || []));
  }

  triggerFileInput(inputElement: HTMLInputElement, event?: Event): void {
    if (event) event.stopPropagation();
    inputElement.click();
  }

  onFileSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    this.addFiles(Array.from(input.files || []));
    input.value = '';
  }

  removeFile(index: number): void {
    this.uploadedFiles.splice(index, 1);
    this.emitChange();
  }

  formatSize(bytes: number): string {
    const mb = bytes / (1024 * 1024);
    return mb >= 1 ? `${mb.toFixed(1)} ميجا` : `${(bytes / 1024).toFixed(0)} كيلوبايت`;
  }
  // private addFiles(files: File[]): void {
  //   if (!files.length) return;

  //   const maxBytes = this.validation?.maxFileSizeMB
  //     ? this.validation.maxFileSizeMB * 1024 * 1024
  //     : null;

  //   const validFiles = files.filter((file) => {
  //     if (maxBytes && file.size > maxBytes) {
  //       console.warn(`الملف ${file.name} يتخطى الحجم المسموح به`);
  //       return false;
  //     }
  //     return true;
  //   });

  //   if (!validFiles.length) return;

  //   const newItems = validFiles.map((file) => ({ file, icon: this.getIconFor(file) }));
  //   this.uploadedFiles = [...this.uploadedFiles, ...newItems];
  //   this.emitChange();
  // }
  private addFiles(files: File[]): void {
  if (!files.length) return;

  const newItems = files.map((file) => ({ file, icon: this.getIconFor(file) }));
  this.uploadedFiles = [...this.uploadedFiles, ...newItems]; 
  
  this.emitChange();
}

  private getIconFor(file: File): UploadedFileItem['icon'] {
    if (file.type.startsWith('image/')) return 'lucideImage';
    if (
      file.type === 'application/pdf' ||
      file.name.endsWith('.doc') ||
      file.name.endsWith('.docx')
    ) {
      return 'lucideFileText';
    }
    return 'lucideFile';
  }

  private emitChange(): void {
    this.filesSelected.emit(this.uploadedFiles.map((item) => item.file));
  }
}
