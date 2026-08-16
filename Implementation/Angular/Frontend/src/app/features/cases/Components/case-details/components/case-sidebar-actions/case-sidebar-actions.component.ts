import { ChangeDetectionStrategy, Component, output } from '@angular/core';

interface QuickAction {
  id: 'upload_document' | 'draft_memo' | 'add_task' | 'ai_consult';
  label: string;
  icon: string;
}

@Component({
  selector: 'app-case-sidebar-actions',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './case-sidebar-actions.component.html',
  styleUrl: './case-sidebar-actions.component.scss',
})
export class CaseSidebarActionsComponent {
  actionClicked = output<QuickAction['id']>();

  readonly actions: QuickAction[] = [
    { id: 'upload_document', label: 'رفع مستند جديد', icon: 'upload' },
    // { id: 'draft_memo', label: 'صياغة مذكرة', icon: 'memo' },
    // { id: 'add_task', label: 'إضافة مهمة', icon: 'plus_circle' },
    // { id: 'ai_consult', label: 'استشارة AI', icon: 'sparkle' },
  ];

  onAction(id: QuickAction['id']): void {
    this.actionClicked.emit(id);
  }
}
