// // import { ChangeDetectionStrategy, Component, computed, signal } from '@angular/core';

// // import { CaseHeaderComponent } from './components/case-header/case-header.component';
// // import { CaseSidebarActionsComponent } from './components/case-sidebar-actions/case-sidebar-actions.component';
// // import { CaseFactsBarComponent } from './components/case-facts-bar/case-facts-bar.component';
// // import { CaseTabsComponent } from './components/case-tabs/case-tabs.component';
// // import { CaseSummaryComponent } from './components/case-summary/case-summary.component';
// // import { CasePartiesComponent } from './components/case-parties/case-parties.component';
// // import { CaseKeyFactsComponent } from './components/case-key-facts/case-key-facts.component';
// // import { CaseDocumentsTableComponent } from './components/case-documents-table/case-documents-table.component';
// // import { CaseTimelineComponent } from './components/case-timeline/case-timeline.component';
// // import { CaseTasksComponent } from './components/case-tasks/case-tasks.component';
// // import { CaseRemindersComponent } from './components/case-reminders/case-reminders.component';
// // import { CaseCommentsComponent } from './components/case-comments/case-comments.component';

// // import {
// //   MOCK_CASE,
// //   MOCK_COMMENTS,
// //   MOCK_DOCUMENTS,
// //   MOCK_EVENTS,
// //   MOCK_KEY_FACTS,
// //   MOCK_PARTIES,
// //   MOCK_REMINDERS,
// //   MOCK_TABS,
// //   MOCK_TASKS,
// // } from './case-detail.mock-data';
// // import { CaseComment, CaseTask } from './models';

// // @Component({
// //   selector: 'app-case-detail',
// //   standalone: true,
// //   imports: [
// //     CaseHeaderComponent,
// //     CaseSidebarActionsComponent,
// //     CaseFactsBarComponent,
// //     CaseTabsComponent,
// //     CaseSummaryComponent,
// //     CasePartiesComponent,
// //     CaseKeyFactsComponent,
// //     CaseDocumentsTableComponent,
// //     CaseTimelineComponent,
// //     CaseTasksComponent,
// //     CaseRemindersComponent,
// //     CaseCommentsComponent,
// //   ],
// //   changeDetection: ChangeDetectionStrategy.OnPush,
// //   templateUrl: './case-detail.component.html',
// //   styleUrl: './case-detail.component.scss',
// // })
// // export class CaseDetailComponent {
// //   // In a real app these would come from a resolver / service call keyed by route param.
// //   caseData = signal(MOCK_CASE);
// //   parties = signal(MOCK_PARTIES);
// //   keyFacts = signal(MOCK_KEY_FACTS);
// //   documents = signal(MOCK_DOCUMENTS);
// //   events = signal(MOCK_EVENTS);
// //   tasks = signal<CaseTask[]>(MOCK_TASKS);
// //   reminders = signal(MOCK_REMINDERS);
// //   comments = signal<CaseComment[]>(MOCK_COMMENTS);
// //   tabs = MOCK_TABS;

// //   activeTabId = signal('overview');
// //   isOverview = computed(() => this.activeTabId() === 'overview');
// //   isDocuments = computed(() => this.activeTabId() === 'documents');
// //   isTimeline = computed(() => this.activeTabId() === 'timeline');
// //   isTasks = computed(() => this.activeTabId() === 'tasks');
// //   isReminders = computed(() => this.activeTabId() === 'reminders');
// //   isComments = computed(() => this.activeTabId() === 'comments');

// //   onQuickAction(actionId: string): void {
// //     // Wire these up to real upload/draft-memo/add-task/AI-consult flows.
// //     console.log('quick action:', actionId);
// //   }

// //   onToggleTask(taskId: string): void {
// //     this.tasks.update((current) =>
// //       current.map((t) => (t.id === taskId ? { ...t, done: !t.done } : t)),
// //     );
// //   }

// //   onCommentAdded(content: string): void {
// //     const newComment: CaseComment = {
// //       id: `c-${Date.now()}`,
// //       authorName: 'أنت',
// //       authorInitial: 'أ',
// //       role: 'associate_lawyer',
// //       roleLabel: 'محامية مساعدة',
// //       timeAgo: 'الآن',
// //       content,
// //       primaryActionLabel: 'رد',
// //     };
// //     this.comments.update((current) => [newComment, ...current]);
// //   }
// // }

