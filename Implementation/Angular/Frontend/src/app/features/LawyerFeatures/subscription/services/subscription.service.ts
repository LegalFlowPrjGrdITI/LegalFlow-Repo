import { Injectable } from '@angular/core';
import { SubscriptionPlan, CurrentSubscription, Invoice } from '../models/subscription.model';

@Injectable({
  providedIn: 'root'
})
export class SubscriptionService {

  private currentSubscription: CurrentSubscription = {
    planName: 'Professional',
    price: 499,
    status: 'نشط'
  };


  private plans: SubscriptionPlan[] = [
    {
      id: 1,
      name: 'Basic',
      price: 199,
      period: 'شهرياً',
      features: [
        'قضايا غير محدودة',
        'رفع مستندات',
        'دعم فني'
      ]
    },
    {
      id: 2,
      name: 'Professional',
      price: 499,
      period: 'شهرياً',
      isPopular: true,
      features: [
        'كل مميزات Basic',
        'مساعد AI',
        'تخزين أكبر',
        'تقارير متقدمة'
      ]
    },
    {
      id: 3,
      name: 'Enterprise',
      price: 999,
      period: 'شهرياً',
      features: [
        'كل المميزات',
        'دعم مخصص',
        'API Access'
      ]
    }
  ];


  private invoices: Invoice[] = [
    {
      id: 1,
      invoiceNumber: '#INV-2024-001',
      date: '2026-08-01',
      amount: 499,
      status: 'مدفوع'
    },
    {
      id: 2,
      invoiceNumber: '#INV-2024-002',
      date: '2026-07-01',
      amount: 499,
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