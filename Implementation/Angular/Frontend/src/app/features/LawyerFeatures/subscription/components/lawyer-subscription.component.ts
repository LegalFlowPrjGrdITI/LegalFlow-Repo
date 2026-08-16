import { Component, ChangeDetectorRef, OnInit, signal } from '@angular/core';
import { SubscriptionService } from '../services/subscription.service';
import { SubscriptionPlan, CurrentSubscription, Invoice } from '../models/subscription.model';

@Component({
  selector: 'app-lawyer-subscription',
  templateUrl: './lawyer-subscription.component.html',
  styleUrls: ['./lawyer-subscription.component.css']
})
export class LawyerSubscriptionComponent implements OnInit {

  plans: SubscriptionPlan[] = [];
  currentSubscription!: CurrentSubscription | null;
  invoices: Invoice[] = [];

  isLoading = true;
  
  // Signal لتتبع الـ Plan ID الحالية التي يتم معالجة دفعها
  loadingPlanId = signal<string | null>(null);

  constructor(
    private subscriptionService: SubscriptionService,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    this.loadSubscriptionData();
  }

  loadSubscriptionData(): void {
    this.isLoading = true;

    this.subscriptionService.getPlans().subscribe({
      next: (res: any) => {
        const plans = res.data ?? res;

        this.plans = plans.map((plan: any) => ({
          ...plan,
          period: 'شهرياً',
          features: [
            `مساعد AI يومي: ${plan.dailyAiQuota}`,
            `حجم الملف: ${plan.maxFileSizeInBytes}`,
            `التخزين: ${plan.storageLimitInBytes}`
          ],
          isPopular: plan.name.includes('Premium'),
          isCurrent: false
        }));

        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('Plans Error:', err);
      }
    });

    this.subscriptionService.getCurrentSubscription().subscribe({
      next: (res: any) => {
        this.currentSubscription = res.data ?? res;
        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('Current Subscription Error:', err);
      }
    });

    this.invoices = this.subscriptionService.getInvoices();
    this.isLoading = false;
    this.cdr.detectChanges();
  }

  choosePlan(plan: SubscriptionPlan): void {
    if (this.loadingPlanId()) return;

    // تفعيل حالة التحميل للباقة المختارة
    this.loadingPlanId.set(plan.id);

    this.subscriptionService.createCheckout(plan.id).subscribe({
      next: (res: any) => {
        const data = res.data ?? res;
        
        // إعادة التوجيه لصفحة Stripe Checkout
        if (data?.checkoutUrl) {
          window.location.href = data.checkoutUrl;
        } else {
          console.error('Checkout URL not found');
          this.loadingPlanId.set(null);
        }
      },
      error: (err) => {
        console.error('Checkout Error:', err);
        this.loadingPlanId.set(null);
      }
    });
  }
}