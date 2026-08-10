import { Component, EventEmitter, input, Input, Output } from '@angular/core';
import { NgIcon, provideIcons } from '@ng-icons/core';
import { Button } from '../../../../../shared/ui/button/button';

import { lucideSquarePen } from '@ng-icons/lucide';

@Component({
  selector: 'app-chat-header',
  standalone: true,
  imports: [Button, NgIcon],
  providers: [
    provideIcons({
      lucideSquarePen,
    }),
  ],
  templateUrl: './chat-header.html',
  styleUrl: './chat-header.css',
})
export class ChatHeader {
  @Input() loading = false;

  @Output() newConversation = new EventEmitter<void>();

  @Output() toggleSidebar = new EventEmitter<void>();

  isLoading = input<boolean>(false);

  onNewConversation(): void {
    if (!this.loading) {
      this.newConversation.emit();
    }
  }

  onToggleSidebar(): void {
    this.toggleSidebar.emit();
  }
}
