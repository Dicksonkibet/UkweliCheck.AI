import { Routes } from '@angular/router';
import { authGuard } from './core/auth/auth.guard';

export const routes: Routes = [
  {
    path: '',
    loadComponent: () => import('./layout/public-layout').then((m) => m.PublicLayout),
    children: [
      { path: '', loadComponent: () => import('./public/home/home').then((m) => m.Home) },
      { path: 'login', loadComponent: () => import('./public/login/login').then((m) => m.Login) },
    ],
  },
  {
    path: 'staff',
    canActivate: [authGuard],
    loadComponent: () => import('./layout/staff-layout').then((m) => m.StaffLayout),
    children: [
      { path: '', loadComponent: () => import('./features/dashboard/dashboard').then((m) => m.Dashboard) },
    ],
  },
  { path: '**', redirectTo: '' },
];
