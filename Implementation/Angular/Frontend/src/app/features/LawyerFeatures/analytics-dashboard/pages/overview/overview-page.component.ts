import {
  ChangeDetectionStrategy,
  Component,
  DestroyRef,
  OnInit,
  computed,
  inject,
  signal,
} from '@angular/core';
import { Router } from '@angular/router';
import { NgxEchartsDirective } from 'ngx-echarts';
import { provideIcons } from '@ng-icons/core';
import {
  lucideActivity,
  lucideBell,
  lucideBriefcase,
  lucideCalendarDays,
  lucideFileText,
  lucideFolderOpen,
  lucideTrophy,
} from '@ng-icons/lucide';
import { EChartsOption } from '../../../../../analytics-echarts';
import { AnalyticsDashboardService } from '../../services/analytics-dashboard.service';
import { DataRefreshService } from '../../services/data-refresh.service';
import { dashSubscribe } from '../../utils/dash-page';
import {
  AnalyticsCase,
  AnalyticsLawyerStats,
  AnalyticsSession,
  DashboardDocumentRow,
  NotificationItem,
} from '../../models/dashboard.models';
import {
  CASE_STATUS_LABELS,
  CASE_STATUS_TONES,
  SESSION_STATUS_TONES,
  caseStatusLabel,
  sessionStatusLabel as sessionStatusLabelFn,
} from '../../models/status-labels';
import {
  countCasesByMonth,
  countCasesByStatus,
  daysSince,
  dormantCases,
  isSessionUpcoming,
  lastMonthKeys,
  missedSessions,
  nextDaysSessions,
  type DormantCaseRow,
} from '../../utils/aggregate';
import { KpiCardComponent } from '../../components/kpi-card/kpi-card.component';
import { ChartCardComponent } from '../../components/chart-card/chart-card.component';
import {
  DataTableComponent,
  DashTableColumn,
} from '../../components/data-table/data-table.component';
import { StatusBadgeComponent } from '../../components/status-badge/status-badge.component';
import { EmptyStateComponent } from '../../components/empty-state/empty-state.component';
import { ErrorStateComponent } from '../../components/error-state/error-state.component';
import { SkeletonLoaderComponent } from '../../components/skeleton-loader/skeleton-loader.component';
import { CHART_PALETTE, CHART_FONT_FAMILY, CHART_TEXT_COLOR, chartAxisLabel, chartTooltip } from '../../components/chart-options';

const LAST_MONTHS = 6;

