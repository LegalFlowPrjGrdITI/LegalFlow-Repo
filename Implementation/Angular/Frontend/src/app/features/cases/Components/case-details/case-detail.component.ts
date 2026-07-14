import { ChangeDetectionStrategy, Component, computed, signal } from '@angular/core';

import { CaseHeaderComponent } from './components/case-header/case-header.component';
import { CaseSidebarActionsComponent } from './components/case-sidebar-actions/case-sidebar-actions.component';
import { CaseFactsBarComponent } from './components/case-facts-bar/case-facts-bar.component';
import { CaseTabsComponent } from './components/case-tabs/case-tabs.component';
import { CaseSummaryComponent } from './components/case-summary/case-summary.component';
import { CasePartiesComponent } from './components/case-parties/case-parties.component';
import { CaseKeyFactsComponent } from './components/case-key-facts/case-key-facts.component';
import { CaseDocumentsTableComponent } from './components/case-documents-table/case-documents-table.component';
import { CaseTimelineComponent } from './components/case-timeline/case-timeline.component';
import { CaseTasksComponent } from './components/case-tasks/case-tasks.component';
import { CaseRemindersComponent } from './components/case-reminders/case-reminders.component';
import { CaseCommentsComponent } from './components/case-comments/case-comments.component';

import {
  MOCK_CASE,
  MOCK_COMMENTS,
  MOCK_DOCUMENTS,
  MOCK_EVENTS,
  MOCK_KEY_FACTS,
  MOCK_PARTIES,
  MOCK_REMINDERS,
  MOCK_TABS,
  MOCK_TASKS,
} from './case-detail.mock-data';
import { CaseComment, CaseTask } from './models';

@Component({
  selector: 'app-case-detail',
  standalone: true,
  imports: [
    CaseHeaderComponent,
    CaseSidebarActionsComponent,
    CaseFactsBarComponent,
    CaseTabsComponent,
    CaseSummaryComponent,
    CasePartiesComponent,
    CaseKeyFactsComponent,
    CaseDocumentsTableComponent,
    CaseTimelineComponent,
    CaseTasksComponent,
    CaseRemindersComponent,
    CaseCommentsComponent,
  ],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './case-detail.component.html',
  styleUrl: './case-detail.component.scss',
})
export class CaseDetailComponent {
  // In a real app these would come from a resolver / service call keyed by route param.
  caseData = signal(MOCK_CASE);
  parties = signal(MOCK_PARTIES);
  keyFacts = signal(MOCK_KEY_FACTS);
  documents = signal(MOCK_DOCUMENTS);
  events = signal(MOCK_EVENTS);
  tasks = signal<CaseTask[]>(MOCK_TASKS);
  reminders = signal(MOCK_REMINDERS);
  comments = signal<CaseComment[]>(MOCK_COMMENTS);
  tabs = MOCK_TABS;

  activeTabId = signal('overview');
  isOverview = computed(() => this.activeTabId() === 'overview');
  isDocuments = computed(() => this.activeTabId() === 'documents');
  isTimeline = computed(() => this.activeTabId() === 'timeline');
  isTasks = computed(() => this.activeTabId() === 'tasks');
  isReminders = computed(() => this.activeTabId() === 'reminders');
  isComments = computed(() => this.activeTabId() === 'comments');

  onQuickAction(actionId: string): void {
    // Wire these up to real upload/draft-memo/add-task/AI-consult flows.
    console.log('quick action:', actionId);
  }

  onToggleTask(taskId: string): void {
    this.tasks.update((current) =>
      current.map((t) => (t.id === taskId ? { ...t, done: !t.done } : t)),
    );
  }

  onCommentAdded(content: string): void {
    const newComment: CaseComment = {
      id: `c-${Date.now()}`,
      authorName: 'أنت',
      authorInitial: 'أ',
      role: 'associate_lawyer',
      roleLabel: 'محامية مساعدة',
      timeAgo: 'الآن',
      content,
      primaryActionLabel: 'رد',
    };
    this.comments.update((current) => [newComment, ...current]);
  }
}
