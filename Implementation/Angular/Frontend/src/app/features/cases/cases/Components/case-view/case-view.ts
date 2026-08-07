// // import { Component, inject, signal, OnInit } from '@angular/core';
// // import { CommonModule } from '@angular/common';
// // import { ActivatedRoute } from '@angular/router';

// // import { CaseDetailService } from '../../../../core/services/case-details..service';  
// // import { CaseService } from '../../../../core/services/case.service';
// // import { DocumentService } from '../../../../core/services/document.service';

// // import {
// //   CaseDetail,
// //   CasePartyItem,
// //   CaseDocumentItem,
// //   CaseTimelineEvent,
// //   CaseTaskItem,
// //   CaseReminderItem,
// //   CaseNoteItem
// // } from '../../../../core/services/case-details..service';

// // type TabKey = 'overview' | 'documents' | 'timeline' | 'tasks' | 'reminders' | 'notes';

// // @Component({
// //   selector: 'app-case-detail',
// //   standalone: true,
// //   imports: [CommonModule],
// //   templateUrl: './case-view.html',
// //   styleUrl: './case-view.css'
// // })
// // export class CaseDetailComponent implements OnInit {

// //   private route = inject(ActivatedRoute);

// //   // Existing, working services
// //   private caseService = inject(CaseService);
// //   private documentService = inject(DocumentService);

// //   // Stub-only service for unbuilt features
// //   private caseDetailService = inject(CaseDetailService);

// //   caseId = signal<string>('');
// //   activeTab = signal<TabKey>('overview');

// //   tabs: { key: TabKey; label: string }[] = [
// //     { key: 'overview', label: 'نظرة عامة' },
// //     { key: 'documents', label: 'المستندات' },
// //     { key: 'timeline', label: 'الجدول الزمني' },
// //     { key: 'tasks', label: 'المهام' },
// //     { key: 'reminders', label: 'التذكيرات' },
// //     { key: 'notes', label: 'المحادثات' }
// //   ];

// //   case = signal<CaseDetail | null>(null);
// //   parties = signal<CasePartyItem[]>([]);
// //   documents = signal<CaseDocumentItem[]>([]);
// //   timeline = signal<CaseTimelineEvent[]>([]);
// //   tasks = signal<CaseTaskItem[]>([]);
// //   reminders = signal<CaseReminderItem[]>([]);
// //   notes = signal<CaseNoteItem[]>([]);

// //   isLoadingCase = signal(false);
// //   loadedTabs = new Set<TabKey>();

// //   aiQuestion = signal('');
// //   newNoteContent = signal('');

// //   ngOnInit(): void {

// //     const id = this.route.snapshot.paramMap.get('id');

// //     if (!id) {
// //       console.error('No case id in route');
// //       return;
// //     }

// //     this.caseId.set(id);
// //     this.loadCase();
// //     this.loadTabData('overview');
// //   }

// //   private loadCase(): void {

// //     this.isLoadingCase.set(true);

// //     // TODO: GetCaseById is a stub in CaseDetailService (no Case/{id} endpoint yet).
// //     // Once that endpoint exists, move GetCaseById into CaseService and swap this call.
// //     this.caseDetailService.GetCaseById(this.caseId()).subscribe({
// //       next: (data) => {
// //         this.isLoadingCase.set(false);
// //         this.case.set(data);
// //       },
// //       error: () => {
// //         this.isLoadingCase.set(false);
// //       }
// //     });
// //   }

// //   setTab(tab: TabKey): void {
// //     this.activeTab.set(tab);
// //     this.loadTabData(tab);
// //   }

// //   private loadTabData(tab: TabKey): void {

// //     if (this.loadedTabs.has(tab)) return;
// //     this.loadedTabs.add(tab);

// //     const caseId = this.caseId();

// //     switch (tab) {

// //       case 'overview':
// //         // TODO: stubs — no list endpoints exist yet
// //         this.caseDetailService.GetCaseParties(caseId).subscribe(v => this.parties.set(v));
// //         this.caseDetailService.GetCaseDocuments(caseId).subscribe(v => this.documents.set(v));
// //         break;

// //       case 'documents':
// //         this.caseDetailService.GetCaseDocuments(caseId).subscribe(v => this.documents.set(v));
// //         break;

// //       case 'timeline':
// //         this.caseDetailService.GetCaseTimeline(caseId).subscribe(v => this.timeline.set(v));
// //         break;

// //       case 'tasks':
// //         this.caseDetailService.GetCaseTasks(caseId).subscribe(v => this.tasks.set(v));
// //         break;

// //       case 'reminders':
// //         this.caseDetailService.GetCaseReminders(caseId).subscribe(v => this.reminders.set(v));
// //         break;

// //       case 'notes':
// //         this.caseDetailService.GetCaseNotes(caseId).subscribe(v => this.notes.set(v));
// //         break;
// //     }
// //   }

// //   // ---------------- Quick actions ----------------

