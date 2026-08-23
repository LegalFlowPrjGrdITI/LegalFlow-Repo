import { CommonModule } from '@angular/common';
import { Component, OnInit, inject, signal } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { JwtService } from '../../../../auth/services/Decode.service';
import { SubscriptionService } from '../../services/subscription.service';

/**
 * صفحة الرجوع من Stripe.
 * مبتفترضش إن الدفع تم — بتبعت session_id للسيرفر واللي بيسأل Stripe بنفسه.
 * كده الاشتراك بيتفعّل من غير ما نحتاج webhook (مش بيوصل للـ localhost).
 */
@Component({
  selector: 'app-subscription-success',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './success-component.html',
  styleUrl: './success-component.css',
})
export class SuccessComponent implements OnInit {
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly subscriptionService = inject(SubscriptionService);
  private readonly jwt = inject(JwtService);

  readonly state = signal<'confirming' | 'done' | 'failed'>('confirming');
  readonly message = signal('جاري تأكيد عملية الدفع...');
  readonly planName = signal<string | null>(null);

  ngOnInit(): void {
    const sessionId = this.route.snapshot.queryParamMap.get('session_id');

    if (!sessionId) {
      this.state.set('failed');
      this.message.set('لم نتمكن من التعرف على عملية الدفع.');
      return;
    }

    this.subscriptionService.confirmCheckout(sessionId).subscribe({
      next: (res) => {
        if (res.succeeded) {
          this.state.set('done');
          this.planName.set(res.data || null);
          this.message.set(res.message || 'تم تفعيل اشتراكك بنجاح.');
          return;
        }

        this.state.set('failed');
        this.message.set(res.message || 'تعذر تأكيد عملية الدفع.');
      },
      error: (err) => {
        this.state.set('failed');
        this.message.set(err?.error?.message ?? 'تعذر تأكيد عملية الدفع.');
      },
    });
  }

  goToSubscription(): void {
    this.router.navigate([this.subscriptionRoute()]);
  }

  private subscriptionRoute(): string {
    const role = (this.jwt.getRole() ?? '').toLowerCase();

    return role === 'client' || role === 'tempclient'
      ? '/client/subscription'
      : '/lawyer/subscription';
  }
}