// import { ChangeDetectionStrategy, Component, computed, inject, signal, OnInit } from '@angular/core';
// import { ActivatedRoute } from '@angular/router';
// import { forkJoin } from 'rxjs';

// import { CaseHeaderComponent } from './components/case-header/case-header.component';
// import { CaseSidebarActionsComponent } from './components/case-sidebar-actions/case-sidebar-actions.component';
// import { CaseFactsBarComponent } from './components/case-facts-bar/case-facts-bar.component';
// import { CaseTabsComponent } from './components/case-tabs/case-tabs.component';
// import { CaseSummaryComponent } from './components/case-summary/case-summary.component';
// import { CasePartiesComponent } from './components/case-parties/case-parties.component';
// import { CaseKeyFactsComponent } from './components/case-key-facts/case-key-facts.component';
// import { CaseDocumentsTableComponent } from './components/case-documents-table/case-documents-table.component';
// import { CaseTimelineComponent } from './components/case-timeline/case-timeline.component';
// import { CaseTasksComponent } from './components/case-tasks/case-tasks.component';
// import { CaseRemindersComponent } from './components/case-reminders/case-reminders.component';
// import { CaseCommentsComponent } from './components/case-comments/case-comments.component';

// import {
//   MOCK_COMMENTS,
//   MOCK_EVENTS,
//   MOCK_REMINDERS,
//   MOCK_TABS,
//   MOCK_TASKS,
// } from './case-detail.mock-data';
// import {
//   CaseComment,
//   CaseDetail,
//   CaseDocument,
//   CaseKeyFact,
//   CaseParty,
//   CaseTask,
//   PartyRole,
//   StatusBadge,
// } from './models';

// import { CaseService, CaseBasic, CaseDetails, CasePartyDto } from '../../../../core/services/case.service';
// import { DocumentService, CaseDocumentDto } from '../../../../core/services/document.service';

// // ---------------- Status/risk mapping (real backend enums) ----------------

// const STATUS_BADGE_MAP: Record<number, StatusBadge> = {
//   0: { label: 'مسودة', tone: 'neutral' },
//   1: { label: 'نشطة', tone: 'success' },
//   2: { label: 'مفتوحة', tone: 'neutral' },
//   3: { label: 'قيد التنفيذ', tone: 'warning' },
//   4: { label: 'مغلقة', tone: 'neutral' },
//   5: { label: 'مؤرشفة', tone: 'neutral' },
//   6: { label: 'مؤجلة', tone: 'warning' },
// };

// // riskLevel comes back inconsistently as English or Arabic across samples —
// // normalize both. TODO: confirm the full set of real values with backend.
// const RISK_DOT_MAP: Record<string, { level: number; label: string }> = {
//   high: { level: 5, label: 'عالية' },
//   'عالى': { level: 5, label: 'عالية' },
//   'عالي': { level: 5, label: 'عالية' },
//   medium: { level: 3, label: 'متوسطة' },
//   'متوسط': { level: 3, label: 'متوسطة' },
//   low: { level: 1, label: 'منخفضة' },
//   'منخفض': { level: 1, label: 'منخفضة' },
// };

// @Component({
//   selector: 'app-case-detail',
//   standalone: true,
//   imports: [
//     CaseHeaderComponent,
//     CaseSidebarActionsComponent,
//     CaseFactsBarComponent,
//     CaseTabsComponent,
//     CaseSummaryComponent,
//     CasePartiesComponent,
//     CaseKeyFactsComponent,
//     CaseDocumentsTableComponent,
//     CaseTimelineComponent,
//     CaseTasksComponent,
//     CaseRemindersComponent,
//     CaseCommentsComponent,
//   ],
//   changeDetection: ChangeDetectionStrategy.OnPush,
//   templateUrl: './case-detail.component.html',
//   styleUrl: './case-detail.component.scss',
// })
// export class CaseDetailComponent implements OnInit {

//   private route = inject(ActivatedRoute);
//   private caseService = inject(CaseService);
//   private documentService = inject(DocumentService);

//   caseId = signal<string>('');

//   // Real data — populated in ngOnInit
//   caseData = signal<CaseDetail | null>(null);
//   parties = signal<CaseParty[]>([]);
//   documents = signal<CaseDocument[]>([]);