// //   onUploadDocumentClick(): void {
// //     // Real service exists (DocumentService.UploadDocument) — just needs a
// //     // modal/form UI wired up here. Not a stub, just unfinished UI.
// //     console.log('open upload document modal for case', this.caseId());
// //   }

// //   onDeleteCase(): void {
// //     // Real, working call — CaseService already has DeleteCase.
// //     this.caseService.DeleteCase(this.caseId()).subscribe(() => {
// //       console.log('case deleted');
// //     });
// //   }

// //   onDraftMemoClick(): void {
// //     this.caseDetailService.DraftMemo(this.caseId()).subscribe();
// //   }

// //   onAddTaskClick(): void {
// //     console.log('open add task modal for case', this.caseId());
// //   }

// //   onAskAi(): void {

// //     const question = this.aiQuestion().trim();
// //     if (!question) return;

// //     this.caseDetailService.AskAi(this.caseId(), question).subscribe(answer => {
// //       console.log('AI answer:', answer);
// //       this.aiQuestion.set('');
// //     });
// //   }

// //   onAddNote(): void {

// //     const content = this.newNoteContent().trim();
// //     if (!content) return;

// //     this.caseDetailService.AddCaseNote(this.caseId(), content).subscribe(() => {
// //       this.newNoteContent.set('');
// //       this.loadedTabs.delete('notes');
// //       this.loadTabData('notes');
// //     });
// //   }

// //   onAddReminder(): void {
// //     console.log('open add reminder modal for case', this.caseId());
// //   }

// //   statusLabel(status: number): string {
// //     const map: Record<number, string> = {
// //       0: 'مسودة', 1: 'نشطة', 2: 'مفتوحة', 3: 'قيد التنفيذ',
// //       4: 'مغلقة', 5: 'مؤرشفة', 6: 'مؤجلة'
// //     };
// //     return map[status] ?? '—';
// //   }

// //   taskStatusLabel(status: CaseTaskItem['status']): string {
// //     const map = { completed: 'مكتملة', in_progress: 'قيد التنفيذ', scheduled: 'مجدولة' };
// //     return map[status];
// //   }

// //   reminderUrgencyLabel(u: CaseReminderItem['urgency']): string {
// //     const map = { urgent: 'عاجل', important: 'مهم', normal: 'عادي', completed: 'مكتمل' };
// //     return map[u];
// //   }
// // }

// import { Component, inject, signal, OnInit } from '@angular/core';
// import { CommonModule } from '@angular/common';
// import { ActivatedRoute } from '@angular/router';

// import { CaseDetailService } from '../../../../core/services/case-details..service';
// import { CaseService, CaseDetails, CasePartyDto } from '../../../../core/services/case.service';
// import { DocumentService, CaseDocumentDto } from '../../../../core/services/document.service';

// import {
//   CaseTimelineEvent,
//   CaseTaskItem,
//   CaseReminderItem,
//   CaseNoteItem
// } from '../../../../core/services/case-details..service';
// // from '../../../../core/models/CaseDetail/case-detail.models';

// type TabKey = 'overview' | 'documents' | 'timeline' | 'tasks' | 'reminders' | 'notes';

// @Component({
//   selector: 'app-case-detail',
//   standalone: true,
//   imports: [CommonModule],
//   templateUrl: './case-view.html',
//   styleUrl: './case-view.css'
// })
// export class CaseDetailComponent implements OnInit {

//   private route = inject(ActivatedRoute);

//   // Real, working services
//   private caseService = inject(CaseService);
//   private documentService = inject(DocumentService);

//   // Stub-only service for unbuilt features (timeline, tasks, reminders, notes, AI, memo)
//   private caseDetailService = inject(CaseDetailService);

//   caseId = signal<string>('');
//   activeTab = signal<TabKey>('overview');

//   tabs: { key: TabKey; label: string }[] = [
//     { key: 'overview', label: 'نظرة عامة' },
//     { key: 'documents', label: 'المستندات' },
//     { key: 'timeline', label: 'الجدول الزمني' },
//     { key: 'tasks', label: 'المهام' },
//     { key: 'reminders', label: 'التذكيرات' },
//     { key: 'notes', label: 'المحادثات' }
//   ];

//   case = signal<CaseDetails | null>(null);
//   parties = signal<CasePartyDto[]>([]);
//   documents = signal<CaseDocumentDto[]>([]);
//   timeline = signal<CaseTimelineEvent[]>([]);
//   tasks = signal<CaseTaskItem[]>([]);
//   reminders = signal<CaseReminderItem[]>([]);
//   notes = signal<CaseNoteItem[]>([]);

//   isLoadingCase = signal(false);
//   loadedTabs = new Set<TabKey>();

//   aiQuestion = signal('');
//   newNoteContent = signal('');

//   ngOnInit(): void {

//     const id = this.route.snapshot.paramMap.get('id');

//     if (!id) {
//       console.error('No case id in route');
//       return;
//     }

//     this.caseId.set(id);
//     this.loadCase();
//     this.loadTabData('overview');
//   }

