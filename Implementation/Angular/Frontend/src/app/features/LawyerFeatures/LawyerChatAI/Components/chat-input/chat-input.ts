import {
  Component,
  ElementRef,
  EventEmitter,
  Output,
  ViewChild,
  inject,
  input,
} from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';

import { lucidePaperclip, lucideSendHorizontal, lucideTrash2 } from '@ng-icons/lucide';

import { CommonModule } from '@angular/common';
import { NgIcon, provideIcons } from '@ng-icons/core';
import { Button } from '../../../../../shared/ui/button/button';

export interface ChatInputEvent {
  question: string;
  file: File | null;
}

@Component({
  selector: 'app-chat-input',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, Button, NgIcon],
  providers: [
    provideIcons({
      lucidePaperclip,
      lucideSendHorizontal,
      lucideTrash2,
    }),
  ],
  templateUrl: './chat-input.html',
  styleUrl: './chat-input.css',
})
export class ChatInputComponent {
  private readonly fb = inject(FormBuilder);

  @ViewChild('fileInput')
  fileInput!: ElementRef<HTMLInputElement>;

  @Output()
  send = new EventEmitter<ChatInputEvent>();

  isLoading = input<boolean>(false);

  form = this.fb.group({
    question: ['', [Validators.minLength(2)]],
  });

  selectedFile: File | null = null;

  get questionControl() {
    return this.form.get('question');
  }

  get canSend(): boolean {
    const question = this.questionControl?.value?.trim() ?? '';

    return question.length > 0 || this.selectedFile !== null;
  }

  onFileSelected(event: Event): void {
    const input = event.target as HTMLInputElement;

    if (input.files?.length) {
      this.selectedFile = input.files[0];
    }
  }

  removeFile(): void {
    this.selectedFile = null;

    if (this.fileInput) {
      this.fileInput.nativeElement.value = '';
    }
  }

  submit(): void {
    if (!this.canSend) {
      return;
    }

    this.send.emit({
      question: this.questionControl?.value?.trim() ?? '',
      file: this.selectedFile,
    });

    this.form.reset();
    this.removeFile();
  }
}
