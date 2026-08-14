import { Component } from '@angular/core';
import { Router } from '@angular/router';
import { NgIcon, provideIcons } from '@ng-icons/core';
import { lucideLightbulb } from '@ng-icons/lucide';
import { SelectDraft } from '../../../../legal-copilot/components/select-draft/select-draft';
@Component({
  selector: 'app-ai-drafting',
  standalone: true,
  imports: [SelectDraft, NgIcon],
  providers: [
    provideIcons({
      lucideLightbulb,
    }),
  ],
  templateUrl: './ai-drafting.html',
  styleUrl: './ai-drafting.css',
})
export class AiDrafting {
  selectedFile: File | null = null;
  constructor(private router: Router) {}

  selectedTemplateId: string | null = null;
  selectedCategoryId: string | null = null;

  selectTemplate(id: string, catId: string): void {
    this.selectedTemplateId = id;
    this.selectedCategoryId = catId;
  }

  // next() {
  //   this.router.navigate(['/lawyer/legal-copilot/memo-writer',
  //     this.selectedTemplateId]);
  // }

  next(): void {
    if (!this.selectedTemplateId) return;

    this.router.navigate(['/lawyer/legal-copilot/memo-writer', this.selectedTemplateId], {
      queryParams: {
        categoryId: this.selectedCategoryId,
      },
    });
  }
  onFileSelected(event: Event): void {
    const input = event.target as HTMLInputElement;

    if (input.files?.length) {
      this.selectedFile = input.files[0];
    }
  }

  onDragOver(event: DragEvent): void {
    event.preventDefault();
  }

  onDrop(event: DragEvent): void {
    event.preventDefault();

    if (event.dataTransfer?.files.length) {
      this.selectedFile = event.dataTransfer.files[0];
    }
  }

  removeFile(event: Event): void {
    event.stopPropagation();

    this.selectedFile = null;
  }
}
