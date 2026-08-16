import {
  ChangeDetectionStrategy,
  Component,
  DestroyRef,
  OnInit,
  computed,
  inject,
  signal,
} from '@angular/core';
// import { NgxEchartsDirective } from 'ngx-echarts';
import { provideIcons } from '@ng-icons/core';
import {
  lucideAlertTriangle,
  lucideCalendarClock,
  lucideCalendarDays,
  lucideCheckCircle,
  lucideClock,
} from '@ng-icons/lucide';
import { EChartsOption } from '../../../../../analytics-echarts';
import { AnalyticsDashboardService } from '../../services/analytics-dashboard.service';
import { DataRefreshService } from '../../services/data-refresh.service';
import { dashSubscribe } from '../../utils/dash-page';
import { AnalyticsSession } from '../../models/dashboard.models';
import {
  SESSION_STATUS_TONES,
  sessionStatusLabel,
} from '../../models/status-labels';
import {
  countSessionsByCourt,
  countSessionsByMonth,
  countSessionsByStatus,
  countSessionsByWeekday,
  isSessionMissed,
  isSessionToday,
  isSessionUpcoming,
  lastMonthKeys,
} from '../../utils/aggregate';
import { KpiCardComponent } from '../../components/kpi-card/kpi-card.component';
import { ChartCardComponent } from '../../components/chart-card/chart-card.component';
import {
  DataTableComponent,
  DashTableColumn,
} from '../../components/data-table/data-table.component';
import {
  DashboardFilterComponent,
  DashboardFilterState,
} from '../../components/dashboard-filter/dashboard-filter.component';
import { EmptyStateComponent } from '../../components/empty-state/empty-state.component';
import { ErrorStateComponent } from '../../components/error-state/error-state.component';
import { SkeletonLoaderComponent } from '../../components/skeleton-loader/skeleton-loader.component';
import { CHART_PALETTE, CHART_FONT_FAMILY, CHART_TEXT_COLOR, chartAxisLabel, chartTooltip } from '../../components/chart-options';

