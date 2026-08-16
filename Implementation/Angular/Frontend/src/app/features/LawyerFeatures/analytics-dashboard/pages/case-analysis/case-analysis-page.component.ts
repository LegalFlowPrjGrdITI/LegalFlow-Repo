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
import { lucideBriefcase, lucideActivity, lucideFolderOpen, lucideShieldAlert, lucideLock } from '@ng-icons/lucide';
import { EChartsOption } from '../../../../../analytics-echarts';
import { AnalyticsDashboardService } from '../../services/analytics-dashboard.service';
import { DataRefreshService } from '../../services/data-refresh.service';
import { dashSubscribe } from '../../utils/dash-page';
import { AnalyticsCase, AnalyticsSession } from '../../models/dashboard.models';
import {
  CASE_STATUS_LABELS,
  CASE_STATUS_TONES,
  caseStatusLabel,
  riskLevelLabel,
} from '../../models/status-labels';
import {
  RISK_LEVEL_TONES,
} from '../../models/status-labels';
import {
  countCaseOutcomes,
  countCasesByCourt,
  countCasesByMonthAndRisk,
  countCasesByStatus,
  dormantCases,
  lastMonthKeys,
  winRate,
  type DormantCaseRow,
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
  selector: 'app-case-analysis-page',
  standalone: true,
  imports: [
    NgxEchartsDirective,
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
      lucideBriefcase,
      lucideActivity,
      lucideFolderOpen,
      lucideShieldAlert,
      lucideLock,
    }),
  ],
  templateUrl: './case-analysis-page.component.html',
  styleUrl: './case-analysis-page.component.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class CaseAnalysisPageComponent implements OnInit {
  private readonly service = inject(AnalyticsDashboardService);
  private readonly dataRefreshService = inject(DataRefreshService);
  private readonly destroyRef = inject(DestroyRef);
  private readonly router = inject(Router);
  private readonly route = inject(ActivatedRoute);

  readonly loading = signal(true);
  readonly error = signal(false);

  readonly allCases = signal<AnalyticsCase[]>([]);
  readonly allSessions = signal<AnalyticsSession[]>([]);
  readonly filterState = signal<DashboardFilterState>({ search: '' });

  readonly statusOptions = [
    ...Object.entries(CASE_STATUS_TONES).map(([key]) => ({
      value: key,
      label: caseStatusLabel(Number(key)),
    })),
    { value: 'open', label: 'لم تنتهى بعد' },
  ];

  readonly courtOptions = computed(() => {
    const map = new Map<string, string>();
    for (const c of this.allCases()) {
      const name = c.courtName?.trim();
      if (name) map.set(name, name);
    }
    return [...map.entries()].map(([value, label]) => ({ value, label }));
  });

  readonly filteredCases = computed(() => {
    const state = this.filterState();
    const search = state['search']?.trim().toLowerCase() ?? '';
    const status = state['status'] ?? '';
    const court = state['court'] ?? '';
    return this.allCases().filter((c) => {
      if (status) {
        if (status === 'open') {
          if (c.status === 4 || c.status === 7 || c.status === 8) return false;
        } else if (c.status !== Number(status)) {
          return false;
        }
      }
      if (court && c.courtName !== court) return false;
      if (search) {
        const haystack = [c.number, c.title, c.clientName, c.courtName, c.type]
          .filter((v): v is string => !!v)
          .join(' ')
          .toLowerCase();
        if (!haystack.includes(search)) return false;
      }
      return true;
    });
  });

  readonly totalCases = computed(() => this.filteredCases().length);
  readonly activeCases = computed(() => this.filteredCases().filter((c) => c.status === 1).length);
  readonly openCases = computed(() => this.filteredCases().filter((c) => c.status === 2).length);
  readonly closedCases = computed(() => this.filteredCases().filter((c) => c.status === 4).length);
  readonly highRiskCases = computed(
    () => this.filteredCases().filter((c) => riskLevelLabel(c.riskLevel) === 'مرتفع').length,
  );

  readonly casesByStatusOption = computed<EChartsOption>(() => {
    const data = countCasesByStatus(this.filteredCases()).filter((i) => i.count > 0);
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

  readonly casesByCourtOption = computed<EChartsOption>(() => {
    const data = countCasesByCourt(this.filteredCases()).slice(0, 8);
    return {
      tooltip: chartTooltip({ trigger: 'axis', axisPointer: { type: 'shadow' } }),
      grid: { left: 8, right: 8, top: 16, bottom: 0, containLabel: true },
      xAxis: { type: 'value', minInterval: 1, axisLabel: chartAxisLabel(), splitLine: { lineStyle: { color: '#eef1f5' } } },
      yAxis: { type: 'category', data: data.map((i) => i.name).reverse(), axisLabel: chartAxisLabel() },
      series: [
        {
          name: 'القضايا',
          type: 'bar',
          data: data.map((i) => i.count).reverse(),
          itemStyle: { color: CHART_PALETTE[1], borderRadius: [0, 6, 6, 0] },
          barMaxWidth: 26,
        },
      ],
    };
  });

  readonly casesByMonthRiskOption = computed<EChartsOption>(() => {
    const months = lastMonthKeys(6);
    const result = countCasesByMonthAndRisk(this.filteredCases(), months);
    const riskColors: Record<string, string> = {
      منخفض: '#20b486',
      متوسط: '#f0ad00',
      مرتفع: '#dc3545',
      'غير محدد': '#94a3b8',
    };
    return {
      tooltip: chartTooltip({ trigger: 'axis', axisPointer: { type: 'shadow' } }),
      legend: { top: 0, textStyle: { fontFamily: CHART_FONT_FAMILY, color: CHART_TEXT_COLOR } },
      grid: { left: 8, right: 8, top: 34, bottom: 0, containLabel: true },
      xAxis: { type: 'category', data: result.months, axisLabel: chartAxisLabel() },
      yAxis: { type: 'value', minInterval: 1, axisLabel: chartAxisLabel(), splitLine: { lineStyle: { color: '#eef1f5' } } },
      series: result.series.map((s) => ({
        name: s.name,
        type: 'bar' as const,
        stack: 'risk',
        data: s.data,
        itemStyle: { color: riskColors[s.name] ?? '#94a3b8' },
        barMaxWidth: 34,
      })),
    };
  });

  readonly winRatePercent = computed<number>(() =>
    Math.round(winRate(this.filteredCases()) ?? 0),
  );

  readonly caseOutcomesOption = computed<EChartsOption>(() => {
    const o = countCaseOutcomes(this.filteredCases());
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

  readonly dormantRows = computed<DormantCaseRow[]>(() =>
    dormantCases(this.allCases(), this.allSessions(), 30),
  );

  readonly caseColumns: DashTableColumn<AnalyticsCase>[] = [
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
    {
      key: 'riskLevel',
      label: 'مخاطر القضية',
      type: 'badge',
      badgeLabel: (r) => riskLevelLabel(r.riskLevel),
      badgeTone: (r) => RISK_LEVEL_TONES[riskLevelLabel(r.riskLevel)],
    },
    { key: 'courtName', label: 'المحكمة' },
    { key: 'createdAt', label: 'تاريخ الإنشاء', type: 'date', width: '120px' },
  ];

  readonly dormantColumns: DashTableColumn<DormantCaseRow>[] = [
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
    {
      key: 'idleDays',
      label: 'آخر نشاط',
      format: (r) => `منذ ${r.idleDays} يوم`,
    },
  ];

  ngOnInit(): void {
    dashSubscribe(this.destroyRef, this.route.queryParams, (params) => {
      const status = params['status'];
      if (status) this.filterState.set({ search: '', status });
    });
    this.loadAll();
    dashSubscribe(this.destroyRef, this.dataRefreshService.refreshSignal$, () => this.loadAll(true));
  }

  onFilterChange(state: DashboardFilterState): void {
    this.filterState.set(state);
  }

  onStatusChartClick(event: { name: string }): void {
    const entry = Object.entries(CASE_STATUS_LABELS).find(([, label]) => label === event.name);
    if (!entry) return;
    this.navigateToStatus(entry[0]);
  }

  onOutcomesChartClick(event: { name: string }): void {
    const map: Record<string, string> = { مكسبة: '7', خاسرة: '8', مغلقة: '4', 'لم تنتهى بعد': 'open' };
    const status = map[event.name];
    if (status) this.navigateToStatus(status);
  }

  private navigateToStatus(status: string): void {
    this.router.navigate(['/lawyer/analytics/cases'], {
      queryParams: { status },
      queryParamsHandling: 'merge',
    });
  }

  openCase(row: AnalyticsCase): void {
    this.router.navigate(['/lawyer/cases/case-details', row.id]);
  }

  loadAll(refresh = false): void {
    this.loading.set(true);
    this.error.set(false);
    dashSubscribe(this.destroyRef, this.service.getCases(refresh), (cases) => {
      this.allCases.set(cases);
      this.loading.set(false);
    });
    dashSubscribe(this.destroyRef, this.service.getSessions(refresh), (sessions) => {
      this.allSessions.set(sessions);
    });
  }
}
