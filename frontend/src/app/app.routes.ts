import { Routes } from '@angular/router';
import { Dashboard } from './pages/dashboard/dashboard';
import { MyChallenge } from './pages/my-challenge/my-challenge';
import { DailyTracking } from './pages/daily-tracking/daily-tracking';

export const routes: Routes = [
    {
        path : '',
        redirectTo : "dashboard",
        pathMatch: 'full'
    },
    {
        path:"dashboard",
        component: Dashboard
    },
    {
        path:"daily-tracking",
        component: DailyTracking
    },
    {
        path:"my-challenge",
        component: MyChallenge
    },
    {
        path : '**',
        redirectTo : "dashboard",
    },
];
