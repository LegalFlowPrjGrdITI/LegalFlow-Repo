import { ChangeDetectionStrategy, Component, input, model } from '@angular/core';
import { CaseTab } from '../../models';

@Component({
  selector: 'app-case-tabs',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './case-tabs.component.html',
  styleUrl: './case-tabs.component.scss',
})
export class CaseTabsComponent {
  tabs = input.required<CaseTab[]>();
  activeTabId = model.required<string>();

  selectTab(id: string): void {
    this.activeTabId.set(id);
  }
}