//   // TODO: no backend endpoint yet for "الجلسة القادمة / موقع العقار / قيمة المطالبة"
//   // (claim + nextSession are always null in every sample response so far).
//   // Left empty until the backend populates these — empty state shown in template.
//   keyFacts = signal<CaseKeyFact[]>([]);

//   // Still mock — no backend endpoints exist for these yet
//   events = signal(MOCK_EVENTS);
//   tasks = signal<CaseTask[]>(MOCK_TASKS);
//   reminders = signal(MOCK_REMINDERS);
//   comments = signal<CaseComment[]>(MOCK_COMMENTS);
//   tabs = MOCK_TABS;

//   activeTabId = signal('overview');
//   isOverview = computed(() => this.activeTabId() === 'overview');
//   isDocuments = computed(() => this.activeTabId() === 'documents');
//   isTimeline = computed(() => this.activeTabId() === 'timeline');
//   isTasks = computed(() => this.activeTabId() === 'tasks');
//   isReminders = computed(() => this.activeTabId() === 'reminders');
//   isComments = computed(() => this.activeTabId() === 'comments');

//   ngOnInit(): void {

//     const id = this.route.snapshot.paramMap.get('id');

//     if (!id) {
//       console.error('No case id in route');
//       return;
//     }

//     this.caseId.set(id);
//     this.loadCaseData();
//     this.loadParties();
//     this.loadDocuments();
//   }

//   private loadCaseData(): void {

//     // Merge CaseBasic (has clientName) with CaseDetails (has courtName/claim/nextSession)
//     // since neither endpoint alone has everything the header/facts bar needs.
//     forkJoin({
//       basic: this.caseService.GetCaseById(this.caseId()),
//       details: this.caseService.GetCaseDetails(this.caseId()),
//     }).subscribe({
//       next: ({ basic, details }) => {
//         this.caseData.set(this.mapCaseData(basic.data, details.data));
//       },
//       error: (err) => console.error(err),
//     });
//   }

//   private loadParties(): void {
//     this.caseService.GetCasePartiesByCaseId(this.caseId()).subscribe({
//       next: (res) => this.parties.set(res.data.map(p => this.mapParty(p))),
//       error: (err) => console.error(err),
//     });
//   }

//   private loadDocuments(): void {
//     this.documentService.GetDocumentsByCaseId(this.caseId()).subscribe({
//       next: (res) => this.documents.set(res.data.map(d => this.mapDocument(d))),
//       error: (err) => console.error(err),
//     });
//   }

//   // ================================================================
//   // Mappers — real API DTOs -> UI component shapes
//   // ================================================================

//   private mapCaseData(basic: CaseBasic, details: CaseDetails): CaseDetail {

//     const risk = RISK_DOT_MAP[details.riskLevel] ?? { level: 0, label: details.riskLevel };

//     return {
//       caseNumber: details.number,
//       title: details.title,
//       breadcrumbs: [
//         { label: 'لوحة التحكم' },
//         { label: 'القضايا' },
//         { label: 'تفاصيل القضية' },
//       ],
//       facts: {
//         clientName: basic.clientName ?? '—',
//         caseType: details.type,
//         status: STATUS_BADGE_MAP[details.status] ?? { label: '—', tone: 'neutral' },
//         startDate: details.startDate,
//         courtName: details.courtName ?? '—',
//         riskLevel: risk.level,
//         riskLabel: risk.label,
//       },
//       summary: details.description || basic.description || '',
//     };
//   }

//   private mapParty(p: CasePartyDto): CaseParty {

//     const role: PartyRole = this.normalizePartyRole(p.role);

//     return {
//       id: p.id,
//       role,
//       name: p.name,
//       // TODO: backend doesn't send isCompany/idLabel/idNumber yet — defaulted.
//       isCompany: false,
//       idLabel: '',
//       idNumber: '',
//     };
//   }

//   // TODO: PartyRole only supports 'plaintiff' | 'defendant', but real roles
//   // include "قاضى" (judge) and "أطراف أخرى" (other parties). Non-matching
//   // roles currently fall back to 'defendant' for styling purposes only —
//   // widen PartyRole in models.ts if judges/other-parties need distinct styling.
//   private normalizePartyRole(role: string): PartyRole {
//     if (role.includes('مدعى عليه')) return 'defendant';
//     if (role.includes('مدعى')) return 'plaintiff';
//     return 'defendant';
//   }

