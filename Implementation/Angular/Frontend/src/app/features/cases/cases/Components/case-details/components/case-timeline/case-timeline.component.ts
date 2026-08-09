import { ChangeDetectionStrategy, Component, input, output } from '@angular/core';
import { CaseEvent } from '../../models';

@Component({
  selector: 'app-case-timeline',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './case-timeline.component.html',
  styleUrl: './case-timeline.component.scss',
})
export class CaseTimelineComponent {
  events = input.required<CaseEvent[]>();
  eventClick = output<CaseEvent>();
}
