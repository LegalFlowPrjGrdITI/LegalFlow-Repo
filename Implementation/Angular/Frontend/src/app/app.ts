import { Component } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { Login } from "./features/login/component/login";
import { DocumentPreview } from "./features/cases/Components/document-preview/document-preview";
import { ExportDocument } from "./features/cases/Components/export-document/export-document";

@Component({
  selector: 'app-root',
  imports: [RouterOutlet, Login, DocumentPreview, ExportDocument],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App {}