//   private mapDocument(d: CaseDocumentDto): CaseDocument {

//     const status: StatusBadge = d.isConfidential
//       ? { label: 'سري', tone: 'danger' }
//       : { label: 'مرفوع', tone: 'success' }; // TODO: no real review-status field exists yet

//     return {
//       id: d.id,
//       name: d.fileName,
//       type: d.fileType || '—', // TODO: backend currently sends "" for every document
//       uploadDate: d.createdAt,
//       status,
//     };
//   }

//   // ================================================================
//   // Quick actions / event handlers
//   // ================================================================

//   onQuickAction(actionId: string): void {
//     // TODO: wire to real upload/draft-memo/add-task/AI-consult flows.
//     console.log('quick action:', actionId);
//   }

//   onToggleTask(taskId: string): void {
//     this.tasks.update((current) =>
//       current.map((t) => (t.id === taskId ? { ...t, done: !t.done } : t)),
//     );
//   }

//   onCommentAdded(content: string): void {
//     const newComment: CaseComment = {
//       id: `c-${Date.now()}`,
//       authorName: 'أنت',
//       authorInitial: 'أ',
//       role: 'associate_lawyer',
//       roleLabel: 'محامية مساعدة',
//       timeAgo: 'الآن',
//       content,
//       primaryActionLabel: 'رد',
//     };
//     this.comments.update((current) => [newComment, ...current]);
//   }
// }


import { ChangeDetectionStrategy, Component, computed, inject, signal, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { forkJoin } from 'rxjs';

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
  MOCK_COMMENTS,
  MOCK_TABS,
  MOCK_TASKS,
} from './case-detail.mock-data';
import {
  CaseComment,
  CaseDetail,
  CaseDocument,
  CaseEvent,
  CaseKeyFact,
  CaseParty,
  CaseReminder,
  CaseTask,
  PartyRole,
  ReminderTone,
  StatusBadge,
} from './models';

import { CaseService, CaseBasic, CaseDetails, CasePartyDto } from '../../../../core/services/case.service';
import { DocumentService, CaseDocumentDto, buildDocumentUrl } from '../../../../core/services/document.service';
import { CourtService } from '../../../../core/services/court.service';
import { ClaimService, ClaimDto } from '../../../../core/services/claim.service';
import { SessionService, SessionDto } from '../../../../core/services/session.service';
import {
  NOTIFICATION_EVENT_TYPE_LABEL,
  NotificationDto,
  NotificationEventType,
  NotificationReferenceType,
  NotificationService,
} from '../../../../core/services/notification.service';

// ---------------- Status/risk mapping (real backend enums) ----------------

const STATUS_BADGE_MAP: Record<number, StatusBadge> = {
  0: { label: 'مسودة', tone: 'neutral' },
  1: { label: 'نشطة', tone: 'success' },
  2: { label: 'مفتوحة', tone: 'neutral' },
  3: { label: 'قيد التنفيذ', tone: 'warning' },
  4: { label: 'مغلقة', tone: 'neutral' },
  5: { label: 'مؤرشفة', tone: 'neutral' },
  6: { label: 'مؤجلة', tone: 'warning' },
};

// riskLevel comes back inconsistently as English or Arabic across samples —
// normalize both. TODO: confirm the full set of real values with backend.
const RISK_DOT_MAP: Record<string, { level: number; label: string }> = {
  high: { level: 5, label: 'عالية' },
  'عالى': { level: 5, label: 'عالية' },
  'عالي': { level: 5, label: 'عالية' },
  medium: { level: 3, label: 'متوسطة' },
  'متوسط': { level: 3, label: 'متوسطة' },
  low: { level: 1, label: 'منخفضة' },
  'منخفض': { level: 1, label: 'منخفضة' },
};

const SESSION_STATUS_LABEL: Record<number, string> = {
  1: 'مجدولة',
  2: 'مكتملة',
  3: 'ملغاة',
  4: 'مؤجلة',
};

const SESSION_TYPE_LABEL: Record<number, string> = {
  1: 'جلسة محكمة',
  2: 'اجتماع عميل',
  3: 'استشارة',
  4: 'متابعة',
  5: 'أخرى',
};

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
export class CaseDetailComponent implements OnInit {

  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private caseService = inject(CaseService);
  private documentService = inject(DocumentService);
  private courtService = inject(CourtService);
  private claimService = inject(ClaimService);
  private sessionService = inject(SessionService);
  private notificationService = inject(NotificationService);

