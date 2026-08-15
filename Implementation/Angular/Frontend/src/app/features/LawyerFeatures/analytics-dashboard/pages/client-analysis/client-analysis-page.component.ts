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
import { lucideCalendarDays, lucideScale, lucideUserPlus, lucideUsers } from '@ng-icons/lucide';
import { EChartsOption } from '../../../../../analytics-echarts';
import { AnalyticsDashboardService } from '../../services/analytics-dashboard.service';
import { DataRefreshService } from '../../services/data-refresh.service';
import { dashSubscribe } from '../../utils/dash-page';
import {
  AnalyticsCase,
  ClientAnalysisRow,
} from '../../models/dashboard.models';
import {
  aggregateClients,
  lastMonthKeys,
  newClientsByMonth,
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
  selector: 'app-client-analysis-page',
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
    provideIcons({ lucideUsers, lucideUserPlus, lucideScale, lucideCalendarDays }),
  ],
  templateUrl: './client-analysis-page.component.html',
  styleUrl: './client-analysis-page.component.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ClientAnalysisPageComponent implements OnInit {
  private readonly service = inject(AnalyticsDashboardService);
  private readonly router = inject(Router);
  private readonly dataRefreshService = inject(DataRefreshService);
  private readonly destroyRef = inject(DestroyRef);

  readonly loading = signal(true);
  readonly error = signal(false);

  readonly allCases = signal<AnalyticsCase[]>([]);
  readonly allClients = signal<ClientAnalysisRow[]>([]);
  readonly filterState = signal<DashboardFilterState>({ search: '' });

  readonly filteredClients = computed(() => {
    const search = this.filterState().search?.trim().toLowerCase() ?? '';
    if (!search) return this.allClients();
    return this.allClients().filter((row) =>
      row.clientName.toLowerCase().includes(search),
    );
  });

  readonly totalClients = computed(() => this.filteredClients().length);
  readonly newClients = computed(() => {
    const months = lastMonthKeys(6);
    return newClientsByMonth(this.allCases(), months).reduce((sum, i) => sum + i.count, 0);
  });
  readonly totalSessions = computed(() =>
    this.allClients().reduce((sum, row) => sum + row.totalSessions, 0),
  );
  readonly avgCasesPerClient = computed(() => {
    const total = this.allClients().reduce((sum, row) => sum + row.totalCases, 0);
    const count = this.allClients().length;
    return count ? Math.round((total / count) * 10) / 10 : 0;
  });

  readonly newClientsOption = computed<EChartsOption>(() => {
    const months = lastMonthKeys(6);
    const data = newClientsByMonth(this.allCases(), months);
    return {
      tooltip: chartTooltip({ trigger: 'axis' }),
      grid: { left: 8, right: 8, top: 16, bottom: 0, containLabel: true },
      xAxis: { type: 'category', data: data.map((i) => i.name), axisLabel: chartAxisLabel(), boundaryGap: false },
      yAxis: { type: 'value', minInterval: 1, axisLabel: chartAxisLabel(), splitLine: { lineStyle: { color: '#eef1f5' } } },
      series: [
        {
          name: 'عملاء جدد',
          type: 'line',
          data: data.map((i) => i.count),
          smooth: true,
          symbolSize: 8,
          lineStyle: { color: CHART_PALETTE[1], width: 3 },
          itemStyle: { color: CHART_PALETTE[1] },
          areaStyle: { color: 'rgba(22,185,165,0.10)' },
        },
      ],
    };
  });

  readonly topClientsOption = computed<EChartsOption>(() => {
    const data = [...this.allClients()]
      .sort((a, b) => b.totalCases - a.totalCases)
      .slice(0, 10);
    return {
      tooltip: chartTooltip({ trigger: 'axis', axisPointer: { type: 'shadow' } }),
      grid: { left: 8, right: 8, top: 16, bottom: 0, containLabel: true },
      xAxis: { type: 'value', minInterval: 1, axisLabel: chartAxisLabel(), splitLine: { lineStyle: { color: '#eef1f5' } } },
      yAxis: { type: 'category', data: data.map((i) => i.clientName).reverse(), axisLabel: chartAxisLabel() },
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

  readonly clientColumns: DashTableColumn<ClientAnalysisRow>[] = [
    { key: 'clientName', label: 'اسم العميل' },
    { key: 'totalCases', label: 'إجمالي القضايا', type: 'number' },
    { key: 'openCases', label: 'مفتوحة', type: 'number' },
    { key: 'activeCases', label: 'نشطة', type: 'number' },
    { key: 'totalSessions', label: 'الجلسات', type: 'number' },
    { key: 'upcomingSessions', label: 'جلسات قادمة', type: 'number' },
    { key: 'city', label: 'المدينة', format: (r) => r.city || '—' },
  ];

  ngOnInit(): void {
    this.loadAll();
    dashSubscribe(this.destroyRef, this.dataRefreshService.refreshSignal$, () => this.loadAll(true));
  }

  onFilterChange(state: DashboardFilterState): void {
    this.filterState.set(state);
  }

  onRowClick(row: ClientAnalysisRow): void {
    this.router.navigate(['/lawyer/analytics/clients', row.clientName]);
  }

  loadAll(refresh = false): void {
    this.loading.set(true);
    this.error.set(false);
    dashSubscribe(this.destroyRef, this.service.getCases(refresh), (cases) => {
      this.allCases.set(cases);
      dashSubscribe(this.destroyRef, this.service.getSessions(refresh), (sessions) => {
        this.allClients.set(aggregateClients(cases, sessions));
        this.loading.set(false);
      });
    });
  }
}
