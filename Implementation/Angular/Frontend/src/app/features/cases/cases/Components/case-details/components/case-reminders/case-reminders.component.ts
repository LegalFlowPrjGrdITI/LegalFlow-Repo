import { ChangeDetectionStrategy, Component, input, output } from '@angular/core';
import { CaseReminder, ReminderTone, Tone } from '../../models';

const TONE_MAP: Record<ReminderTone, Tone> = {
  urgent: 'danger',
  important: 'warning',
  normal: 'neutral',
  done: 'success',
};

@Component({
  selector: 'app-case-reminders',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './case-reminders.component.html',
  styleUrl: './case-reminders.component.scss',
})
export class CaseRemindersComponent {
  reminders = input.required<CaseReminder[]>();
  addReminder = output<void>();
  markRead = output<string>();

  badgeTone(tone: ReminderTone): Tone {
    return TONE_MAP[tone];
  }
}