@Component({
  selector: 'app-overview-page',
  standalone: true,
  imports: [
    NgxEchartsDirective,
    KpiCardComponent,
    ChartCardComponent,
    DataTableComponent,
    StatusBadgeComponent,
    EmptyStateComponent,
    ErrorStateComponent,
    SkeletonLoaderComponent,
  ],
  templateUrl: './overview-page.component.html',
  styleUrl: './overview-page.component.scss',
  providers: [
    provideIcons({
      lucideBriefcase,
      lucideActivity,
      lucideFolderOpen,
      lucideCalendarDays,
      lucideBell,
      lucideTrophy,
      lucideFileText,
    }),
  ],
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class OverviewPageComponent implements OnInit {
  private readonly service = inject(AnalyticsDashboardService);
  private readonly dataRefreshService = inject(DataRefreshService);
  private readonly destroyRef = inject(DestroyRef);
  private readonly router = inject(Router);

  readonly loading = signal(true);
  readonly error = signal(false);

  readonly cases = signal<AnalyticsCase[]>([]);
  readonly sessions = signal<AnalyticsSession[]>([]);
  readonly notifications = signal<NotificationItem[]>([]);
  readonly recentCases = signal<AnalyticsCase[]>([]);
  readonly documents = signal<DashboardDocumentRow[]>([]);
  readonly stats = signal<AnalyticsLawyerStats | null>(null);

  readonly totalCases = computed(() => this.cases().length);
  readonly activeCases = computed(() => this.cases().filter((c) => c.status === 1).length);
  readonly openCases = computed(() => this.cases().filter((c) => c.status === 2).length);
  readonly wonCases = computed(() => this.cases().filter((c) => c.status === 7).length);
  readonly newDocuments = computed(() => this.stats()?.newDocumentsCount ?? 0);
  readonly upcomingSessionsCount = computed(
    () => this.sessions().filter((s) => isSessionUpcoming(s)).length,
  );
  readonly unreadNotifications = computed(
    () => this.notifications().filter((n) => !n.isRead).length,
  );

  readonly upcomingSessions = computed<AnalyticsSession[]>(() =>
    this.sessions()
      .filter((s) => isSessionUpcoming(s))
      .sort(
        (a, b) => new Date(a.startAt).getTime() - new Date(b.startAt).getTime(),
      )
      .slice(0, 5),
  );

  readonly agenda = computed<AnalyticsSession[]>(() => nextDaysSessions(this.sessions(), 7));

  readonly missed = computed<AnalyticsSession[]>(() => missedSessions(this.sessions()));

  readonly dormant = computed<DormantCaseRow[]>(() =>
    dormantCases(this.cases(), this.sessions(), 30),
  );

  readonly latestNotifications = computed<NotificationItem[]>(() =>
    [...this.notifications()]
      .sort((a, b) => new Date(b.createdAt).getTime() - new Date(a.createdAt).getTime())
      .slice(0, 5),
  );

  readonly casesByMonthOption = computed<EChartsOption>(() => {
    const months = lastMonthKeys(LAST_MONTHS);
    const data = countCasesByMonth(this.cases(), months);
    return {
      tooltip: chartTooltip({ trigger: 'axis' }),
      grid: { left: 8, right: 8, top: 24, bottom: 0, containLabel: true },
      xAxis: {
        type: 'category',
        data: data.map((i) => i.name),
        axisLabel: chartAxisLabel(),
      },
      yAxis: {
        type: 'value',
        minInterval: 1,
        axisLabel: chartAxisLabel(),
        splitLine: { lineStyle: { color: '#eef1f5' } },
      },
      series: [
        {
          name: 'القضايا',
          type: 'bar',
          data: data.map((i) => i.count),
          itemStyle: { color: CHART_PALETTE[0], borderRadius: [6, 6, 0, 0] },
          barMaxWidth: 38,
        },
      ],
    };
  });

  readonly casesByStatusOption = computed<EChartsOption>(() => {
    const data = countCasesByStatus(this.cases()).filter((i) => i.count > 0);
    return {
      tooltip: chartTooltip(),
      legend: {
        bottom: 0,
        type: 'scroll',
        textStyle: { fontFamily: CHART_FONT_FAMILY, color: CHART_TEXT_COLOR },
      },
      series: [
        {
          name: 'القضايا',
          type: 'pie',
          radius: ['42%', '70%'],
          center: ['50%', '44%'],
          itemStyle: { borderRadius: 6, borderColor: '#fff', borderWidth: 2 },
          label: { fontFamily: CHART_FONT_FAMILY, color: CHART_TEXT_COLOR },
          data: data.map((i, idx) => ({
            name: i.label,
            value: i.count,
            itemStyle: { color: CHART_PALETTE[idx % CHART_PALETTE.length] },
          })),
        },
      ],
    };
  });

  readonly recentCaseColumns: DashTableColumn<AnalyticsCase>[] = [
    { key: 'number', label: 'رقم القضية', width: '110px' },
    { key: 'title', label: 'العنوان' },
    { key: 'clientName', label: 'العميل' },
    {
      key: 'status',
      label: 'الحالة',
      type: 'badge',
      badgeLabel: (r) => caseStatusLabel(r.status),
      badgeTone: (r) => CASE_STATUS_TONES[r.status],
    },
    { key: 'courtName', label: 'المحكمة' },
    { key: 'createdAt', label: 'تاريخ الإنشاء', type: 'date', width: '120px' },
  ];

  readonly documentColumns: DashTableColumn<DashboardDocumentRow>[] = [
    { key: 'fileName', label: 'اسم المستند' },
    { key: 'caseTitle', label: 'القضية' },
    { key: 'documentCategoryName', label: 'التصنيف' },
    { key: 'createdAt', label: 'تاريخ الرفع', type: 'date', width: '120px' },
  ];

  ngOnInit(): void {
    this.loadAll();

    dashSubscribe(this.destroyRef, this.dataRefreshService.refreshSignal$, () =>
      this.loadAll(true),
    );
  }

  loadAll(refresh = false): void {
    this.loading.set(true);
    this.error.set(false);

    const cases$ = this.service.getCases(refresh);
    const sessions$ = this.service.getSessions(refresh);
    const notifications$ = this.service.getNotifications(refresh);
    const stats$ = this.service.getStats(refresh);

    dashSubscribe(this.destroyRef, cases$, (cases) => {
      this.cases.set(cases);
      this.loadRecentCasesAndDocuments(refresh);
    });

    dashSubscribe(this.destroyRef, sessions$, (sessions) => {
      this.sessions.set(sessions);
      this.loading.set(false);
    });

    dashSubscribe(this.destroyRef, notifications$, (notifications) => {
      this.notifications.set(notifications);
    });

    dashSubscribe(this.destroyRef, stats$, (stats) => {
      this.stats.set(stats);
    });
  }

  openCase(id: string | undefined | null): void {
    if (id) this.router.navigate(['/lawyer/cases/case-details', id]);
  }

  onStatusChartClick(event: { name: string }): void {
    const entry = Object.entries(CASE_STATUS_LABELS).find(([, label]) => label === event.name);
    if (!entry) return;
    this.router.navigate(['/lawyer/analytics/cases'], {
      queryParams: { status: entry[0] },
      queryParamsHandling: 'merge',
    });
  }

  private loadRecentCasesAndDocuments(refresh: boolean): void {
    dashSubscribe(this.destroyRef, this.service.getRecentCases(5), (recent) => {
      this.recentCases.set(recent);
      dashSubscribe(this.destroyRef, this.service.getDocumentsForCases(recent), (docs) => {
        this.documents.set(docs);
        this.loading.set(false);
      });
    });
  }

  sessionDateLabel(session: AnalyticsSession): string {
    const d = new Date(session.startAt);
    return isNaN(d.getTime())
      ? '—'
      : d.toLocaleDateString('ar-EG', {
          weekday: 'long',
          day: '2-digit',
          month: 'long',
          year: 'numeric',
        });
  }

  sessionStatusLabel(status: number): string {
    return sessionStatusLabelFn(status);
  }

  sessionStatusTone(status: number): (typeof SESSION_STATUS_TONES)[number] {
    return SESSION_STATUS_TONES[status];
  }

  overdueLabel(session: AnalyticsSession): string {
    const days = daysSince(session.startAt);
    return days <= 0 ? 'متأخرة' : `تأخرت ${days} يوم`;
  }

  notificationDateLabel(item: NotificationItem): string {
    const d = new Date(item.createdAt);
    return isNaN(d.getTime())
      ? ''
      : d.toLocaleDateString('ar-EG', { day: '2-digit', month: 'short' }) +
          ' · ' +
          d.toLocaleTimeString('ar-EG', { hour: '2-digit', minute: '2-digit' });
  }
}
