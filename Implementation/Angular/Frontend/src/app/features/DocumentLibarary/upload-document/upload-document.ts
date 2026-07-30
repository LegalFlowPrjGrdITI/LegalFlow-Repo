import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';

export type FileType = 'pdf' | 'doc';
export type FileStatus = 'ready' | 'uploading' | 'paused';

export interface FileItem {
  id: number;
  name: string;
  size: string;
  type: FileType;
  status: FileStatus;
  progress: number;
  title: string;
  description: string;
  category: string;
  relatedCase: string;
  tags: string[];
  confidentiality: string;
}

export interface UploadedFile {
  name: string;
  size: string;
  time: string;
}

@Component({
  selector: 'app-upload-document',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './upload-document.html',
  styleUrl: './upload-document.css',
})
export class UploadDocument {
  // ==================== Options ====================
  readonly categoryOptions: string[] = ['عقد', 'مذكرة', 'تقرير', 'مراسلة', 'أخرى'];
  readonly caseOptions: string[] = [
    'قضية محمد أحمد',
    'قضية فاطمة علي',
    'قضية سالم خالد',
    'بدون قضية',
  ];
  readonly confidentialityOptions: string[] = ['عام', 'سري', 'سري للغاية'];

  private cardIdSeq = 1;
  isDragOver = false;

  // ==================== Demo data (matches the mock) ====================
  files: FileItem[] = [
    {
      id: this.cardIdSeq++,
      name: 'عقد_الشراء_محمد_أحمد.pdf',
      size: '2.3 MB',
      type: 'pdf',
      status: 'ready',
      progress: 85,
      title: 'عقد الشراء - محمد أحمد',
      description: '',
      category: 'عقد',
      relatedCase: 'قضية محمد أحمد',
      tags: ['عقد', 'شراء'],
      confidentiality: 'عام',
    },
    {
      id: this.cardIdSeq++,
      name: 'مذكرة_دفاع_شاملة.docx',
      size: '1.8 MB',
      type: 'doc',
      status: 'uploading',
      progress: 45,
      title: 'مذكرة دفاع شاملة',
      description: 'مذكرة دفاع شاملة تتضمن جميع الحجج القانونية',
      category: 'مذكرة',
      relatedCase: 'قضية فاطمة علي',
      tags: ['مذكرة', 'دفاع'],
      confidentiality: 'سري',
    },
  ];

  uploadedFiles: UploadedFile[] = [
    { name: 'صورة_الهوية_الوطنية.jpg', size: '3.2 MB', time: 'منذ دقيقتين' },
  ];

  showError = false;
  errorMessage = '';

  private progressTimers = new Map<number, ReturnType<typeof setInterval>>();

  // ==================== Helpers ====================
  trackById(_index: number, file: FileItem): number {
    return file.id;
  }

  private extType(name: string): FileType {
    const ext = name.split('.').pop()?.toLowerCase() ?? '';
    return ext === 'pdf' ? 'pdf' : 'doc';
  }

  private humanSize(bytes: number): string {
    if (bytes < 1024 * 1024) return (bytes / 1024).toFixed(0) + ' KB';
    return (bytes / (1024 * 1024)).toFixed(1) + ' MB';
  }

  // ==================== Dropzone / file input ====================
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
    if (event.dataTransfer?.files) {
      this.handleFiles(event.dataTransfer.files);
    }
  }

  onFileInputChange(event: Event): void {
    const input = event.target as HTMLInputElement;
    if (input.files) {
      this.handleFiles(input.files);
    }
    input.value = '';
  }

  openPicker(fileInput: HTMLInputElement): void {
    fileInput.click();
  }

  handleFiles(fileList: FileList): void {
    Array.from(fileList).forEach((f) => {
      if (f.size > 50 * 1024 * 1024) {
        this.triggerError(f.name);
        return;
      }
      const newFile: FileItem = {
        id: this.cardIdSeq++,
        name: f.name,
        size: this.humanSize(f.size),
        type: this.extType(f.name),
        status: 'uploading',
        progress: 0,
        title: f.name.replace(/\.[^/.]+$/, ''),
        description: '',
        category: this.categoryOptions[0],
        relatedCase: this.caseOptions[this.caseOptions.length - 1],
        tags: [],
        confidentiality: 'عام',
      };
      this.files.push(newFile);
      this.simulateProgress(newFile.id);
    });
  }

  // ==================== Progress simulation ====================
  simulateProgress(id: number): void {
    const timer = setInterval(() => {
      const file = this.files.find((f) => f.id === id);
      if (!file) {
        clearInterval(timer);
        this.progressTimers.delete(id);
        return;
      }
      file.progress = Math.min(100, file.progress + Math.round(Math.random() * 15) + 5);
      if (file.progress >= 100) {
        file.status = 'ready';
        clearInterval(timer);
        this.progressTimers.delete(id);
      }
    }, 500);
    this.progressTimers.set(id, timer);
  }

  uploadAll(): void {
    this.files.forEach((f) => {
      if (f.status !== 'ready') this.simulateProgress(f.id);
    });
  }

  // ==================== Card actions ====================
  removeTag(file: FileItem, tag: string): void {
    file.tags = file.tags.filter((t) => t !== tag);
  }

  deleteFile(id: number): void {
    const timer = this.progressTimers.get(id);
    if (timer) {
      clearInterval(timer);
      this.progressTimers.delete(id);
    }
    this.files = this.files.filter((f) => f.id !== id);
  }

  pauseFile(file: FileItem): void {
    file.status = 'paused';
    const timer = this.progressTimers.get(file.id);
    if (timer) {
      clearInterval(timer);
      this.progressTimers.delete(file.id);
    }
  }

  cancelAll(): void {
    if (confirm('هل تريد إلغاء عملية رفع المستندات؟')) {
      this.progressTimers.forEach((t) => clearInterval(t));
      this.progressTimers.clear();
      this.files = [];
    }
  }

  // ==================== Error banner ====================
  triggerError(fileName: string): void {
    this.errorMessage = `حجم الملف "${fileName}" يتجاوز الحد المسموح (50 MB) - فشل في رفع الملف`;
    this.showError = true;
  }

  closeError(): void {
    this.showError = false;
  }

  retryUpload(fileInput: HTMLInputElement): void {
    this.showError = false;
    this.openPicker(fileInput);
  }
}
