import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router, RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { MatToolbarModule } from '@angular/material/toolbar';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatSidenavModule } from '@angular/material/sidenav';
import { MatListModule } from '@angular/material/list';
import { Store } from '@ngrx/store';
import { selectCurrentUser, selectIsAuthenticated } from './store/auth.reducer';
import { logout } from './store/auth.actions';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [CommonModule, RouterOutlet, RouterLink, RouterLinkActive, MatToolbarModule, MatButtonModule, MatIconModule, MatSidenavModule, MatListModule],
  template: `
    <mat-sidenav-container class="app-container">
      <mat-sidenav #sidenav mode="side" [opened]="isAuth$ | async" class="app-sidenav">
        <div class="sidenav-brand">
          <span class="brand-mark">ET</span>
          <div>ExpensoTrack<small>Expense intelligence</small></div>
        </div>
        <mat-nav-list class="sidenav-nav">
          <a mat-list-item routerLink="/dashboard" routerLinkActive="active-link" [routerLinkActiveOptions]="{exact:true}">
            <mat-icon>dashboard</mat-icon><span>Dashboard</span>
          </a>
          <a mat-list-item routerLink="/expenses" routerLinkActive="active-link">
            <mat-icon>receipt_long</mat-icon><span>Expenses</span>
          </a>
          <a mat-list-item routerLink="/reports" routerLinkActive="active-link">
            <mat-icon>assessment</mat-icon><span>Reports</span>
          </a>
          <a mat-list-item *ngIf="(currentUser$ | async)?.role === 'Admin'" routerLink="/admin" routerLinkActive="active-link">
            <mat-icon>admin_panel_settings</mat-icon><span>Administration</span>
          </a>
        </mat-nav-list>
        <div class="sidenav-footer">Secure expense visibility for every team.</div>
      </mat-sidenav>

      <mat-sidenav-content class="main-content">
        <mat-toolbar class="app-toolbar">
          <button mat-icon-button (click)="sidenav.toggle()" *ngIf="isAuth$ | async" aria-label="Toggle navigation">
            <mat-icon>menu</mat-icon>
          </button>
          <div class="toolbar-title" *ngIf="isAuth$ | async">
            <span>Workspace</span>
            <strong>Expense operations</strong>
          </div>
          <span class="spacer"></span>
          <ng-container *ngIf="currentUser$ | async as user">
            <div class="toolbar-user">
              <span class="user-avatar">{{ user.firstName.charAt(0) }}{{ user.lastName.charAt(0) }}</span>
              <span class="user-details"><strong>{{ user.firstName }} {{ user.lastName }}</strong><small>{{ user.role }}</small></span>
              <button mat-stroked-button color="primary" (click)="onLogout()"><mat-icon>logout</mat-icon> Sign out</button>
            </div>
          </ng-container>
        </mat-toolbar>
        <main class="page-content"><div class="container"><router-outlet></router-outlet></div></main>
      </mat-sidenav-content>
    </mat-sidenav-container>
  `
})
export class AppComponent {
  isAuth$ = this.store.select(selectIsAuthenticated);
  currentUser$ = this.store.select(selectCurrentUser);

  constructor(private store: Store, private router: Router) {}

  onLogout(): void { this.store.dispatch(logout()); this.router.navigate(['/login']); }
}
