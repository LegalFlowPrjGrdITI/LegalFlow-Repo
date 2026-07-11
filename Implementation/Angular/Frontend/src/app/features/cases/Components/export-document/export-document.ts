import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Card } from "../../../../shared/ui/card/card";







@Component({
  selector: 'app-export-document',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    Card
],
  templateUrl: './export-document.html',
  styleUrl: './export-document.css',
})
export class ExportDocument {

  // ==========================================
  // Document Information
  // ==========================================

  document = {
    title: 'مذكرة دفاع',
    createdAt: '15 مارس 2024',
    words: 1247,
    pages: 3
  };

  // ==========================================
  // Options
  // ==========================================

  saveInLibrary = false;

  linkToCase = false;

  sendCopy = false;

  caseName = 'القضية رقم 123/2024 - أحمد محمد علي';

  // ==========================================
  // Actions
  // ==========================================

  downloadPdf(): void {

    console.log('Download PDF');

    // TODO
    // this.documentService.downloadPdf(id);

  }

  downloadWord(): void {

    console.log('Download Word');

    // TODO
    // this.documentService.downloadWord(id);

  }

  createNewDocument(): void {

    console.log('Create New Document');

    // Example:
    // this.router.navigate(['/documents/create']);

  }

  goDashboard(): void {

    console.log('Dashboard');

    // Example:
    // this.router.navigate(['/dashboard']);

  }

}