  caseId = signal<string>('');

  readonly sessionTypeLabels: Record<number, string | undefined> = SESSION_TYPE_LABEL;
  readonly sessionStatusLabels: Record<number, string | undefined> = SESSION_STATUS_LABEL;

  // Real data — populated in ngOnInit
  caseData = signal<CaseDetail | null>(null);
  parties = signal<CaseParty[]>([]);
  documents = signal<CaseDocument[]>([]);
  claim = signal<ClaimDto | null>(null);
  sessions = signal<SessionDto[]>([]);
  showClaimDetails = signal(false);
  selectedSession = signal<SessionDto | null>(null);

  keyFacts = signal<CaseKeyFact[]>([]);



  // ADD signals
showUploadPanel = signal(false);
uploadIsConfidential = signal(false);
uploadSelectedFile = signal<File | null>(null);
isUploading = signal(false);
uploadError = signal<string | null>(null);


  // Real — built from sessions() once loaded. Filing/notice/meeting-type
  // events (non-session) still have no backend source, so this only ever
  // shows session-derived entries for now.
  events = signal<CaseEvent[]>([]);

  // Still mock — no backend endpoints exist for these yet
  tasks = signal<CaseTask[]>(MOCK_TASKS);
  comments = signal<CaseComment[]>(MOCK_COMMENTS);
  tabs = MOCK_TABS;

  // Notifications (backend) — mapped into the reminders tab.
  notifications = signal<NotificationDto[]>([]);
  assignmentIds = signal<string[]>([]);
  reminders = computed<CaseReminder[]>(() => this.mapNotificationsToReminders());

  activeTabId = signal('overview');
  isOverview = computed(() => this.activeTabId() === 'overview');
  isDocuments = computed(() => this.activeTabId() === 'documents');
  isTimeline = computed(() => this.activeTabId() === 'timeline');
  isTasks = computed(() => this.activeTabId() === 'tasks');
  isReminders = computed(() => this.activeTabId() === 'reminders');
  isComments = computed(() => this.activeTabId() === 'comments');

  ngOnInit(): void {

    const id = this.route.snapshot.paramMap.get('id');

    if (!id) {
      console.error('No case id in route');
      return;
    }

    this.caseId.set(id);
    console.log(id)

    this.loadCaseData();
    this.loadParties();
    this.loadDocuments();
    this.loadCourt();
    this.loadClaim();
    this.loadSessions();
    this.loadNotifications();
  }

  private loadCaseData(): void {

    forkJoin({
      basic: this.caseService.GetCaseById(this.caseId()),
      details: this.caseService.GetCaseDetails(this.caseId()),
    }).subscribe({
      next: ({ basic, details }) => {
        this.caseData.set(this.mapCaseData(basic.data, details.data));
        console.log(basic.data);
        console.log(details.data);
      },
      error: (err) => console.error(err),
    });
  }

  private loadParties(): void {
    this.caseService.GetCasePartiesByCaseId(this.caseId()).subscribe({
      next: (res) => this.parties.set(res.data.map(p => this.mapParty(p))),
      error: (err) => console.error(err),
    });
  }

  private loadDocuments(): void {
    this.documentService.GetDocumentsByCaseId(this.caseId()).subscribe({
      next: (res) => this.documents.set(res.data.map(d => this.mapDocument(d))),
      error: (err) => console.error(err),
    });
  }

  private loadCourt(): void {

    this.courtService.GetCourtByCaseId(this.caseId()).subscribe({
      next: (res) => {
        // Merge court name/location into the facts bar once loaded, since
        // /details only reliably has courtName (sometimes null) and no location.
        this.caseData.update(current => current ? {
          ...current,
          facts: {
            ...current.facts,
            courtName: res.data.name ?? current.facts.courtName,
          },
        } : current);

        this.rebuildKeyFacts();
      },
      error: (err) => {
        // No court added yet for this case — not necessarily an error.
        console.error(err);
      },
    });
  }

  private loadClaim(): void {
    this.claimService.GetClaimByCaseId(this.caseId()).subscribe({
      next: (res) => {
        this.claim.set(res.data);
        this.rebuildKeyFacts();
      },
      error: (err) => {
        // No claim added yet for this case — not necessarily an error.
        console.error(err);
      },
    });
  }

