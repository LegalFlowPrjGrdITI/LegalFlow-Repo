import { ChangeDetectionStrategy, Component, DestroyRef, OnInit, computed, inject, signal } from '@angular/core';
import { Router } from '@angular/router';
import { NgxEchartsDirective } from 'ngx-echarts';
import { provideIcons } from '@ng-icons/core';
import { lucideBriefcase, lucideCalendarDays, lucideUserCheck, lucideUsers } from '@ng-icons/lucide';
import { EChartsOption } from '../../../../../analytics-echarts';
import { AnalyticsDashboardService } from '../../services/analytics-dashboard.service';
import { DataRefreshService } from '../../services/data-refresh.service';
import { dashSubscribe } from '../../utils/dash-page';
import {
  AnalyticsCase,
  AnalyticsLawyer,
  AnalyticsSession,
  LawyerAnalysisRow,
} from '../../models/dashboard.models';
import { aggregateLawyers } from '../../utils/aggregate';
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
  selector: 'app-lawyer-analysis-page',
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
    provideIcons({ lucideUsers, lucideBriefcase, lucideUserCheck, lucideCalendarDays }),
  ],
  templateUrl: './lawyer-analysis-page.component.html',
  styleUrl: './lawyer-analysis-page.component.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class LawyerAnalysisPageComponent implements OnInit {
  private readonly service = inject(AnalyticsDashboardService);
  private readonly dataRefreshService = inject(DataRefreshService);
  private readonly destroyRef = inject(DestroyRef);
  private readonly router = inject(Router);

  readonly loading = signal(true);
  readonly error = signal(false);

  readonly allLawyers = signal<LawyerAnalysisRow[]>([]);
  readonly filterState = signal<DashboardFilterState>({ search: '' });

  readonly filteredLawyers = computed(() => {
    const search = this.filterState().search?.trim().toLowerCase() ?? '';
    if (!search) return this.allLawyers();
    return this.allLawyers().filter((row) =>
      row.lawyerName.toLowerCase().includes(search),
    );
  });

  readonly totalLawyers = computed(() => this.allLawyers().length);
  readonly totalCases = computed(() =>
    this.allLawyers().reduce((sum, row) => sum + row.totalCases, 0),
  );
  readonly avgCasesPerLawyer = computed(() => {
    const total = this.totalCases();
    const count = this.allLawyers().length;
    return count ? Math.round((total / count) * 10) / 10 : 0;
  });
  readonly totalSessions = computed(() =>
    this.allLawyers().reduce((sum, row) => sum + row.totalSessions, 0),
  );
  readonly availableLawyers = computed(
    () => this.allLawyers().filter((row) => row.availability).length,
  );

  readonly casesByLawyerOption = computed<EChartsOption>(() => {
    const data = [...this.allLawyers()]
      .sort((a, b) => b.totalCases - a.totalCases)
      .slice(0, 10);
    return {
      tooltip: chartTooltip({ trigger: 'axis', axisPointer: { type: 'shadow' } }),
      grid: { left: 8, right: 8, top: 16, bottom: 0, containLabel: true },
      xAxis: { type: 'value', minInterval: 1, axisLabel: chartAxisLabel(), splitLine: { lineStyle: { color: '#eef1f5' } } },
      yAxis: { type: 'category', data: data.map((i) => i.lawyerName).reverse(), axisLabel: chartAxisLabel() },
      series: [
        {
          name: 'القضايا',
          type: 'bar',
          data: data.map((i) => i.totalCases).reverse(),
          itemStyle: { color: CHART_PALETTE[0], borderRadius: [0, 6, 6, 0] },
          barMaxWidth: 22,
        },
      ],
    };
  });

  readonly availabilityOption = computed<EChartsOption>(() => {
    const available = this.availableLawyers();
    const unavailable = Math.max(0, this.allLawyers().length - available);
    return {
      tooltip: chartTooltip(),
      series: [
        {
          name: 'المحامون',
          type: 'pie',
          radius: ['42%', '70%'],
          center: ['50%', '46%'],
          itemStyle: { borderRadius: 6, borderColor: '#fff', borderWidth: 2 },
          label: { fontFamily: CHART_FONT_FAMILY, color: CHART_TEXT_COLOR },
          data: [
            { name: 'متاح', value: available, itemStyle: { color: CHART_PALETTE[2] } },
            { name: 'غير متاح', value: unavailable, itemStyle: { color: CHART_PALETTE[4] } },
          ],
        },
      ],
    };
  });

  readonly lawyerColumns: DashTableColumn<LawyerAnalysisRow>[] = [
    { key: 'lawyerName', label: 'المحامي' },
    { key: 'experienceYears', label: 'سنوات الخبرة', type: 'number' },
    { key: 'totalCases', label: 'إجمالي القضايا', type: 'number' },
    { key: 'activeCases', label: 'نشطة', type: 'number' },
    { key: 'openCases', label: 'مفتوحة', type: 'number' },
    { key: 'closedCases', label: 'مغلقة', type: 'number' },
    { key: 'totalSessions', label: 'الجلسات', type: 'number' },
    {
      key: 'availability',
      label: 'التوفر',
      type: 'badge',
      badgeLabel: (r) => (r.availability ? 'متاح' : 'غير متاح'),
      badgeTone: (r) => (r.availability ? 'success' : 'neutral'),
    },
  ];

  ngOnInit(): void {
    this.loadAll();
    dashSubscribe(this.destroyRef, this.dataRefreshService.refreshSignal$, () => this.loadAll(true));
  }

  onFilterChange(state: DashboardFilterState): void {
    this.filterState.set(state);
  }

  onRowClick(row: LawyerAnalysisRow): void {
    this.openLawyerProfile(row.lawyerName);
  }

  onCasesByLawyerChartClick(event: { name: string }): void {
    const row = this.allLawyers().find((l) => l.lawyerName === event.name);
    if (row) this.openLawyerProfile(row.lawyerName);
  }

  private openLawyerProfile(name: string): void {
    this.router.navigate(['/lawyer/analytics/lawyers', name]);
  }

  loadAll(refresh = false): void {
    this.loading.set(true);
    this.error.set(false);
    dashSubscribe(this.destroyRef, this.service.getCases(refresh), (cases) => {
      dashSubscribe(this.destroyRef, this.service.getSessions(refresh), (sessions) => {
        this.loadLawyers(cases, sessions, refresh);
      });
    });
  }

  private loadLawyers(cases: AnalyticsCase[], sessions: AnalyticsSession[], refresh: boolean): void {
    dashSubscribe(this.destroyRef, this.service.getLawyers(refresh), (lawyers: AnalyticsLawyer[]) => {
      this.allLawyers.set(aggregateLawyers(cases, sessions, lawyers));
      this.loading.set(false);
    });
  }
}
