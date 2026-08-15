export interface AnalyticsNextSession {
  id: string;
  number: string;
  date: string;
  startAt: string;
  notes: string | null;
}

export interface AnalyticsCase {
  id: string;
  number: string;
  title: string;
  description: string | null;
  type: string;
  riskLevel: string | null;
  status: number;
  startDate: string | null;
  endDate: string | null;
  notes: string | null;
  clientName: string | null;
  createdByUserName: string | null;
  courtName: string | null;
  assignedLawyerName: string | null;
  assignedLawyerEmail: string | null;
  nextSession: AnalyticsNextSession | null;
  createdByUserId: string;
  createdAt: string;
  updatedAt: string | null;
}

export interface AnalyticsSession {
  id: string;
  title: string;
  date: string;
  startAt: string;
  endAt: string;
  type: number;
  status: number;
  caseId: string | null;
  caseNumber: string | null;
  caseTitle: string | null;
  clientName: string | null;
  courtName: string | null;
}

export interface NotificationItem {
  id: string;
  eventType: number;
  referenceType: number;
  referenceId: string | null;
  title: string;
  body: string;
  isRead: boolean;
  createdAt: string;
}

export interface AnalyticsLawyer {
  id: string;
  name: string;
  availability: boolean;
  rate: number;
  experienceYears: number;
  specializations: string[];
}

export interface DashboardDocumentRow {
  id: string;
  caseId: string;
  caseTitle: string;
  fileName: string;
  documentCategoryName: string | null;
  status: number | null;
  createdAt: string;
}

export interface ClientAnalysisRow {
  id?: string;
  clientName: string;
  totalCases: number;
  openCases: number;
  activeCases: number;
  totalSessions: number;
  upcomingSessions: number;
  city: string | null;
  type: string | null;
  phone: string | null;
  email: string | null;
}

export interface LawyerAnalysisRow {
  id?: string;
  lawyerId: string | null;
  lawyerName: string;
  email: string | null;
  experienceYears: number;
  totalCases: number;
  closedCases: number;
  activeCases: number;
  openCases: number;
  totalSessions: number;
  availability: boolean;
}

export interface ClientProfileStats {
  totalSessions: number;
  upcomingSessions: number;
  totalCases: number;
  openCases: number;
  nextSessionDate: string | null;
  lastSessionDate: string | null;
}

export interface LawyerProfileStats {
  totalCases: number;
  openCases: number;
  activeCases: number;
  wonCases: number;
  lostCases: number;
  totalSessions: number;
  upcomingSessions: number;
  missedSessions: number;
  nextSessionDate: string | null;
  lastSessionDate: string | null;
}

export interface DashboardKpi {
  title: string;
  value: number;
  icon: string;
  tone?: 'navy' | 'teal' | 'success' | 'warning' | 'danger' | 'neutral';
  subtitle?: string;
}

export interface DashboardApiEnvelope<T> {
  statusCode: number;
  meta: unknown;
  succeeded: boolean;
  message: string;
  errors: unknown;
  errorsBag: unknown;
  data: T;
}

export interface PaginatedDashboardData<T> {
  data: T[];
  currentPage: number;
  totalPages: number;
  totalCount: number;
  pageSize: number;
  hasPreviousPage: boolean;
  hasNextPage: boolean;
}

export interface ClientProfileDetails {
  id: string;
  name: string;
  email: string | null;
  phoneNumber: string | null;
  city: string | null;
  gender: string | null;
  status: number;
  createdAt: string;
}

export interface AnalyticsLawyerStats {
  activeCasesCount: number;
  wonCasesCount: number;
  upcomingSessionsCount: number;
  newDocumentsCount: number;
}
