import {
  ChangeDetectionStrategy,
  Component,
  DestroyRef,
  OnInit,
  computed,
  inject,
  signal,
} from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { NgxEchartsDirective } from 'ngx-echarts';
import { provideIcons } from '@ng-icons/core';
import {
  lucideAlertTriangle,
  lucideBriefcase,
  lucideCalendarDays,
  lucideFolderOpen,
  lucideShieldCheck,
  lucideTrophy,
} from '@ng-icons/lucide';
import { EChartsOption } from '../../../../../analytics-echarts';
import { AnalyticsDashboardService } from '../../services/analytics-dashboard.service';
import { dashSubscribe } from '../../utils/dash-page';
import {
  AnalyticsCase,
  AnalyticsLawyer,
  AnalyticsSession,
  LawyerProfileStats,
} from '../../models/dashboard.models';
import {
  CASE_STATUS_TONES,
  SESSION_STATUS_TONES,
  caseStatusLabel,
  sessionStatusLabel as sessionStatusLabelFn,
} from '../../models/status-labels';
import {
  countCaseOutcomes,
  countCasesByStatus,
  daysSince,
  isCaseAssignedToLawyer,
  isSessionUpcoming,
  lawyerProfileStats,
  missedSessions,
  winRate,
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
import { CHART_PALETTE, CHART_FONT_FAMILY, CHART_TEXT_COLOR, chartTooltip } from '../../components/chart-options';

@Component({
  selector: 'app-lawyer-profile-page',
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
  providers: [
    provideIcons({
      lucideBriefcase,
      lucideFolderOpen,
      lucideShieldCheck,
      lucideTrophy,
      lucideCalendarDays,
      lucideAlertTriangle,
    }),
  ],
  templateUrl: './lawyer-profile-page.component.html',
  styleUrl: './lawyer-profile-page.component.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class LawyerProfilePageComponent implements OnInit {
  private readonly service = inject(AnalyticsDashboardService);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly destroyRef = inject(DestroyRef);

  readonly loading = signal(true);
  readonly error = signal(false);

  readonly lawyerName = signal('');
  readonly lawyerCases = signal<AnalyticsCase[]>([]);
  readonly lawyerSessions = signal<AnalyticsSession[]>([]);
  readonly profileLawyer = signal<AnalyticsLawyer | null>(null);
  readonly email = signal('');
  readonly stats = signal<LawyerProfileStats | null>(null);

  readonly winRatePercent = computed<number>(() => Math.round(winRate(this.lawyerCases()) ?? 0));

  readonly upcomingSessions = computed<AnalyticsSession[]>(() =>
    this.lawyerSessions()
      .filter((s) => isSessionUpcoming(s))
      .sort((a, b) => new Date(a.startAt).getTime() - new Date(b.startAt).getTime())
      .slice(0, 5),
  );

  readonly missed = computed<AnalyticsSession[]>(() => missedSessions(this.lawyerSessions()).slice(0, 5));

  readonly casesByStatusOption = computed<EChartsOption>(() => {
    const data = countCasesByStatus(this.lawyerCases()).filter((i) => i.count > 0);
    return {
      tooltip: chartTooltip(),
      legend: { bottom: 0, type: 'scroll', textStyle: { fontFamily: CHART_FONT_FAMILY, color: CHART_TEXT_COLOR } },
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

  readonly outcomesOption = computed<EChartsOption>(() => {
    const o = countCaseOutcomes(this.lawyerCases());
    const data = [
      { name: 'مكسبة', value: o.won, color: '#20b486' },
      { name: 'خاسرة', value: o.lost, color: '#dc3545' },
      { name: 'مغلقة', value: o.closed, color: '#94a3b8' },
      { name: 'لم تنتهى بعد', value: o.inProgress, color: '#173b63' },
    ].filter((i) => i.value > 0);
    return {
      tooltip: chartTooltip(),
      legend: { bottom: 0, type: 'scroll', textStyle: { fontFamily: CHART_FONT_FAMILY, color: CHART_TEXT_COLOR } },
      series: [
        {
          name: 'النتائج',
          type: 'pie',
          radius: ['42%', '70%'],
          center: ['50%', '44%'],
          itemStyle: { borderRadius: 6, borderColor: '#fff', borderWidth: 2 },
          label: { fontFamily: CHART_FONT_FAMILY, color: CHART_TEXT_COLOR },
          data: data.map((i) => ({
            name: i.name,
            value: i.value,
            itemStyle: { color: i.color },
          })),
        },
      ],
    };
  });

  readonly caseColumns: DashTableColumn<AnalyticsCase>[] = [
    { key: 'number', label: 'رقم القضية', width: '110px' },
    { key: 'title', label: 'العنوان' },
    { key: 'clientName', label: 'العميل' },
    { key: 'courtName', label: 'المحكمة' },
    {
      key: 'status',
      label: 'الحالة',
      type: 'badge',
      badgeLabel: (r) => caseStatusLabel(r.status),
      badgeTone: (r) => CASE_STATUS_TONES[r.status],
    },
    { key: 'createdAt', label: 'تاريخ الإنشاء', type: 'date', width: '120px' },
  ];

  ngOnInit(): void {
    this.route.paramMap.subscribe((params) => {
      this.lawyerName.set(params.get('lawyerName') ?? '');
      this.loadAll();
    });
  }

  goBack(): void {
    this.router.navigate(['/lawyer/analytics/lawyers']);
  }

  openCase(row: AnalyticsCase): void {
    this.router.navigate(['/lawyer/cases/case-details', row.id]);
  }

  openSession(session: AnalyticsSession): void {
    if (session.caseId) this.router.navigate(['/lawyer/cases/case-details', session.caseId]);
  }

  formatDate(value: string | null): string {
    if (!value) return '—';
    const d = new Date(value);
    return isNaN(d.getTime())
      ? '—'
      : d.toLocaleDateString('ar-EG', { day: '2-digit', month: 'long', year: 'numeric' });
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

  loadAll(): void {
    this.loading.set(true);
    this.error.set(false);
    const name = this.lawyerName();
    dashSubscribe(this.destroyRef, this.service.getCases(), (cases) => {
      dashSubscribe(this.destroyRef, this.service.getSessions(), (sessions) => {
        dashSubscribe(this.destroyRef, this.service.getLawyers(), (lawyers) => {
          const lawyerCases = cases.filter((c) => isCaseAssignedToLawyer(c, name));
          this.lawyerCases.set(lawyerCases);
          const caseIds = new Set(lawyerCases.map((c) => c.id));
          const lawyerSessions = sessions.filter((s) => s.caseId && caseIds.has(s.caseId));
          this.lawyerSessions.set(lawyerSessions);
          this.profileLawyer.set(lawyers.find((l) => l.name === name) ?? null);
          this.email.set(
            lawyerCases.find((c) => c.assignedLawyerEmail)?.assignedLawyerEmail?.trim() ?? '',
          );
          this.stats.set(lawyerProfileStats(lawyerCases, lawyerSessions));
          this.loading.set(false);
        });
      });
    });
  }
}
