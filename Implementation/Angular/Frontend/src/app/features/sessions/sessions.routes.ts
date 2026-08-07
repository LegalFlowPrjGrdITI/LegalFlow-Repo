import { PastSessions } from './components/past-sessions/PastSessions';
import { Routes } from '@angular/router';
import { AddSession } from './components/add-session/add-session.component';
import { Calendar } from './components/calendar/calendar';
import { SessionDetails } from './components/session-details/session-details';

export const sessionsRoutes: Routes = [

  {
    path: 'add',
    component: AddSession
  },

  {
    path: 'calendar',
    component: Calendar
  },

  {
    path: 'details/:id',
    component: SessionDetails
  },
  
  {
    path: 'edit/:id',
    component: AddSession
  },

  {
    path: 'past',
    component: PastSessions
  },

];