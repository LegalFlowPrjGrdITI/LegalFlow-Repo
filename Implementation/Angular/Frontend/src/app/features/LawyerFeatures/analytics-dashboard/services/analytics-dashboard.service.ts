import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable, combineLatest, forkJoin, map, of, shareReplay } from 'rxjs';
import { environment } from '../../../../environments/environment';
import { ClientService } from '../../../cases/services/client.service';
import { DocumentService } from '../../../cases/services/document.service';
import { LawyerService } from '../../../cases/services/lawyer.service';
import { NotificationService } from '../../../cases/services/notification.service';
import {
  AnalyticsCase,
  AnalyticsLawyer,
  AnalyticsLawyerStats,
  AnalyticsSession,
  ClientProfileDetails,
  DashboardApiEnvelope,
  DashboardDocumentRow,
  NotificationItem,
  PaginatedDashboardData,
} from '../models/dashboard.models';

interface SessionCalendarItem {
  id: string;
  title: string;
  date: string;
  startAt: string;
  endAt: string;
  type: number;
  status: number;
  caseId: string;
  caseNumber: string;
}

interface LawyersListApiItem {
  id: string;
  name: string;
  availability: boolean;
  rate: number;
  experienceYears: number;
  specializations: string[];
}

@Injectable({
  providedIn: 'root',
})
export class AnalyticsDashboardService {
  private readonly http = inject(HttpClient);
  private readonly clientService = inject(ClientService);
  private readonly documentService = inject(DocumentService);
  private readonly lawyerService = inject(LawyerService);
  private readonly notificationService = inject(NotificationService);

  private readonly casesUrl = `${environment.BACK_API_URL}Case/lawyer/my-cases`;
  private readonly sessionsUrl = `${environment.BACK_API_URL}Session/calendar`;
  private readonly statsUrl = `${environment.BACK_API_URL}LawyerDashboard/statistics`;

  private cases$?: Observable<AnalyticsCase[]>;
  private sessions$?: Observable<AnalyticsSession[]>;
  private notifications$?: Observable<NotificationItem[]>;
  private lawyers$?: Observable<AnalyticsLawyer[]>;
  private stats$?: Observable<AnalyticsLawyerStats>;

  getCases(refresh = false): Observable<AnalyticsCase[]> {
    if (refresh) this.cases$ = undefined;
    if (!this.cases$) {
      const params = new HttpParams().set('PageNumber', 1).set('PageSize', 1000);
      this.cases$ = this.http
        .get<DashboardApiEnvelope<PaginatedDashboardData<AnalyticsCase>>>(this.casesUrl, {
          params,
        })
        .pipe(
          map((res) => res.data?.data ?? []),
          shareReplay({ bufferSize: 1, refCount: false }),
        );
    }
    return this.cases$;
  }

  getSessions(refresh = false): Observable<AnalyticsSession[]> {
    if (refresh) this.sessions$ = undefined;
    if (!this.sessions$) {
      this.sessions$ = combineLatest([
        this.getCases(refresh),
        this.http
          .get<DashboardApiEnvelope<SessionCalendarItem[]>>(this.sessionsUrl)
          .pipe(map((res) => res.data ?? [])),
      ]).pipe(
        map(([cases, raw]) => this.enrichSessions(cases, raw)),
        shareReplay({ bufferSize: 1, refCount: false }),
      );
    }
    return this.sessions$;
  }

  getNotifications(refresh = false): Observable<NotificationItem[]> {    if (refresh) this.notifications$ = undefined;
    if (!this.notifications$) {
      this.notifications$ = this.notificationService.GetMyNotifications().pipe(
        map((res) => (res.data ?? []) as NotificationItem[]),
        shareReplay({ bufferSize: 1, refCount: false }),
      );
    }
    return this.notifications$;
  }

  getLawyers(refresh = false): Observable<AnalyticsLawyer[]> {
    if (refresh) this.lawyers$ = undefined;
    if (!this.lawyers$) {
      this.lawyers$ = this.lawyerService.GetLawyersList().pipe(
        map((res) => {
          const items = (res.data ?? []) as LawyersListApiItem[];
          return items.map((l) => ({
            id: l.id,
            name: l.name,
            availability: l.availability,
            rate: l.rate,
            experienceYears: l.experienceYears,
            specializations: l.specializations ?? [],
          }));
        }),
        shareReplay({ bufferSize: 1, refCount: false }),
      );
    }
    return this.lawyers$;
  }

  getStats(refresh = false): Observable<AnalyticsLawyerStats> {
    if (refresh) this.stats$ = undefined;
    if (!this.stats$) {
      this.stats$ = this.http
        .get<AnalyticsLawyerStats>(this.statsUrl)
        .pipe(shareReplay({ bufferSize: 1, refCount: false }));
    }
    return this.stats$;
  }

  getRecentCases(count: number): Observable<AnalyticsCase[]> {
    return this.getCases().pipe(
      map((cases) =>
        [...cases]
          .sort((a, b) => {
            const at = a.updatedAt ?? a.createdAt;
            const bt = b.updatedAt ?? b.createdAt;
            return new Date(bt).getTime() - new Date(at).getTime();
          })
          .slice(0, count),
      ),
    );
  }

  getDocumentsForCases(cases: AnalyticsCase[]): Observable<DashboardDocumentRow[]> {
    const ids = cases.map((c) => c.id);
    if (!ids.length) return of([]);
    const titleById = new Map<string, string>(cases.map((c) => [c.id, c.title]));
    const requests = ids.map((caseId) =>
      this.documentService.GetDocumentsByCaseId(caseId).pipe(
        map((res) =>
          (res.data ?? []).map((d) => ({
            id: d.id,
            caseId: d.caseId,
            caseTitle: titleById.get(d.caseId) ?? '',
            fileName: d.fileName,
            documentCategoryName: d.documentCategoryName,
            status: null,
            createdAt: d.createdAt,
          })),
        ),
      ),
    );
    return forkJoin(requests).pipe(map((grouped) => grouped.flat()));
  }

  getClientProfile(clientId: string): Observable<ClientProfileDetails | null> {
    return this.clientService.GetClientById(clientId).pipe(
      map((res) =>
        res.succeeded && res.data
          ? {
              id: res.data.id,
              name: res.data.name,
              email: res.data.email,
              phoneNumber: res.data.phoneNumber,
              city: res.data.city,
              gender: res.data.gender,
              status: res.data.status,
              createdAt: res.data.createdAt,
            }
          : null,
      ),
    );
  }

  refresh(): void {
    this.cases$ = undefined;
    this.sessions$ = undefined;
    this.notifications$ = undefined;
    this.lawyers$ = undefined;
    this.stats$ = undefined;
  }

  private enrichSessions(cases: AnalyticsCase[], raw: SessionCalendarItem[]): AnalyticsSession[] {
    const caseById = new Map<string, AnalyticsCase>(cases.map((c) => [c.id, c]));
    const byNumber = new Map<string, AnalyticsCase>();
    for (const c of cases) {
      if (c.number) byNumber.set(c.number, c);
    }
    return raw.map((s) => {
      const linked = caseById.get(s.caseId) ?? byNumber.get(s.caseNumber);
      return {
        id: s.id,
        title: s.title,
        date: s.date,
        startAt: s.startAt,
        endAt: s.endAt,
        type: s.type,
        status: s.status,
        caseId: s.caseId,
        caseNumber: s.caseNumber,
        caseTitle: linked?.title ?? null,
        clientName: linked?.clientName ?? null,
        courtName: linked?.courtName ?? null,
      };
    });
  }
}
