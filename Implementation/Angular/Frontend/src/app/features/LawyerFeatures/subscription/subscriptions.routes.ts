import { Routes } from '@angular/router';
import { CancelComponent } from './components/cancel-component/cancel-component';
import { LawyerSubscriptionComponent } from './components/lawyer-subscription.component';
import { SuccessComponent } from './components/success-component/success-component';

export const subscriptionsRoutes: Routes = [
  {
    path: '',
    component: LawyerSubscriptionComponent,
  },

  {
    path: 'success',
    component: SuccessComponent,
  },

  {
    path: 'cancel',
    component: CancelComponent,
  },
];
