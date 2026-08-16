import { Component, ChangeDetectorRef, OnInit } from '@angular/core';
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


  constructor(
    private subscriptionService: SubscriptionService,
    private cdr: ChangeDetectorRef
  ) {}


  ngOnInit(): void {
    this.loadSubscriptionData();
  }


  loadSubscriptionData(): void {

    this.isLoading = true;


    // Get Plans from Backend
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

          // مؤقتاً للـ UI فقط
          isPopular: plan.name.includes('Premium'),

          isCurrent: false

        }));


        this.cdr.detectChanges();

      },


      error: (err) => {
        console.error('Plans Error:', err);
      }

    });



    // Current Subscription
    this.subscriptionService.getCurrentSubscription().subscribe({

      next: (res: any) => {

        this.currentSubscription = res.data ?? res;

        this.cdr.detectChanges();

      },


      error: (err) => {

        console.error('Current Subscription Error:', err);

      }

    });



    // Fake invoices لحد ما الباك يجهزها
    this.invoices = this.subscriptionService.getInvoices();


    this.isLoading = false;

    this.cdr.detectChanges();

  }



  choosePlan(plan: SubscriptionPlan): void {

    console.log('Selected Plan:', plan);

  }

}