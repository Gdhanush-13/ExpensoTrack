import { Component } from '@angular/core';
import { RouterOutlet, RouterLink } from '@angular/router';
import { CommonModule } from '@angular/common';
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
  imports: [CommonModule, RouterOutlet, RouterLink, MatToolbarModule, MatButtonModule, MatIconModule, MatSidenavModule, MatListModule],
  template: `
    <mat-sidenav-container class="app-container">
      <mat-sidenav #sidenav mode="side" [opened]="isAuth$ | async" class="app-sidenav">
        <mat-nav-list>
          <a mat-list-item routerLink="/dashboard"><mat-icon>dashboard</mat-icon> Dashboard</a>
          <a mat-list-item routerLink="/expenses"><mat-icon>receipt_long</mat-icon> Expenses</a>
          <a mat-list-item routerLink="/reports"><mat-icon>assessment</mat-icon> Reports</a>
          <a mat-list-item routerLink="/admin"><mat-icon>admin_panel_settings</mat-icon> Admin</a>
        </mat-nav-list>
      </mat-sidenav>
      <mat-sidenav-content>
        <mat-toolbar color="primary">
          <button mat-icon-button (click)="sidenav.toggle()" *ngIf="isAuth$ | async">
            <mat-icon>menu</mat-icon>
          </button>
          <span>ExpensoTrack</span>
          <span class="spacer"></span>
          <ng-container *ngIf="currentUser$ | async as user">
            <span style="margin-right:16px">{{user.firstName}} {{user.lastName}} ({{user.role}})</span>
            <button mat-button (click)="onLogout()"><mat-icon>logout</mat-icon> Logout</button>
          </ng-container>
        </mat-toolbar>
        <div class="container">
          <router-outlet></router-outlet>
        </div>
      </mat-sidenav-content>
    </mat-sidenav-container>
  `,
  styles: [`
    .app-container { height: 100vh; }
    .app-sidenav { width: 240px; }
    .spacer { flex: 1 1 auto; }
    mat-nav-list a { display: flex; align-items: center; gap: 8px; }
  `]
})
export class AppComponent {
  isAuth$ = this.store.select(selectIsAuthenticated);
  currentUser$ = this.store.select(selectCurrentUser);

  constructor(private store: Store) {}

  onLogout() { this.store.dispatch(logout()); }
}