  private loadSessions(): void {
    this.sessionService.GetSessionsByCaseId(this.caseId()).subscribe({
      next: (res) => {
        const sorted = [...res.data].sort((a, b) =>
          this.sessionStartTime(a) - this.sessionStartTime(b)
        );
        this.sessions.set(sorted);
        this.events.set(sorted.map(s => this.mapSessionToEvent(s)));
        this.rebuildKeyFacts();
      },
      error: (err) => console.error(err),
    });
  }

  private sessionStartTime(s: SessionDto): number {
    return new Date(s.startAt || s.date).getTime();
  }

  // ================================================================
  // Notifications -> reminders tab
  // ================================================================
  private loadNotifications(): void {
    forkJoin({
      notifications: this.notificationService.GetMyNotifications(),
      lawyers: this.caseService.GetAssignedLawyersByCaseId(this.caseId()),
      clients: this.caseService.GetAssignedClientsByCaseId(this.caseId()),
    }).subscribe({
      next: ({ notifications, lawyers, clients }) => {
        this.notifications.set(notifications.data);
        this.assignmentIds.set([
          ...lawyers.data.map(a => a.assignmentId),
          ...clients.data.map(a => a.assignmentId),
        ]);
      },
      error: (err) => console.error(err),
    });
  }

  onMarkReminderRead(id: string): void {
    const target = this.notifications().find(n => n.id === id);
    if (!target || target.isRead) return;

    this.notificationService.MarkAsRead(id).subscribe({
      next: () => {
        this.notifications.update(list =>
          list.map(n => (n.id === id ? { ...n, isRead: true } : n)),
        );
      },
      error: (err) => console.error(err),
    });
  }

  private mapNotificationsToReminders(): CaseReminder[] {
    const caseId = this.caseId().toLowerCase();
    const sessionIds = new Set(this.sessions().map(s => s.id.toLowerCase()));
    const assignmentIds = new Set(this.assignmentIds().map(id => id.toLowerCase()));
    const documentIds = new Set(this.documents().map(d => d.id.toLowerCase()));

    return this.notifications()
      .filter(n => this.isNotificationForCase(n, caseId, sessionIds, assignmentIds, documentIds))
      .sort((a, b) => new Date(b.createdAt).getTime() - new Date(a.createdAt).getTime())
      .map(n => this.mapNotificationToReminder(n));
  }

  private isNotificationForCase(
    n: NotificationDto,
    caseId: string,
    sessionIds: Set<string>,
    assignmentIds: Set<string>,
    documentIds: Set<string>,
  ): boolean {
    if (!n.referenceId) return false;
    const referenceId = n.referenceId.toLowerCase();
    switch (n.referenceType) {
      case NotificationReferenceType.Case:
        return referenceId === caseId;
      case NotificationReferenceType.Session:
        return sessionIds.has(referenceId);
      case NotificationReferenceType.CaseAssignment:
        return assignmentIds.has(referenceId);
      case NotificationReferenceType.Document:
        return documentIds.has(referenceId);
      default:
        return false;
    }
  }

  private mapNotificationToReminder(n: NotificationDto): CaseReminder {
    const unreadTone: ReminderTone =
      n.eventType === NotificationEventType.CaseAssignmentRequest ||
      n.eventType === NotificationEventType.SessionReminder
        ? 'urgent'
        : 'important';

    return {
      id: n.id,
      title: n.title,
      description: n.body,
      tone: n.isRead ? 'done' : unreadTone,
      toneLabel: n.isRead ? 'مقروء' : NOTIFICATION_EVENT_TYPE_LABEL[n.eventType] ?? 'إشعار',
      icon: this.reminderIcon(n.referenceType),
      dateLabel: this.formatReminderDate(n.createdAt),
      noteLabel: n.isRead ? 'تم الاطلاع على هذا الإشعار' : 'إشعار غير مقروء',
      isRead: n.isRead,
    };
  }

  private reminderIcon(referenceType: number): 'calendar' | 'document' | 'phone' | 'check' {
    switch (referenceType) {
      case NotificationReferenceType.Session:
        return 'calendar';
      case NotificationReferenceType.CaseAssignment:
        return 'phone';
      default:
        return 'document';
    }
  }

