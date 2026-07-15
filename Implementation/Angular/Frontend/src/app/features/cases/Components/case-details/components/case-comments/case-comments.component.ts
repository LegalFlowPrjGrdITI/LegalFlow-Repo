import { ChangeDetectionStrategy, Component, input, output, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { CaseComment } from '../../models';

@Component({
  selector: 'app-case-comments',
  standalone: true,
  imports: [FormsModule],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './case-comments.component.html',
  styleUrl: './case-comments.component.scss',
})
export class CaseCommentsComponent {
  comments = input.required<CaseComment[]>();
  commentAdded = output<string>();

  draft = signal('');

  submit(): void {
    const value = this.draft().trim();
    if (!value) return;
    this.commentAdded.emit(value);
    this.draft.set('');
  }
}
