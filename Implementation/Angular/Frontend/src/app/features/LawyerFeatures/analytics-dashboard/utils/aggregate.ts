import {
  AnalyticsCase,
  AnalyticsSession,
  AnalyticsLawyer,
  ClientAnalysisRow,
  LawyerAnalysisRow,
  ClientProfileStats,
  LawyerProfileStats,
} from '../models/dashboard.models';
import {
  ARABIC_MONTHS,
  ARABIC_WEEKDAYS,
  caseStatusLabel,
  riskLevelLabel,
  sessionStatusLabel,
} from '../models/status-labels';

export interface CountItem {
  name: string;
  count: number;
}

export interface CaseStatusCount {
  status: number;
  label: string;
  count: number;
}

export interface SessionStatusCount {
  status: number;
  label: string;
  count: number;
}

export interface RiskSeries {
  name: string;
  data: number[];
}

export interface MonthRiskSeries {
  months: string[];
  series: RiskSeries[];
}

export function parseDate(value: string | Date): Date {
  if (value instanceof Date) return value;
  if (!value) return new Date(NaN);
  if (value.length === 10) {
    const [y, m, d] = value.split('-').map(Number);
    return new Date(y, m - 1, d);
  }
  return new Date(value);
}

export function monthKeyOf(date: Date): string {
  const y = date.getFullYear();
  const m = date.getMonth() + 1;
  return `${y}-${m < 10 ? '0' : ''}${m}`;
}

export function lastMonthKeys(count: number): string[] {
  const keys: string[] = [];
  const now = new Date();
  for (let i = count - 1; i >= 0; i--) {
    const d = new Date(now.getFullYear(), now.getMonth() - i, 1);
    keys.push(monthKeyOf(d));
  }
  return keys;
}

export function monthLabel(key: string): string {
  const [y, m] = key.split('-').map(Number);
  return `${ARABIC_MONTHS[(m - 1 + 12) % 12]} ${y}`;
}

export function groupAndCount(values: Array<string | null | undefined>): CountItem[] {
  const map = new Map<string, number>();
  for (const v of values) {
    const name = v?.trim() || 'غير محددة';
    map.set(name, (map.get(name) ?? 0) + 1);
  }
  return [...map.entries()]
    .map(([name, count]) => ({ name, count }))
    .sort((a, b) => b.count - a.count);
}

export function countCasesByStatus(cases: AnalyticsCase[]): CaseStatusCount[] {
  const map = new Map<number, number>();
  for (const c of cases) map.set(c.status, (map.get(c.status) ?? 0) + 1);
  return [...map.entries()]
    .sort((a, b) => a[0] - b[0])
    .map(([status, count]) => ({ status, label: caseStatusLabel(status), count }));
}

export function countCasesByCourt(cases: AnalyticsCase[]): CountItem[] {
  return groupAndCount(cases.map((c) => c.courtName));
}

export function countByMonth(keys: string[], months: string[]): CountItem[] {
  const counts = new Map<string, number>(months.map((k) => [k, 0]));
  for (const k of keys) {
    if (counts.has(k)) counts.set(k, (counts.get(k) ?? 0) + 1);
  }
  return months.map((k) => ({ name: monthLabel(k), count: counts.get(k) ?? 0 }));
}

export function countCasesByMonth(cases: AnalyticsCase[], months: string[]): CountItem[] {
  return countByMonth(cases.map((c) => monthKeyOf(parseDate(c.createdAt))), months);
}

const RISK_LEVELS = ['منخفض', 'متوسط', 'مرتفع', 'غير محدد'];

