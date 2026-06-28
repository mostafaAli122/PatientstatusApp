import { Routes } from '@angular/router';
import { authGuard } from './core/guards/auth.guard';

export const routes: Routes = [
  {
    path: 'login',
    loadComponent: () => import('./features/login/login.component').then(m => m.LoginComponent)
  },
  {
    path: 'admin-login',
    loadComponent: () => import('./features/admin-login/admin-login.component').then(m => m.AdminLoginComponent)
  },
  {
    path: 'dashboard',
    canActivate: [authGuard],
    children: [
      {
        path: 'queue',
        loadComponent: () =>
          import('./features/consultation-queue/consultation-queue.component').then(m => m.ConsultationQueueComponent)
      },
      {
        path: 'call/:vcId',
        loadComponent: () =>
          import('./features/video-call/video-call.component').then(m => m.VideoCallComponent)
      },
      {
        path: 'notifications',
        loadComponent: () =>
          import('./features/notifications/notifications.component').then(m => m.NotificationsComponent)
      }
    ]
  },
  {
    path: 'admin',
    children: [
      {
        path: 'notifications',
        loadComponent: () =>
          import('./features/notifications/notifications.component').then(m => m.NotificationsComponent)
      },
      {
        path: 'dispatcher',
        loadComponent: () =>
          import('./features/dispatcher/dispatcher.component').then(m => m.DispatcherComponent)
      },
      {
        path: '',
        redirectTo: 'dispatcher',
        pathMatch: 'full'
      }
    ]
  },
  { path: '', redirectTo: 'login', pathMatch: 'full' },
  { path: '**', redirectTo: 'login' }
];