@Component({
  selector: 'app-sessions-analysis-page',
  standalone: true,
  imports: [
    // NgxEchartsDirective,
    KpiCardComponent,
    ChartCardComponent,
    DataTableComponent,
    DashboardFilterComponent,
    EmptyStateComponent,
    ErrorStateComponent,
    SkeletonLoaderComponent,
  ],
  providers: [
    provideIcons({
      lucideCalendarDays,
      lucideCalendarClock,
      lucideCheckCircle,
      lucideClock,
      lucideAlertTriangle,
    }),
  ],
  templateUrl: './sessions-analysis-page.component.html',
  styleUrl: './sessions-analysis-page.component.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class SessionsAnalysisPageComponent implements OnInit {
  private readonly service = inject(AnalyticsDashboardService);
  private readonly dataRefreshService = inject(DataRefreshService);
  private readonly destroyRef = inject(DestroyRef);

  readonly loading = signal(true);
  readonly error = signal(false);

  readonly allSessions = signal<AnalyticsSession[]>([]);
  readonly filterState = signal<DashboardFilterState>({ search: '' });

  readonly statusOptions = Object.entries(SESSION_STATUS_TONES).map(([key]) => ({
    value: key,
    label: sessionStatusLabel(Number(key)),
  }));

  readonly courtOptions = computed(() => {
    const map = new Map<string, string>();
    for (const s of this.allSessions()) {
      const name = s.courtName?.trim();
      if (name) map.set(name, name);
    }
    return [...map.entries()].map(([value, label]) => ({ value, label }));
  });

  readonly filteredSessions = computed(() => {
    const state = this.filterState();
    const search = state['search']?.trim().toLowerCase() ?? '';
    const status = state['status'] ?? '';
    const court = state['court'] ?? '';
    return this.allSessions().filter((s) => {
      if (status && s.status !== Number(status)) return false;
      if (court && s.courtName !== court) return false;
      if (search) {
        const haystack = [s.caseNumber, s.caseTitle, s.clientName, s.courtName, s.title]
          .filter((v): v is string => !!v)
          .join(' ')
          .toLowerCase();
        if (!haystack.includes(search)) return false;
      }
      return true;
    });
  });

  readonly totalSessions = computed(() => this.filteredSessions().length);
  readonly todaySessions = computed(() => this.filteredSessions().filter((s) => isSessionToday(s)).length);
  readonly upcomingSessions = computed(() => this.filteredSessions().filter((s) => isSessionUpcoming(s)).length);
  readonly completedSessions = computed(() => this.filteredSessions().filter((s) => s.status === 2).length);
  readonly missedSessions = computed(() => this.filteredSessions().filter((s) => isSessionMissed(s)).length);

  readonly sessionsByStatusOption = computed<EChartsOption>(() => {
    const data = countSessionsByStatus(this.filteredSessions()).filter((i) => i.count > 0);
    return {
      tooltip: chartTooltip(),
      legend: { bottom: 0, type: 'scroll', textStyle: { fontFamily: CHART_FONT_FAMILY, color: CHART_TEXT_COLOR } },
      series: [
        {
          name: 'الجلسات',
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

  readonly sessionsByCourtOption = computed<EChartsOption>(() => {
    const data = countSessionsByCourt(this.filteredSessions()).slice(0, 8);
    return {
      tooltip: chartTooltip({ trigger: 'axis', axisPointer: { type: 'shadow' } }),
      grid: { left: 8, right: 8, top: 16, bottom: 0, containLabel: true },
      xAxis: { type: 'value', minInterval: 1, axisLabel: chartAxisLabel(), splitLine: { lineStyle: { color: '#eef1f5' } } },
      yAxis: { type: 'category', data: data.map((i) => i.name).reverse(), axisLabel: chartAxisLabel() },
      series: [
        {
          name: 'الجلسات',
          type: 'bar',
          data: data.map((i) => i.count).reverse(),
          itemStyle: { color: CHART_PALETTE[1], borderRadius: [0, 6, 6, 0] },
          barMaxWidth: 26,
        },
      ],
    };
  });

  readonly sessionsByWeekdayOption = computed<EChartsOption>(() => {
    const data = countSessionsByWeekday(this.filteredSessions());
    return {
      tooltip: chartTooltip({ trigger: 'axis' }),
      grid: { left: 8, right: 8, top: 16, bottom: 0, containLabel: true },
      xAxis: { type: 'category', data: data.map((i) => i.name), axisLabel: chartAxisLabel() },
      yAxis: { type: 'value', minInterval: 1, axisLabel: chartAxisLabel(), splitLine: { lineStyle: { color: '#eef1f5' } } },
      series: [
        {
          name: 'الجلسات',
          type: 'bar',
          data: data.map((i) => i.count),
          itemStyle: { color: CHART_PALETTE[0], borderRadius: [6, 6, 0, 0] },
          barMaxWidth: 34,
        },
      ],
    };
  });

  readonly sessionsByMonthOption = computed<EChartsOption>(() => {
    const months = lastMonthKeys(6);
    const data = countSessionsByMonth(this.filteredSessions(), months);
    return {
      tooltip: chartTooltip({ trigger: 'axis' }),
      grid: { left: 8, right: 8, top: 16, bottom: 0, containLabel: true },
      xAxis: { type: 'category', data: data.map((i) => i.name), axisLabel: chartAxisLabel(), boundaryGap: false },
      yAxis: { type: 'value', minInterval: 1, axisLabel: chartAxisLabel(), splitLine: { lineStyle: { color: '#eef1f5' } } },
      series: [
        {
          name: 'الجلسات',
          type: 'line',
          data: data.map((i) => i.count),
          smooth: true,
          symbolSize: 8,
          lineStyle: { color: CHART_PALETTE[0], width: 3 },
          itemStyle: { color: CHART_PALETTE[0] },
          areaStyle: { color: 'rgba(23,59,99,0.08)' },
        },
      ],
    };
  });

  readonly sessionColumns: DashTableColumn<AnalyticsSession>[] = [
    { key: 'date', label: 'التاريخ', type: 'date', width: '120px' },
    { key: 'caseNumber', label: 'رقم القضية', width: '110px' },
    { key: 'caseTitle', label: 'القضية' },
    { key: 'clientName', label: 'العميل' },
    { key: 'courtName', label: 'المحكمة' },
    {
      key: 'status',
      label: 'الحالة',
      type: 'badge',
      badgeLabel: (r) => sessionStatusLabel(r.status),
      badgeTone: (r) => SESSION_STATUS_TONES[r.status],
    },
  ];

  ngOnInit(): void {
    this.loadAll();
    dashSubscribe(this.destroyRef, this.dataRefreshService.refreshSignal$, () => this.loadAll(true));
  }

  onFilterChange(state: DashboardFilterState): void {
    this.filterState.set(state);
  }

  loadAll(refresh = false): void {
    this.loading.set(true);
    this.error.set(false);
    dashSubscribe(this.destroyRef, this.service.getSessions(refresh), (sessions) => {
      this.allSessions.set(sessions);
      this.loading.set(false);
    });
  }
}