//   private loadCase(): void {

//     this.isLoadingCase.set(true);

//     this.caseService.GetCaseDetails(this.caseId()).subscribe({
//       next: (res) => {
//         this.isLoadingCase.set(false);
//         this.case.set(res.data);
//       },
//       error: (err) => {
//         this.isLoadingCase.set(false);
//         console.error(err);
//       }
//     });

//     this.caseService.GetCasePartiesByCaseId(this.caseId()).subscribe({
//       next: (res) => this.parties.set(res.data),
//       error: (err) => console.error(err)
//     });
//   }

//   setTab(tab: TabKey): void {
//     this.activeTab.set(tab);
//     this.loadTabData(tab);
//   }

//   private loadTabData(tab: TabKey): void {

//     if (this.loadedTabs.has(tab)) return;
//     this.loadedTabs.add(tab);

//     const caseId = this.caseId();

//     switch (tab) {

//       case 'overview':
//         this.documentService.GetDocumentsByCaseId(caseId).subscribe(res => this.documents.set(res.data));
//         break;

//       case 'documents':
//         this.documentService.GetDocumentsByCaseId(caseId).subscribe(res => this.documents.set(res.data));
//         break;

//       case 'timeline':
//         // TODO: stub — no Session/Timeline list endpoint confirmed yet
//         this.caseDetailService.GetCaseTimeline(caseId).subscribe(v => this.timeline.set(v));
//         break;

//       case 'tasks':
//         // TODO: stub — entire feature missing on backend
//         this.caseDetailService.GetCaseTasks(caseId).subscribe(v => this.tasks.set(v));
//         break;

//       case 'reminders':
//         // TODO: stub — entire feature missing on backend
//         this.caseDetailService.GetCaseReminders(caseId).subscribe(v => this.reminders.set(v));
//         break;

//       case 'notes':
//         // TODO: stub — entire feature missing on backend
//         this.caseDetailService.GetCaseNotes(caseId).subscribe(v => this.notes.set(v));
//         break;
//     }
//   }

//   // ---------------- Quick actions ----------------

//   onUploadDocumentClick(): void {
//     // Real service exists (DocumentService.UploadDocument) — just needs a
//     // modal/form UI wired up here. Not a stub, just unfinished UI.
//     console.log('open upload document modal for case', this.caseId());
//   }

//   onDeleteCase(): void {
//     this.caseService.DeleteCase(this.caseId()).subscribe(() => {
//       console.log('case deleted');
//     });
//   }

//   onDraftMemoClick(): void {
//     // TODO: stub — no memo drafting endpoint yet
//     this.caseDetailService.DraftMemo(this.caseId()).subscribe();
//   }

//   onAddTaskClick(): void {
//     // TODO: no Task/add endpoint yet — open modal, wire once available
//     console.log('open add task modal for case', this.caseId());
//   }

//   onAddSessionClick(): void {
//     // Real service exists (SessionService.AddSession) — needs a modal/form UI.
//     // Once a Session list/get-by-case endpoint exists, wire it into the
//     // Timeline tab (and/or "الجلسة القادمة" on the overview) instead of the stub.
//     console.log('open add session modal for case', this.caseId());
//   }

//   onAskAi(): void {

//     const question = this.aiQuestion().trim();
//     if (!question) return;

//     // TODO: stub — no AI consultation endpoint yet
//     this.caseDetailService.AskAi(this.caseId(), question).subscribe(answer => {
//       console.log('AI answer:', answer);
//       this.aiQuestion.set('');
//     });
//   }

//   onAddNote(): void {

//     const content = this.newNoteContent().trim();
//     if (!content) return;

//     // TODO: stub — no notes endpoint yet
//     // this.caseDetailService.AddCaseNote(this.caseId(), content).subscribe(() => {
//     //   this.newNoteContent.set('');
//     //   this.loadedTabs.delete('notes');
//     //   this.loadTabData('notes');
//     // });
//   }

//   onAddReminder(): void {
//     // TODO: no Reminder/add endpoint yet — open modal, wire once available
//     console.log('open add reminder modal for case', this.caseId());
//   }

//   statusLabel(status: number): string {
//     const map: Record<number, string> = {
//       0: 'مسودة', 1: 'نشطة', 2: 'مفتوحة', 3: 'قيد التنفيذ',
//       4: 'مغلقة', 5: 'مؤرشفة', 6: 'مؤجلة'
//     };
//     return map[status] ?? '—';
//   }

//   taskStatusLabel(status: CaseTaskItem['status']): string {
//     const map = { completed: 'مكتملة', in_progress: 'قيد التنفيذ', scheduled: 'مجدولة' };
//     // return map[status];
//     return "" ;
//   }

//   reminderUrgencyLabel(u: CaseReminderItem['urgency']): string {
//     const map = { urgent: 'عاجل', important: 'مهم', normal: 'عادي', completed: 'مكتمل' };
//     // return map[u];
//     return "" ;
//   }
// }