export function countCasesByMonthAndRisk(cases: AnalyticsCase[], months: string[]): MonthRiskSeries {
  const monthCounts = months.map((k) => new Map<string, number>(RISK_LEVELS.map((r) => [r, 0])));
  for (const c of cases) {
    const ki = months.indexOf(monthKeyOf(parseDate(c.createdAt)));
    if (ki < 0) continue;
    const risk = riskLevelLabel(c.riskLevel);
    monthCounts[ki].set(risk, (monthCounts[ki].get(risk) ?? 0) + 1);
  }
  return {
    months: months.map(monthLabel),
    series: RISK_LEVELS.map((name) => ({ name, data: monthCounts.map((m) => m.get(name) ?? 0) })),
  };
}

export function countSessionsByStatus(sessions: AnalyticsSession[]): SessionStatusCount[] {
  const map = new Map<number, number>();
  for (const s of sessions) map.set(s.status, (map.get(s.status) ?? 0) + 1);
  return [...map.entries()]
    .sort((a, b) => a[0] - b[0])
    .map(([status, count]) => ({ status, label: sessionStatusLabel(status), count }));
}

export function countSessionsByCourt(sessions: AnalyticsSession[]): CountItem[] {
  return groupAndCount(sessions.map((s) => s.courtName));
}

export function countSessionsByWeekday(sessions: AnalyticsSession[]): CountItem[] {
  const counts = new Array(7).fill(0) as number[];
  for (const s of sessions) counts[parseDate(s.date).getDay()]++;
  const order = [6, 0, 1, 2, 3, 4, 5];
  return order.map((d) => ({ name: ARABIC_WEEKDAYS[d], count: counts[d] }));
}

export function countSessionsByMonth(sessions: AnalyticsSession[], months: string[]): CountItem[] {
  return countByMonth(sessions.map((s) => monthKeyOf(parseDate(s.startAt))), months);
}

export function aggregateClients(
  cases: AnalyticsCase[],
  sessions: AnalyticsSession[],
): ClientAnalysisRow[] {
  const byName = new Map<string, ClientAnalysisRow>();
  const caseToClient = new Map<string, string>();
  for (const c of cases) {
    const name = c.clientName?.trim() || 'غير محدد';
    let row = byName.get(name);
    if (!row) {
      row = {
        clientName: name,
        totalCases: 0,
        openCases: 0,
        activeCases: 0,
        totalSessions: 0,
        upcomingSessions: 0,
        city: null,
        type: null,
        phone: null,
        email: null,
      };
      byName.set(name, row);
    }
    row.totalCases++;
    if (c.status === 2) row.openCases++;
    if (c.status === 1) row.activeCases++;
    caseToClient.set(c.id, name);
  }
  const now = new Date();
  for (const s of sessions) {
    if (!s.caseId) continue;
    const name = caseToClient.get(s.caseId);
    if (!name) continue;
    const row = byName.get(name);
    if (!row) continue;
    row.totalSessions++;
    if (parseDate(s.startAt) >= now) row.upcomingSessions++;
  }
  return [...byName.values()].sort((a, b) => b.totalCases - a.totalCases);
}

export function newClientsByMonth(cases: AnalyticsCase[], months: string[]): CountItem[] {
  const firstSeen = new Map<string, string>();
  for (const c of cases) {
    const name = c.clientName?.trim() || 'غير محدد';
    const k = monthKeyOf(parseDate(c.createdAt));
    const existing = firstSeen.get(name);
    if (!existing || k < existing) firstSeen.set(name, k);
  }
  const counts = new Map<string, number>(months.map((k) => [k, 0]));
  for (const k of firstSeen.values()) {
    if (counts.has(k)) counts.set(k, (counts.get(k) ?? 0) + 1);
  }
  return months.map((k) => ({ name: monthLabel(k), count: counts.get(k) ?? 0 }));
}

