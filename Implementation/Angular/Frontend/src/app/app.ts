import { Component } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { DocumentPreview } from "./features/legal-copilot/components/document-preview/document-preview";

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [RouterOutlet, DocumentPreview],
  templateUrl: './app.html',
  styleUrl: './app.css',
})
export class App {}
