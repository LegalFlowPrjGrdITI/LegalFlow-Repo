import { Component } from '@angular/core';
import { Router } from '@angular/router';
import { SelectDraft } from "../../../legal-copilot/components/select-draft/select-draft";

@Component({
  selector: 'app-ai-drafting',
  standalone: true,
  imports: [SelectDraft],
  templateUrl: './ai-drafting.html',
  styleUrl: './ai-drafting.css'
})
export class AiDrafting {

  selectedFile: File | null = null;
  constructor(private router: Router) {}

  selectedTemplateId : string | null = null;

  selectTemplate(id: string): void {
  this.selectedTemplateId = id;
}

  next() {
    this.router.navigate([
      '/legal-copilot/memo-writer',
      this.selectedTemplateId
    ]);
  }

  onFileSelected(event: Event): void {

  const input = event.target as HTMLInputElement;

  if(input.files?.length){

    this.selectedFile = input.files[0];

  }

}

onDragOver(event: DragEvent): void {

  event.preventDefault();

}

onDrop(event: DragEvent): void {

  event.preventDefault();

  if(event.dataTransfer?.files.length){

    this.selectedFile = event.dataTransfer.files[0];

  }

}

removeFile(event: Event): void {

  event.stopPropagation();

  this.selectedFile = null;

}

}