export function aggregateLawyers(
  cases: AnalyticsCase[],
  sessions: AnalyticsSession[],
  lawyers: AnalyticsLawyer[],
): LawyerAnalysisRow[] {
  const byName = new Map<string, LawyerAnalysisRow>();
  const createRow = (name: string): LawyerAnalysisRow => ({
    lawyerId: null,
    lawyerName: name,
    email: null,
    experienceYears: 0,
    totalCases: 0,
    closedCases: 0,
    activeCases: 0,
    openCases: 0,
    totalSessions: 0,
    availability: true,
  });
  for (const l of lawyers) {
    if (!byName.has(l.name)) byName.set(l.name, createRow(l.name));
    const row = byName.get(l.name)!;
    row.lawyerId = l.id;
    row.experienceYears = l.experienceYears;
    row.availability = l.availability;
  }
  const caseToLawyer = new Map<string, string>();
  for (const c of cases) {
    const name = assignedLawyerNameOf(c);
    let row = byName.get(name);
    if (!row) {
      row = createRow(name);
      byName.set(name, row);
    }
    row.totalCases++;
    if (c.status === 4) row.closedCases++;
    if (c.status === 1) row.activeCases++;
    if (c.status === 2) row.openCases++;
    caseToLawyer.set(c.id, name);
  }
  for (const s of sessions) {
    if (!s.caseId) continue;
    const name = caseToLawyer.get(s.caseId);
    if (!name) continue;
    const row = byName.get(name);
    if (row) row.totalSessions++;
  }
  return [...byName.values()].sort((a, b) => b.totalCases - a.totalCases);
}

export function assignedLawyerNameOf(caseItem: AnalyticsCase): string {
  return caseItem.assignedLawyerName?.trim() || caseItem.assignedLawyerEmail?.trim() || 'غير محدد';
}

export function isCaseAssignedToLawyer(caseItem: AnalyticsCase, name: string): boolean {
  const target = name?.trim();
  if (!target) return false;
  return assignedLawyerNameOf(caseItem) === target;
}

export interface CaseOutcomes {
  won: number;
  lost: number;
  closed: number;
  inProgress: number;
}

export function countCaseOutcomes(cases: AnalyticsCase[]): CaseOutcomes {
  const outcomes: CaseOutcomes = { won: 0, lost: 0, closed: 0, inProgress: 0 };
  for (const c of cases) {
    if (c.status === 7) outcomes.won++;
    else if (c.status === 8) outcomes.lost++;
    else if (c.status === 4) outcomes.closed++;
    else outcomes.inProgress++;
  }
  return outcomes;
}

export function winRate(cases: AnalyticsCase[]): number | null {
  const decided = cases.filter((c) => c.status === 7 || c.status === 8).length;
  if (!decided) return null;
  const won = cases.filter((c) => c.status === 7).length;
  return (won / decided) * 100;
}

export interface DormantCaseRow extends AnalyticsCase {
  lastActivity: Date;
  idleDays: number;
}

export function dormantCases(
  cases: AnalyticsCase[],
  sessions: AnalyticsSession[],
  days = 30,
): DormantCaseRow[] {
  const closedStatuses = new Set([4, 5, 7, 8]);
  const cutoff = new Date(Date.now() - days * 86400000);
  const latestSessionByCase = new Map<string, Date>();
  for (const s of sessions) {
    if (!s.caseId) continue;
    const d = parseDate(s.startAt);
    if (isNaN(d.getTime())) continue;
    const current = latestSessionByCase.get(s.caseId);
    if (!current || d > current) latestSessionByCase.set(s.caseId, d);
  }
  const rows: DormantCaseRow[] = [];
  for (const c of cases) {
    if (closedStatuses.has(c.status)) continue;
    const lastSession = latestSessionByCase.get(c.id);
    if (lastSession && lastSession >= cutoff) continue;
    const lastActivity = lastSession ?? parseDate(c.updatedAt ?? c.createdAt);
    if (isNaN(lastActivity.getTime())) continue;
    if (lastActivity >= cutoff) continue;
    rows.push({
      ...c,
      lastActivity,
      idleDays: Math.max(0, Math.round((Date.now() - lastActivity.getTime()) / 86400000)),
    });
  }
  return rows.sort((a, b) => b.idleDays - a.idleDays);
}

