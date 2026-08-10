import { Component, Input } from '@angular/core';
import { NgIcon, provideIcons } from '@ng-icons/core';
import { lucideFileText, lucideFolderOpen, lucideInbox, lucideSearch,lucideMessageSquare } from '@ng-icons/lucide';

@Component({
  selector: 'app-empty-state',
  standalone: true,
  imports: [NgIcon],
  providers: [
    provideIcons({
      lucideInbox,
      lucideFileText,
      lucideSearch,
      lucideFolderOpen,lucideMessageSquare
    }),
  ],
  templateUrl: './empty-state.html',
  styleUrl: './empty-state.css',
})
export class EmptyStateComponent {
  @Input()
  icon: 'lucideInbox' | 'lucideFileText' | 'lucideSearch' | 'lucideFolderOpen' | 'lucideMessageSquare' = 'lucideInbox';

  @Input()
  title = 'لا توجد بيانات';

  @Input()
  description = 'لا يوجد محتوى لعرضه حالياً.';
}
