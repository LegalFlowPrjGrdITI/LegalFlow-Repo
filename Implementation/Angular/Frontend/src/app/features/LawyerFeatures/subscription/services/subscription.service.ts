import { HttpClient, HttpContext } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable, map } from 'rxjs';
import { SKIP_SPINNER } from '../../../../core/Context/skip-spinner';
import { Response } from '../../../../core/models/Response/response-result';
import { environment } from '../../../../environments/environment';
import {
  CurrentSubscription,
  Invoice,
  MySubscriptionDetails,
  SubscriptionPlan,
} from '../models/subscription.model';

/**
 * خدمة الاشتراك — بيستخدمها المحامي والعميل.
 * الباك-إند بيحدد نوع الخطط المناسبة من الـ role في التوكن.
 */
@Injectable({
  providedIn: 'root',
})
export class SubscriptionService {
  private http = inject(HttpClient);

  private apiUrl = environment.BACK_API_URL + 'Subscription';

  private readonly silent = new HttpContext().set(SKIP_SPINNER, true);

  /** الاشتراك النشط (مختصر) */
  getCurrentSubscription(): Observable<Response<CurrentSubscription>> {
    return this.http.get<Response<CurrentSubscription>>(`${this.apiUrl}/me`);
  }

  /** الاشتراك + استهلاك النهاردة */
  getMyDetails(silent = false): Observable<Response<MySubscriptionDetails>> {
    return this.http.get<Response<MySubscriptionDetails>>(`${this.apiUrl}/me/details`, {
      context: silent ? this.silent : undefined,
    });
  }

  /** الخطط المتاحة لنوع المستخدم الحالي */
  getPlans(): Observable<SubscriptionPlan[]> {
    return this.http
      .get<Response<SubscriptionPlan[]>>(`${this.apiUrl}/plans`)
      .pipe(map((res) => res.data ?? []));
  }

  /** الفواتير الحقيقية */
  getInvoices(): Observable<Invoice[]> {
    return this.http
      .get<Response<Invoice[]>>(`${this.apiUrl}/invoices`)
      .pipe(map((res) => res.data ?? []));
  }

  /** يبدأ جلسة دفع ويرجّع رابط Stripe */
  createCheckout(planId: string): Observable<Response<{ checkoutUrl: string }>> {
    return this.http.post<Response<{ checkoutUrl: string }>>(`${this.apiUrl}/checkout`, { planId });
  }

  /**
   * يأكد الدفع بعد الرجوع من Stripe.
   * السيرفر بيسأل Stripe بنفسه — مش بنثق في الـ query params.
   */
  confirmCheckout(sessionId: string): Observable<Response<string>> {
    return this.http.post<Response<string>>(`${this.apiUrl}/checkout/confirm`, { sessionId });
  }
}
