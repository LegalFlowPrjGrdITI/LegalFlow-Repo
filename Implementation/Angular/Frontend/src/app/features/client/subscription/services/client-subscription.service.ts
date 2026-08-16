import { Injectable } from '@angular/core';

import {
  SubscriptionPlan,
  CurrentSubscription,
  Invoice
} from '../models/client-subscription.model';



@Injectable({
  providedIn: 'root'
})
export class ClientSubscriptionService {



  private currentSubscription: CurrentSubscription = {

    planName: 'Premium',

    price: 199,

    period: 'شهرياً',

    status: 'نشط',

    renewalDate: '2026-09-01'

  };




  private plans: SubscriptionPlan[] = [


    {
      id: 1,

      name: 'Basic',

      price: 0,

      period: 'شهرياً',

      features: [

        'عدد محدود من القضايا',

        'رفع المستندات',

        'استشارات محدودة'

      ]

    },



    {
      id: 2,

      name: 'Premium',

      price: 199,

      period: 'شهرياً',

      isPopular: true,

      isCurrent: true,

      features: [

        'قضايا أكثر',

        'استشارات قانونية',

        'تحليل المستندات',

        'التواصل مع المحامين'

      ]

    },



    {
      id: 3,

      name: 'Business',

      price: 499,

      period: 'شهرياً',

      features: [

        'كل مميزات Premium',

        'دعم أسرع',

        'مميزات إضافية'

      ]

    }


  ];





  private invoices: Invoice[] = [


    {

      id: 1,

      invoiceNumber: '#INV-CLIENT-001',

      date: '2026-08-01',

      amount: 199,

      status: 'مدفوع'

    },



    {

      id: 2,

      invoiceNumber: '#INV-CLIENT-002',

      date: '2026-07-01',

      amount: 199,

      status: 'مدفوع'

    }


  ];





  getCurrentSubscription(){

    return this.currentSubscription;

  }




  getPlans(){

    return this.plans;

  }




  getInvoices(){

    return this.invoices;

  }



}