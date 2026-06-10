import { Component, Output, EventEmitter } from '@angular/core';
import { CommonModule } from '@angular/common';
import {  faSolidCloudArrowUp } from '@ng-icons/font-awesome/solid';
import { provideIcons, NgIcon } from '@ng-icons/core';
import { faFolderOpen } from '@ng-icons/font-awesome/regular';

@Component({
  selector: 'app-file-upload',
  providers: [
     provideIcons({ faSolidCloudArrowUp,faFolderOpen}) 
  ],
  imports: [CommonModule, NgIcon],
  templateUrl: './file-upload.html',
  styleUrl: './file-upload.css',
})
export class FileUpload {
  @Output() filesSelected = new EventEmitter<File[]>();

  isDragOver = false;

  onDragOver(event: DragEvent) {
    event.preventDefault();
    this.isDragOver = true;
  }

  onDragLeave(event: DragEvent) {
    event.preventDefault();
    this.isDragOver = false;
  }

  onDrop(event: DragEvent) {
    event.preventDefault();
    this.isDragOver = false;
    
    const files = Array.from(event.dataTransfer?.files || []);
    if (files.length > 0) {
      this.filesSelected.emit(files);
    }
  }

  triggerFileInput(inputElement: HTMLInputElement,event?: Event) {
    if (event) event.stopPropagation();
    const fileInput = document.querySelector('input[type="file"]') as HTMLInputElement;
    fileInput?.click();
  }

  onFileSelected(event: Event) {
    const input = event.target as HTMLInputElement;
    const files = Array.from(input.files || []);
    if (files.length > 0) {
      this.filesSelected.emit(files);
    }
    // Reset input
    input.value = '';
  }
}
