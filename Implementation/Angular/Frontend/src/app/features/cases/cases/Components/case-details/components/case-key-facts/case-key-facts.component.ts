import { ChangeDetectionStrategy, Component, input } from '@angular/core';
import { CaseKeyFact } from '../../models';

@Component({
  selector: 'app-case-key-facts',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './case-key-facts.component.html',
  styleUrl: './case-key-facts.component.scss',
})
export class CaseKeyFactsComponent {
  facts = input.required<CaseKeyFact[]>();
}
