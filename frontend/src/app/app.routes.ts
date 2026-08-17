import { Routes } from '@angular/router';
import { authGuard } from './core/guards/auth.guard';
import { roleGuard } from './core/guards/role.guard';

export const routes: Routes = [
  { path: '', redirectTo: 'dashboard', pathMatch: 'full' },
  { path: 'login', loadComponent: () => import('./core/auth/login.component').then(m => m.LoginComponent) },
  { path: 'dashboard', loadComponent: () => import('./features/dashboard/dashboard.component').then(m => m.DashboardComponent), canActivate: [authGuard] },
  { path: 'expenses', loadComponent: () => import('./features/expenses/expense-list.component').then(m => m.ExpenseListComponent), canActivate: [authGuard] },
  { path: 'expenses/new', loadComponent: () => import('./features/expenses/expense-form.component').then(m => m.ExpenseFormComponent), canActivate: [authGuard] },
  { path: 'reports', loadComponent: () => import('./features/reports/reports.component').then(m => m.ReportsComponent), canActivate: [authGuard, roleGuard('Admin', 'Manager')] },
  { path: 'admin', loadComponent: () => import('./features/admin/admin.component').then(m => m.AdminComponent), canActivate: [authGuard, roleGuard('Admin')] },
  { path: '**', redirectTo: 'dashboard' }
];
