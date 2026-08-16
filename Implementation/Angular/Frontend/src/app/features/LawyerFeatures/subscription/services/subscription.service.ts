import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { map } from 'rxjs/operators';
import {
  SubscriptionPlan,
  CurrentSubscription,
  Invoice
} from '../models/subscription.model';


@Injectable({
  providedIn: 'root'
})
export class SubscriptionService {


  private http = inject(HttpClient);


  private apiUrl =
    'https://localhost:7081/api/V1/Subscription';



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

    return this.http
      .get<any>(`${this.apiUrl}/me`);

  }



  getPlans(){

 return this.http
 .get<any>(`${this.apiUrl}/plans`)
 .pipe(
   map(res => res.data)
 );

}



  getInvoices(){

    return this.invoices;

  }



}