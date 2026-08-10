import { ChangeDetectionStrategy, Component, input, output } from '@angular/core';
import { CaseTask, StatusBadge, TaskStatus } from '../../models';

const STATUS_BADGE: Record<TaskStatus, StatusBadge> = {
  completed: { label: 'مكتملة', tone: 'success' },
  in_progress: { label: 'قيد التنفيذ', tone: 'warning' },
  scheduled: { label: 'مجدولة', tone: 'neutral' },
};

@Component({
  selector: 'app-case-tasks',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './case-tasks.component.html',
  styleUrl: './case-tasks.component.scss',
})
export class CaseTasksComponent {
  tasks = input.required<CaseTask[]>();
  addTask = output<void>();
  toggleTask = output<string>();

  statusBadge(status: TaskStatus): StatusBadge {
    return STATUS_BADGE[status];
  }
}
