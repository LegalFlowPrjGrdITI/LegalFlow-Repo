import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { map } from 'rxjs/operators';
import { environment } from '../../../../environments/environment';
import { Invoice } from '../models/subscription.model';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root',
})
export class SubscriptionService {
  private http = inject(HttpClient);

  private apiUrl = environment.BACK_API_URL + 'Subscription';

  private invoices: Invoice[] = [
    {
      id: 1,
      invoiceNumber: '#INV-2024-001',
      date: '2026-08-01',
      amount: 499,
      status: 'مدفوع',
    },
    {
      id: 2,
      invoiceNumber: '#INV-2024-002',
      date: '2026-07-01',
      amount: 499,
      status: 'مدفوع',
    },
  ];

  getCurrentSubscription() {
    return this.http.get<any>(`${this.apiUrl}/me`);
  }

  getPlans() {
    return this.http.get<any>(`${this.apiUrl}/plans`).pipe(map((res) => res.data));
  }

  getInvoices() {
    return this.invoices;
  }

  createCheckout(planId: string): Observable<any> {
    return this.http.post<any>(`${this.apiUrl}/checkout`, { planId });
  }
}
