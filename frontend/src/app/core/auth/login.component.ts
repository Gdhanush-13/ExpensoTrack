import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { Store } from '@ngrx/store';
import { loginSuccess } from '../../store/auth.actions';
import { AuthService } from '../services/auth.service';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, MatCardModule, MatFormFieldModule, MatInputModule, MatButtonModule, MatIconModule, MatSnackBarModule],
  template: `
    <div class="login-page">
      <section class="login-brand-panel">
        <div class="login-brand-mark"><span class="brand-mark">ET</span><span>ExpensoTrack <em>Analytics</em></span></div>
        <h1>Make every expense count.</h1>
        <p>Bring requests, approvals, and department-level insight into one clear workspace for your finance team.</p>
      </section>
      <section class="login-form-panel">
        <mat-card class="login-card">
          <mat-card-header><mat-card-title>Welcome back</mat-card-title><mat-card-subtitle>Sign in to your expense workspace.</mat-card-subtitle></mat-card-header>
          <mat-card-content>
            <form [formGroup]="form" (ngSubmit)="onSubmit()">
              <mat-form-field class="full-width" appearance="outline"><mat-label>Email address</mat-label><input matInput formControlName="email" type="email" autocomplete="email"><mat-error *ngIf="form.controls.email.hasError('required')">Enter your email address.</mat-error><mat-error *ngIf="form.controls.email.hasError('email')">Enter a valid email address.</mat-error></mat-form-field>
              <mat-form-field class="full-width" appearance="outline"><mat-label>Password</mat-label><input matInput formControlName="password" [type]="hide ? 'password' : 'text'" autocomplete="current-password"><button mat-icon-button matSuffix (click)="hide = !hide" type="button" [attr.aria-label]="hide ? 'Show password' : 'Hide password'"><mat-icon>{{ hide ? 'visibility_off' : 'visibility' }}</mat-icon></button><mat-error *ngIf="form.controls.password.hasError('required')">Enter your password.</mat-error></mat-form-field>
              <div class="error-state" *ngIf="error" role="alert">{{ error }}</div>
              <button mat-flat-button color="primary" class="full-width" type="submit" [disabled]="form.invalid || loading">{{ loading ? 'Signing in...' : 'Sign in' }}</button>
            </form>
            <p class="hint">Demo account: <strong>admin&#64;expensotrack.com</strong> / Password123!</p>
          </mat-card-content>
        </mat-card>
      </section>
    </div>
  `
})
export class LoginComponent {
  form = this.fb.nonNullable.group({ email: ['', [Validators.required, Validators.email]], password: ['', Validators.required] });
  hide = true;
  loading = false;
  error = '';

  constructor(private fb: FormBuilder, private authService: AuthService, private store: Store, private router: Router, private snackBar: MatSnackBar) {}

  onSubmit(): void {
    if (this.form.invalid || this.loading) { this.form.markAllAsTouched(); return; }
    this.loading = true;
    this.error = '';
    this.authService.login(this.form.getRawValue()).subscribe({
      next: res => { this.authService.setSession(res); this.store.dispatch(loginSuccess({ user: res.user, token: res.token })); this.router.navigate(['/dashboard']); },
      error: err => { this.loading = false; this.error = err?.error?.error || 'We could not sign you in. Check your credentials and try again.'; this.snackBar.open(this.error, 'Close', { duration: 4500 }); }
    });
  }
}
