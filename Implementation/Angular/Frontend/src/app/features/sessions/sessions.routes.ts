import { Routes } from '@angular/router';
import { AddSession } from './components/add-session/add-session.component';
import { Calendar } from './components/calendar/calendar';


export const sessionsRoutes: Routes = [

  {
    path: 'add',
    component: AddSession
  },

  {
    path: 'calendar',
    component: Calendar
  }

];