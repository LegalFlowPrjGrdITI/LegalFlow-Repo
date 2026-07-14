import { ChangeDetectionStrategy, Component, input } from '@angular/core';
import { CaseParty } from '../../models';

@Component({
  selector: 'app-case-parties',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './case-parties.component.html',
  styleUrl: './case-parties.component.scss',
})
export class CasePartiesComponent {
  parties = input.required<CaseParty[]>();

  roleLabel(role: CaseParty['role']): string {
    return role === 'plaintiff' ? 'المدعي' : 'المدعى عليه';
  }
}
