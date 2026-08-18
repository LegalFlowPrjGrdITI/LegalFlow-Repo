// success.component.ts
import { Component, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { LucideAngularModule, CheckCircle2, ArrowRight, Download } from 'lucide-angular';

@Component({
  selector: 'app-subscription-success',
  standalone: true,
  imports: [CommonModule, RouterLink, LucideAngularModule],
  template: `
    <div class="min-h-screen bg-slate-50 flex items-center justify-center p-4">
      <div class="max-w-md w-full bg-white rounded-2xl shadow-xl p-8 text-center border border-slate-100">
        <!-- Status Icon -->
        <div class="w-16 h-16 bg-emerald-100 rounded-full flex items-center justify-center mx-auto mb-6">
          <lucide-icon [img]="CheckIcon" class="w-10 h-10 text-emerald-600" />
        </div>

        <!-- Title & Subtitle -->
        <h1 class="text-2xl font-bold text-slate-900 mb-2">Payment Successful!</h1>
        <p class="text-slate-600 text-sm mb-6">
          Thank you for your payment. Your transaction has been completed successfully.
        </p>

        <!-- Invoice Details Box -->
        @if (invoiceId) {
          <div class="bg-slate-50 rounded-xl p-4 mb-6 border border-slate-200/60 text-left">
            <span class="text-xs uppercase tracking-wider text-slate-400 font-semibold block mb-1">
              Invoice Reference
            </span>
            <p class="text-sm font-mono text-slate-800 break-all select-all font-medium">
              {{ invoiceId }}
            </p>
          </div>
        }

        <!-- Actions -->
        <div class="space-y-3">
          <a
            routerLink="/dashboard"
            class="w-full inline-flex items-center justify-center gap-2 bg-indigo-600 hover:bg-indigo-700 text-white font-medium py-3 px-4 rounded-xl transition-colors shadow-sm"
          >
            <span>Go to Dashboard</span>
            <lucide-icon [img]="ArrowRightIcon" class="w-4 h-4" />
          </a>

          <button
            (click)="downloadInvoice()"
            class="w-full inline-flex items-center justify-center gap-2 bg-white hover:bg-slate-50 text-slate-700 border border-slate-200 font-medium py-3 px-4 rounded-xl transition-colors"
          >
            <lucide-icon [img]="DownloadIcon" class="w-4 h-4 text-slate-500" />
            <span>Download Receipt</span>
          </button>
        </div>
      </div>
    </div>
  `
})
export class SuccessComponent implements OnInit {
  private route = inject(ActivatedRoute);

  invoiceId: string | null = null;

  readonly CheckIcon = CheckCircle2;
  readonly ArrowRightIcon = ArrowRight;
  readonly DownloadIcon = Download;

  ngOnInit(): void {
    this.invoiceId = this.route.snapshot.queryParamMap.get('invoiceId');
  }

  downloadInvoice(): void {
    if (this.invoiceId) {
      // Add logic to call your API endpoint to fetch the PDF invoice
      console.log('Downloading receipt for invoice:', this.invoiceId);
    }
  }
}