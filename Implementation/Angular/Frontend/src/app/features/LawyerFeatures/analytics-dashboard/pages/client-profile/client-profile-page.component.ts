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
import { lucideBriefcase, lucideCalendarDays, lucideClock, lucideFolderOpen } from '@ng-icons/lucide';
import { EChartsOption } from '../../../../../analytics-echarts';
import { AnalyticsDashboardService } from '../../services/analytics-dashboard.service';
import { dashSubscribe } from '../../utils/dash-page';
import { AnalyticsCase, AnalyticsSession, ClientProfileStats } from '../../models/dashboard.models';
import { CASE_STATUS_TONES, caseStatusLabel } from '../../models/status-labels';
import { countCasesByStatus, clientProfileStats } from '../../utils/aggregate';
import { KpiCardComponent } from '../../components/kpi-card/kpi-card.component';
import { ChartCardComponent } from '../../components/chart-card/chart-card.component';
import {
  DataTableComponent,
  DashTableColumn,
} from '../../components/data-table/data-table.component';
import { EmptyStateComponent } from '../../components/empty-state/empty-state.component';
import { ErrorStateComponent } from '../../components/error-state/error-state.component';
import { SkeletonLoaderComponent } from '../../components/skeleton-loader/skeleton-loader.component';
import { CHART_PALETTE, CHART_FONT_FAMILY, CHART_TEXT_COLOR, chartTooltip } from '../../components/chart-options';

@Component({
  selector: 'app-client-profile-page',
  standalone: true,
  imports: [
    NgxEchartsDirective,
    KpiCardComponent,
    ChartCardComponent,
    DataTableComponent,
    EmptyStateComponent,
    ErrorStateComponent,
    SkeletonLoaderComponent,
  ],
  providers: [
    provideIcons({ lucideBriefcase, lucideFolderOpen, lucideCalendarDays, lucideClock }),
  ],
  templateUrl: './client-profile-page.component.html',
  styleUrl: './client-profile-page.component.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ClientProfilePageComponent implements OnInit {
  private readonly service = inject(AnalyticsDashboardService);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly destroyRef = inject(DestroyRef);

  readonly loading = signal(true);
  readonly error = signal(false);

  readonly clientName = signal('');
  readonly clientCases = signal<AnalyticsCase[]>([]);
  readonly stats = signal<ClientProfileStats | null>(null);

  readonly casesByStatusOption = computed<EChartsOption>(() => {
    const data = countCasesByStatus(this.clientCases()).filter((i) => i.count > 0);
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

  readonly caseColumns: DashTableColumn<AnalyticsCase>[] = [
    { key: 'number', label: 'رقم القضية', width: '110px' },
    { key: 'title', label: 'العنوان' },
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
      this.clientName.set(params.get('clientName') ?? '');
      this.loadAll();
    });
  }

  goBack(): void {
    this.router.navigate(['/lawyer/analytics/clients']);
  }

  formatDate(value: string | null): string {
    if (!value) return '—';
    const d = new Date(value);
    return isNaN(d.getTime())
      ? '—'
      : d.toLocaleDateString('ar-EG', { day: '2-digit', month: 'long', year: 'numeric' });
  }

  loadAll(): void {
    this.loading.set(true);
    this.error.set(false);
    const name = this.clientName();
    dashSubscribe(this.destroyRef, this.service.getCases(), (cases) => {
      dashSubscribe(this.destroyRef, this.service.getSessions(), (sessions) => {
        const clientCases = cases.filter(
          (c) => c.clientName?.trim() === name,
        );
        this.clientCases.set(clientCases);
        this.stats.set(clientProfileStats(clientCases, this.filterSessions(sessions, clientCases)));
        this.loading.set(false);
      });
    });
  }

  private filterSessions(
    sessions: AnalyticsSession[],
    cases: AnalyticsCase[],
  ): AnalyticsSession[] {
    const caseIds = new Set(cases.map((c) => c.id));
    return sessions.filter((s) => s.caseId && caseIds.has(s.caseId));
  }
}
