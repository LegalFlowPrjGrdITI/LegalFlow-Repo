// cancel.component.ts
import { Component, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { LucideAngularModule, XCircle, RotateCcw, HelpCircle } from 'lucide-angular';

@Component({
  selector: 'app-subscription-cancel',
  standalone: true,
  imports: [CommonModule, RouterLink, LucideAngularModule],
  template: `
    <div class="min-h-screen bg-slate-50 flex items-center justify-center p-4">
      <div class="max-w-md w-full bg-white rounded-2xl shadow-xl p-8 text-center border border-slate-100">
        <!-- Status Icon -->
        <div class="w-16 h-16 bg-amber-100 rounded-full flex items-center justify-center mx-auto mb-6">
          <lucide-icon [img]="CancelIcon" class="w-10 h-10 text-amber-600" />
        </div>

        <!-- Title & Subtitle -->
        <h1 class="text-2xl font-bold text-slate-900 mb-2">Checkout Canceled</h1>
        <p class="text-slate-600 text-sm mb-6">
          Your payment was not processed. No charges were made to your account.
        </p>

        <!-- Invoice Details Box -->
        @if (invoiceId) {
          <div class="bg-slate-50 rounded-xl p-4 mb-6 border border-slate-200/60 text-left">
            <span class="text-xs uppercase tracking-wider text-slate-400 font-semibold block mb-1">
              Pending Invoice Reference
            </span>
            <p class="text-sm font-mono text-slate-700 break-all select-all">
              {{ invoiceId }}
            </p>
          </div>
        }

        <!-- Actions -->
        <div class="space-y-3">
          <a
            routerLink="/pricing"
            class="w-full inline-flex items-center justify-center gap-2 bg-indigo-600 hover:bg-indigo-700 text-white font-medium py-3 px-4 rounded-xl transition-colors shadow-sm"
          >
            <lucide-icon [img]="RetryIcon" class="w-4 h-4" />
            <span>Try Again</span>
          </a>

          <a
            routerLink="/support"
            class="w-full inline-flex items-center justify-center gap-2 bg-white hover:bg-slate-50 text-slate-700 border border-slate-200 font-medium py-3 px-4 rounded-xl transition-colors"
          >
            <lucide-icon [img]="HelpIcon" class="w-4 h-4 text-slate-500" />
            <span>Contact Support</span>
          </a>
        </div>
      </div>
    </div>
  `
})
export class CancelComponent implements OnInit {
  private route = inject(ActivatedRoute);

  invoiceId: string | null = null;

  readonly CancelIcon = XCircle;
  readonly RetryIcon = RotateCcw;
  readonly HelpIcon = HelpCircle;

  ngOnInit(): void {
    this.invoiceId = this.route.snapshot.queryParamMap.get('invoiceId');
  }
}