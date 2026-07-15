import { ChangeDetectionStrategy, Component, input } from '@angular/core';

@Component({
  selector: 'app-case-summary',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './case-summary.component.html',
  styleUrl: './case-summary.component.scss',
})
export class CaseSummaryComponent {
  summary = input.required<string>();
}
