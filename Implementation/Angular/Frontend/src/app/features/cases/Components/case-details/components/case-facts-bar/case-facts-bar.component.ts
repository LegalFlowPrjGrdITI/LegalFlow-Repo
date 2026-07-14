import { ChangeDetectionStrategy, Component, computed, input } from '@angular/core';
import { CaseFacts } from '../../models';

@Component({
  selector: 'app-case-facts-bar',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './case-facts-bar.component.html',
  styleUrl: './case-facts-bar.component.scss',
})
export class CaseFactsBarComponent {
  facts = input.required<CaseFacts>();

  /** Always render a 5-dot gauge, filling `riskLevel` of them. */
  riskDots = computed(() => Array.from({ length: 5 }, (_, i) => i < this.facts().riskLevel));
}
