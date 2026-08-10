export type Tone = 'success' | 'warning' | 'danger' | 'neutral';
export type TaskStatus = 'completed' | 'in_progress' | 'scheduled';
export type ReminderTone = 'urgent' | 'important' | 'normal' | 'done';
export type PartyRole = 'plaintiff' | 'defendant';

export interface StatusBadge {
  label: string;
  tone: Tone;
}

export interface Breadcrumb {
  label: string;
  link?: string;
}

/** The case-fact strip at the top: client, type, status, start date, court, risk. */
export interface CaseFacts {
  clientName: string;
  caseType: string;
  status: StatusBadge;
  startDate: string;
  courtName: string;
  /** 1 (لغاية) to 5 (خطر) dots filled, plus a label like "منخفضة" */
  riskLevel: number;
  riskLabel: string;
}

export interface CaseDetail {
  caseNumber: string;
  title: string;
  breadcrumbs: Breadcrumb[];
  facts: CaseFacts;
  summary: string; // ملخص القضية
}

export interface CaseParty {
  id?: string;
  role: PartyRole; // plaintiff = المدعي, defendant = المدعى عليه
  name: string;
  isCompany: boolean;
  idLabel: string;   // "هوية مدنية" أو "السجل التجاري"
  idNumber: string;
}

export interface CaseKeyFact {
  label: string;
  value: string;
  subValue?: string;
  icon: 'calendar' | 'location' | 'money';
}

export interface CaseDocument {
  id: string;
  name: string;
  type: string;
  uploadDate: string;
  status: StatusBadge;
  filePath:string;
}

export type TimelineEventType = 'filing' | 'notice' | 'meeting' | 'hearing';

export interface CaseEvent {
  id: string;
  type: TimelineEventType;
  title: string;
  date: string;
  description: string;
  isUpcoming?: boolean;
}

export interface CaseTask {
  id: string;
  title: string;
  description: string;
  status: TaskStatus;
  assigneeName: string;
  /** e.g. "تم الإنجاز بتاريخ: 16 نوفمبر 2024" or "مستهدف: 18 ديسمبر 2024" */
  dateLabel: string;
  done: boolean;
}

export interface CaseReminder {
  id: string;
  title: string;
  description: string;
  tone: ReminderTone;
  toneLabel: string; // عاجل / مهم / عادي / مكتمل
  icon: 'calendar' | 'document' | 'phone' | 'check';
  dateLabel: string;
  noteLabel: string; // "تذكير قبل يومين من الموعد" أو "تم إنجازه في الموعد المحدد"
  isRead?: boolean;
}

export type CommentRole = 'lead_lawyer' | 'associate_lawyer' | 'ai';

export interface CaseCommentAttachment {
  name: string;
}

export interface CaseComment {
  id: string;
  authorName: string;
  authorInitial: string;
  role: CommentRole;
  roleLabel: string;
  timeAgo: string;
  content: string;
  attachment?: CaseCommentAttachment;
  /** "رد" for humans, "مفيد" for the AI lawyer */
  primaryActionLabel: string;
}

export interface CaseTab {
  id: string;
  label: string;
}
