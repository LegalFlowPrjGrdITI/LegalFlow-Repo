import { ChangeDetectionStrategy, Component, input } from '@angular/core';
import { Breadcrumb } from '../../models';

@Component({
  selector: 'app-case-header',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './case-header.component.html',
  styleUrl: './case-header.component.scss',
})
export class CaseHeaderComponent {
  caseNumber = input.required<string>();
  title = input.required<string>();
  breadcrumbs = input.required<Breadcrumb[]>();
}