  formatReminderDate(dateStr: string): string {
    return new Date(dateStr).toLocaleString('ar-EG', {
      year: 'numeric',
      month: 'long',
      day: 'numeric',
      hour: '2-digit',
      minute: '2-digit',
    });
  }


  // ============================
  // upload files
  // ============================
  onOpenUploadPanel(): void {
  this.showUploadPanel.set(true);
  this.uploadError.set(null);
}

onCloseUploadPanel(): void {
  this.showUploadPanel.set(false);
  this.uploadSelectedFile.set(null);
  this.uploadIsConfidential.set(false);
  this.uploadError.set(null);
}

onFileSelected(event: Event): void {
  const input = event.target as HTMLInputElement;
  const file = input.files?.[0] ?? null;
  this.uploadSelectedFile.set(file);
}

onConfirmUpload(): void {

  const file = this.uploadSelectedFile();

  if (!file) {
    this.uploadError.set('يرجى اختيار ملف أولاً');
    return;
  }

  this.isUploading.set(true);
  this.uploadError.set(null);

  this.documentService.UploadDocument({
    caseId: this.caseId(),
    file,
    isConfidential: this.uploadIsConfidential(),
  }).subscribe({
    next: () => {
      this.isUploading.set(false);
      this.onCloseUploadPanel();
      this.reloadDocuments();
    },
    error: (err) => {
      this.isUploading.set(false);
      this.uploadError.set('حدث خطأ أثناء رفع المستند');
      console.error(err);
    },
  });
}

private reloadDocuments(): void {
  this.documentService.GetDocumentsByCaseId(this.caseId()).subscribe({
    next: (res) => this.documents.set(res.data.map(d => this.mapDocument(d))),
    error: (err) => console.error(err),
  });
}

  // ================================================================
  // Session details popup
  // ================================================================
  openSessionDetails(event: CaseEvent): void {
    const session = this.sessions().find(s => s.id === event.id) ?? null;
    this.selectedSession.set(session);
  }

  closeSessionDetails(): void {
    this.selectedSession.set(null);
  }

  formatSessionDate(dateStr: string): string {
    return new Date(dateStr).toLocaleDateString('ar-EG', {
      year: 'numeric',
      month: 'long',
      day: 'numeric',
    });
  }

  formatSessionTime(dateStr: string): string {
    return new Date(dateStr).toLocaleTimeString('ar-EG', {
      hour: '2-digit',
      minute: '2-digit',
    });
  }

  // ================================================================
  // keyFacts is derived from claim + sessions once each loads.
  // Property location still has no backend source anywhere.
  // ================================================================
  private rebuildKeyFacts(): void {

    const facts: CaseKeyFact[] = [];

    // Claim details are shown in their own dedicated card on the overview tab —
    // keeping just the upcoming-session quick fact here avoids duplication.
    const now = Date.now();
    const upcoming = this.sessions()
      .filter(s => this.sessionStartTime(s) >= now)
      .sort((a, b) => this.sessionStartTime(a) - this.sessionStartTime(b))[0];
    if (upcoming) {
      const startLabel = upcoming.startAt
        ? `${this.formatSessionDate(upcoming.startAt)} ${this.formatSessionTime(upcoming.startAt)}`
        : this.formatSessionDate(upcoming.date);
      facts.push({
        label: 'الجلسة القادمة',
        value: startLabel,
        subValue: upcoming.title || SESSION_TYPE_LABEL[upcoming.type] || '',
        icon: 'calendar',
      });
    }

    // TODO: property location has no backend field anywhere yet.

    this.keyFacts.set(facts);
  }

  // ================================================================
  // Mappers — real API DTOs -> UI component shapes
  // ================================================================

  private mapCaseData(basic: CaseBasic, details: CaseDetails): CaseDetail {

    const risk = RISK_DOT_MAP[details.riskLevel] ?? { level: 0, label: details.riskLevel };

    return {
      caseNumber: details.number,
      title: details.title,
      breadcrumbs: [
        { label: 'لوحة التحكم' },
        { label: 'القضايا' },
        { label: 'تفاصيل القضية' },
      ],
      facts: {
        clientName: basic.clientName ?? '—',
        caseType: details.type,
        status: STATUS_BADGE_MAP[details.status] ?? { label: '—', tone: 'neutral' },
        startDate: details.startDate,
        courtName: details.courtName ?? '—', // may be overwritten by loadCourt() once it resolves
        riskLevel: risk.level,
        riskLabel: risk.label,
      },
      summary: details.description || basic.description || '',
    };
  }

