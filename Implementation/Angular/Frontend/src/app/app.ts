import { Component } from '@angular/core';
import { RouterOutlet } from '@angular/router';

import { Toast } from "./shared/ui/toast/toast";

import { DocumentPreview } from "./features/legal-copilot/components/document-preview/document-preview";
import { Spinner } from "./shared/components/spinner/spinner";
import { LawyerChatAI } from "./features/LawyerChatAI/lawyer-chat-ai/lawyer-chat-ai";

@Component({
  selector: 'app-root',
  standalone: true,

  imports: [RouterOutlet, Toast, DocumentPreview, Spinner, LawyerChatAI],

  templateUrl: './app.html',
  styleUrl: './app.css',
})
export class App {}
