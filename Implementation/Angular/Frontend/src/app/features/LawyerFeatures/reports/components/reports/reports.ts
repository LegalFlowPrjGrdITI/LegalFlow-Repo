import { CommonModule } from '@angular/common';
import { ChangeDetectorRef, Component, ElementRef, inject, OnInit, ViewChild } from '@angular/core';
import { factories, models, service } from 'powerbi-client';
import { EmbedConfig } from '../../models/embed-config.model';
import { ReportsService } from '../../services/reports.service';

@Component({
  selector: 'app-reports',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './reports.html',
  styleUrl: './reports.css',
})                                                                       
export class Reports implements OnInit {
  private readonly service = inject(ReportsService);
  private readonly cdr = inject(ChangeDetectorRef);

  @ViewChild('reportContainer', { static: false }) reportContainer?: ElementRef<HTMLDivElement>;

  loading = true;
  error = '';
  embedConfig: EmbedConfig | null = null;

  ngOnInit(): void {
    this.loadEmbedConfig();
  }

  loadEmbedConfig(): void {
    this.loading = true;
    this.error = '';

    this.service.getEmbedConfig().subscribe({
      next: (response) => {
        if (response.succeeded && response.data) {
          this.embedConfig = response.data;
          this.loading = false;
          this.cdr.detectChanges();
          this.embedReport();
        } else {
          this.error = response.message || 'تعذر تحميل التقرير.';
          this.loading = false;
          this.cdr.detectChanges();
        }
      },
      error: (err) => {
        this.error = err?.error?.message || 'تعذر الاتصال بخادم التقارير.';
        this.loading = false;
        this.cdr.detectChanges();
      },
    });
  }

  private embedReport(): void {
    if (!this.embedConfig || !this.reportContainer) return;

    const config = {
      type: 'report',
      tokenType: models.TokenType.Embed,
      accessToken: this.embedConfig.embedToken,
      embedUrl: this.embedConfig.embedUrl,
      id: this.embedConfig.reportId,
      permissions: models.Permissions.Read,
    };

    const powerbi = new service.Service(
      factories.hpmFactory,
      factories.wpmpFactory,
      factories.routerFactory,
    );
    powerbi.embed(this.reportContainer.nativeElement, config);
  }
}