export function nextDaysSessions(sessions: AnalyticsSession[], days = 7): AnalyticsSession[] {
  const now = new Date();
  const end = new Date(now.getTime() + days * 86400000);
  return sessions
    .filter((s) => {
      const d = parseDate(s.startAt);
      return !isNaN(d.getTime()) && d >= now && d <= end;
    })
    .sort((a, b) => new Date(a.startAt).getTime() - new Date(b.startAt).getTime());
}

export function missedSessions(sessions: AnalyticsSession[]): AnalyticsSession[] {
  return sessions
    .filter((s) => isSessionMissed(s))
    .sort((a, b) => new Date(a.startAt).getTime() - new Date(b.startAt).getTime());
}

export function clientProfileStats(
  cases: AnalyticsCase[],
  sessions: AnalyticsSession[],
): ClientProfileStats {
  const now = new Date();
  let nextSessionDate: string | null = null;
  let lastSessionDate: string | null = null;
  let minNext: Date | null = null;
  let maxPast: Date | null = null;
  let upcomingSessions = 0;
  for (const s of sessions) {
    const d = parseDate(s.startAt);
    if (d >= now) {
      upcomingSessions++;
      if (!minNext || d < minNext) {
        minNext = d;
        nextSessionDate = s.startAt;
      }
    } else if (!maxPast || d > maxPast) {
      maxPast = d;
      lastSessionDate = s.startAt;
    }
  }
  return {
    totalSessions: sessions.length,
    upcomingSessions,
    totalCases: cases.length,
    openCases: cases.filter((c) => c.status === 2).length,
    nextSessionDate,
    lastSessionDate,
  };
}

export function lawyerProfileStats(
  cases: AnalyticsCase[],
  sessions: AnalyticsSession[],
): LawyerProfileStats {
  const now = new Date();
  let nextSessionDate: string | null = null;
  let lastSessionDate: string | null = null;
  let minNext: Date | null = null;
  let maxPast: Date | null = null;
  let upcomingSessions = 0;
  let missedSessions = 0;
  for (const s of sessions) {
    const d = parseDate(s.startAt);
    if (d >= now) {
      upcomingSessions++;
      if (!minNext || d < minNext) {
        minNext = d;
        nextSessionDate = s.startAt;
      }
    } else if (!maxPast || d > maxPast) {
      maxPast = d;
      lastSessionDate = s.startAt;
    }
    if (isSessionMissed(s)) missedSessions++;
  }
  return {
    totalCases: cases.length,
    openCases: cases.filter((c) => c.status === 2).length,
    activeCases: cases.filter((c) => c.status === 1).length,
    wonCases: cases.filter((c) => c.status === 7).length,
    lostCases: cases.filter((c) => c.status === 8).length,
    totalSessions: sessions.length,
    upcomingSessions,
    missedSessions,
    nextSessionDate,
    lastSessionDate,
  };
}

export function isSessionToday(session: AnalyticsSession): boolean {
  const now = new Date();
  const d = parseDate(session.date);
  return (
    !isNaN(d.getTime()) &&
    d.getFullYear() === now.getFullYear() &&
    d.getMonth() === now.getMonth() &&
    d.getDate() === now.getDate()
  );
}

export function isSessionUpcoming(session: AnalyticsSession): boolean {
  return parseDate(session.startAt) >= new Date();
}

export function isSessionMissed(session: AnalyticsSession): boolean {
  return parseDate(session.startAt) < new Date() && session.status === 1;
}

export function daysUntil(value: string | Date): number {
  const d = typeof value === 'string' ? parseDate(value) : value;
  if (isNaN(d.getTime())) return 0;
  return Math.max(0, Math.round((d.getTime() - new Date().getTime()) / 86400000));
}

export function daysSince(value: string | Date): number {
  const d = typeof value === 'string' ? parseDate(value) : value;
  if (isNaN(d.getTime())) return 0;
  return Math.max(0, Math.round((new Date().getTime() - d.getTime()) / 86400000));
}