  private mapParty(p: CasePartyDto): CaseParty {

    const role: PartyRole = this.normalizePartyRole(p.role);

    return {
      id: p.id,
      role,
      name: p.name,
      // TODO: backend doesn't send isCompany/idLabel/idNumber yet — defaulted.
      isCompany: false,
      idLabel: '',
      idNumber: '',
    };
  }

  // TODO: PartyRole only supports 'plaintiff' | 'defendant', but real roles
  // include "قاضى" (judge) and "أطراف أخرى" (other parties). Non-matching
  // roles currently fall back to 'defendant' for styling purposes only —
  // widen PartyRole in models.ts if judges/other-parties need distinct styling.
  private normalizePartyRole(role: string): PartyRole {
    if (role.includes('مدعى عليه')) return 'defendant';
    if (role.includes('مدعى')) return 'plaintiff';
    return 'defendant';
  }

  

  private mapDocument(d: CaseDocumentDto): CaseDocument {

  const status: StatusBadge = d.isConfidential
    ? { label: 'سري', tone: 'danger' }
    : { label: 'مرفوع', tone: 'success' };

  return {
    id: d.id,
    name: d.fileName,
    type: d.fileType || '—',
    uploadDate: d.createdAt,
    status,
    filePath: d.filePath,
  };
}

  private mapSessionToEvent(s: SessionDto): CaseEvent {

    const isUpcoming = this.sessionStartTime(s) >= Date.now();

    return {
      id: s.id,
      type: 'hearing', // TODO: SessionType could map to different TimelineEventType values if desired
      title: s.title || SESSION_TYPE_LABEL[s.type] || 'جلسة',
      date: s.date,
      description: s.notes || `${SESSION_STATUS_LABEL[s.status] ?? ''}${s.location ? ' — ' + s.location : ''}`,
      isUpcoming,
    };
  }

  // ================================================================
  // Document delete
  // ================================================================

  // onDeleteDocument(documentId: string): void {

  //   const confirmed = confirm('هل تريد حذف هذا المستند؟');
  //   if (!confirmed) return;

  //   this.documentService.DeleteDocument(documentId).subscribe({
  //     next: () => {
  //       this.documents.update(docs => docs.filter(d => d.id !== documentId));
  //     },
  //     error: (err) => {
  //       console.error(err);
  //       alert('حدث خطأ أثناء حذف المستند — تأكد من أن نقطة النهاية متاحة.');
  //     },
  //   });
  // }

  // AFTER
onDeleteDocument(doc: CaseDocument): void {

  const confirmed = confirm('هل تريد حذف هذا المستند؟');
  if (!confirmed) return;

  this.documentService.DeleteDocument(doc.id).subscribe({
    next: () => {
      this.documents.update(docs => docs.filter(d => d.id !== doc.id));
    },
    error: (err) => {
      console.error(err);
      alert('حدث خطأ أثناء حذف المستند — تأكد من أن نقطة النهاية متاحة.');
    },
  });
}


  onViewDocument(doc: CaseDocument): void {
  const url = buildDocumentUrl(doc.filePath);
  window.open(url, '_blank');
}

onDownloadDocument(doc: CaseDocument): void {

  const url = buildDocumentUrl(doc.filePath);

  const link = document.createElement('a');
  link.href = url;
  link.download = doc.name;
  link.click();
}


  // ================================================================
  // Quick actions / event handlers
  // ================================================================

  onQuickAction(actionId: string): void {
    switch (actionId) {
      case 'upload_document':
        this.onOpenUploadPanel();
        break;
      case 'draft_memo':
        this.router.navigate(['/documents']);
        break;
      case 'ai_consult':
        this.router.navigate(['/lawyerChatAI']);
        break;
      default:
        console.log('quick action:', actionId);
    }
  }

  onToggleTask(taskId: string): void {
    // TODO: no Task update endpoint yet — this only mutates local mock state.
    this.tasks.update((current) =>
      current.map((t) => (t.id === taskId ? { ...t, done: !t.done } : t)),
    );
  }

  onCommentAdded(content: string): void {
    // TODO: no Notes/comments endpoint yet — this only mutates local mock state.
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