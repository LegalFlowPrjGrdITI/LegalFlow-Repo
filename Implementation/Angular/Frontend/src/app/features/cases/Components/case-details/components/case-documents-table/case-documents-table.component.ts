// import { ChangeDetectionStrategy, Component, input, output } from '@angular/core';
// import { CaseDocument } from '../../models';

// @Component({
//   selector: 'app-case-documents-table',
//   standalone: true,
//   changeDetection: ChangeDetectionStrategy.OnPush,
//   templateUrl: './case-documents-table.component.html',
//   styleUrl: './case-documents-table.component.scss',
// })
// export class CaseDocumentsTableComponent {
//   documents = input.required<CaseDocument[]>();
//   addDocument = output<void>();
// }

import { ChangeDetectionStrategy, Component, input, output } from '@angular/core';
import { CaseDocument } from '../../models';

@Component({
  selector: 'app-case-documents-table',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './case-documents-table.component.html',
  styleUrl: './case-documents-table.component.scss',
})
export class CaseDocumentsTableComponent {
  documents = input.required<CaseDocument[]>();
  addDocument = output<void>();
  viewDocument = output<CaseDocument>();
  downloadDocument = output<CaseDocument>();
  deleteDocument = output<CaseDocument>();

  /**
   * Format ISO date string to readable format (e.g. "13 Aug 2026")
   */
  formatDate(isoDateString: string): string {
    if (!isoDateString) return '';

    try {
      const date = new Date(isoDateString);
      const day = date.getDate();
      const month = date.toLocaleDateString('en-US', { month: 'short' });
      const year = date.getFullYear();
      return `${day} ${month} ${year}`;
    } catch {
      return isoDateString;
    }
  }
}
