import { Component, inject } from '@angular/core';
import { ClientSubscriptionService } from '../../services/client-subscription.service';
import {
  SubscriptionPlan,
  CurrentSubscription,
  Invoice
} from '../../models/client-subscription.model';


@Component({
  selector: 'app-client-subscription',
  standalone: true,
  imports: [],
  templateUrl: './client-subscription.html',
  styleUrl: './client-subscription.css'
})
export class ClientSubscriptionComponent {


  private readonly subscriptionService =
    inject(ClientSubscriptionService);



  currentSubscription!: CurrentSubscription;

  plans: SubscriptionPlan[] = [];

  invoices: Invoice[] = [];



  ngOnInit(): void {


    this.currentSubscription =
      this.subscriptionService.getCurrentSubscription();



    this.plans =
      this.subscriptionService.getPlans();



    this.invoices =
      this.subscriptionService.getInvoices();


  }


}