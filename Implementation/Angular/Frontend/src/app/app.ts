import { Component } from '@angular/core';
import { RouterOutlet } from '@angular/router';
<<<<<<< HEAD
import { Login } from "./features/auth/components/login/login";

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [RouterOutlet, Login],
=======
import { Login } from "./features/login/component/login";
import { DocumentPreview } from "./features/cases/Components/document-preview/document-preview";
import { ExportDocument } from "./features/cases/Components/export-document/export-document";

@Component({
  selector: 'app-root',
  imports: [RouterOutlet, Login, DocumentPreview, ExportDocument],
>>>>>>> main
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App {}
