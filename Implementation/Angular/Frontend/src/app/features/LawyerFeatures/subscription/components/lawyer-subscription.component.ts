import { ChangeDetectorRef, Component, OnInit, signal } from '@angular/core';
import { CurrentSubscription, Invoice, SubscriptionPlan } from '../models/subscription.model';
import { SubscriptionService } from '../services/subscription.service';

@Component({
  selector: 'app-lawyer-subscription',
  templateUrl: './lawyer-subscription.component.html',
  styleUrls: ['./lawyer-subscription.component.css'],
})
export class LawyerSubscriptionComponent implements OnInit {
  plans: SubscriptionPlan[] = [];
  currentSubscription!: CurrentSubscription | null;
  invoices: Invoice[] = [];

  isLoading = signal(false);

  // Signal لتتبع حالة التحميل عند الضغط على زر اختيار باقة معينة
  loadingPlanId = signal<string | null>(null);

  constructor(
    private subscriptionService: SubscriptionService,
    private cdr: ChangeDetectorRef,
  ) {}

  ngOnInit(): void {
    this.loadSubscriptionData();
  }

  loadSubscriptionData(): void {
    this.isLoading.set(true);

    // 1. جلب اشتراك المستخدم الحالي
    this.subscriptionService.getCurrentSubscription().subscribe({
      next: (res: any) => {
        this.currentSubscription = res.data ?? res;

        // 2. جلب الباقات المتاحة بعد التأكد من بيانات الاشتراك الحالي
        this.subscriptionService.getPlans().subscribe({
          next: (planRes: any) => {
            const rawPlans = planRes.data ?? planRes;

            this.plans = rawPlans.map((plan: any) => ({
              ...plan,
              period: 'شهرياً',
              features: [
                `مساعد AI يومي: ${plan.dailyAiQuota}`,
                `حجم الملف: ${plan.maxFileSizeInBytes}`,
                `التخزين: ${plan.storageLimitInBytes}`,
              ],
              isPopular: plan.name.toLowerCase().includes('premium'),
              // مطابقة الباقة مع الباقة الحالية للمستخدم
              isCurrent: this.currentSubscription
                ? this.currentSubscription.planName === plan.name
                : false,
            }));
            this.isLoading.set(false);

            this.cdr.detectChanges();
          },
          error: (err) => {
            (console.error('Plans Error:', err), this.isLoading.set(false));
          },
        });

        this.cdr.detectChanges();
      },
      error: (err) => console.error('Current Subscription Error:', err),
    });

    // 3. جلب سجل الفواتير
    this.invoices = this.subscriptionService.getInvoices();
    this.isLoading.set(false);

    this.cdr.detectChanges();
  }

  choosePlan(plan: SubscriptionPlan): void {
    if (this.loadingPlanId()) return;

    this.loadingPlanId.set(plan.id);

    this.subscriptionService.createCheckout(plan.id).subscribe({
      next: (res: any) => {
        const data = res.data ?? res;

        if (data?.checkoutUrl) {
          window.location.href = data.checkoutUrl;
        } else {
          console.error('Checkout URL missing in response:', res);
          this.loadingPlanId.set(null);
        }
      },
      error: (err) => {
        console.error('Checkout Error:', err);
        this.loadingPlanId.set(null);
      },
    });
  }
}
