import { Component, inject } from '@angular/core';
import { SubscriptionService } from '../services/subscription.service'; 
import { SubscriptionPlan, Invoice, CurrentSubscription } from '../models/subscription.model';


@Component({
  selector: 'app-lawyer-subscription',
  standalone: true,
  templateUrl: './lawyer-subscription.component.html',
  styleUrl: './lawyer-subscription.component.css'
})
export class LawyerSubscriptionComponent {


  private subscriptionService = inject(SubscriptionService);


  currentSubscription!: CurrentSubscription;
  plans: SubscriptionPlan[] = [];
  invoices: Invoice[] = [];


  ngOnInit(){

    this.currentSubscription =
      this.subscriptionService.getCurrentSubscription();


    this.plans =
      this.subscriptionService.getPlans();


    this.invoices =
      this.subscriptionService.getInvoices();

  }


}