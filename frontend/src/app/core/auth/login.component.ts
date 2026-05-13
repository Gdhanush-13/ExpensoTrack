import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatSnackBarModule, MatSnackBar } from '@angular/material/snack-bar';
import { Store } from '@ngrx/store';
import { loginSuccess } from '../../store/auth.actions';
import { AuthService } from '../services/auth.service';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, MatCardModule, MatFormFieldModule, MatInputModule, MatButtonModule, MatIconModule, MatSnackBarModule],
  template: `
    <div class="login-wrapper">
      <mat-card class="login-card">
        <mat-card-header><mat-card-title>ExpensoTrack Login</mat-card-title></mat-card-header>
        <mat-card-content>
          <form [formGroup]="form" (ngSubmit)="onSubmit()">
            <mat-form-field class="full-width" appearance="outline">
              <mat-label>Email</mat-label>
              <input matInput formControlName="email" type="email">
            </mat-form-field>
            <mat-form-field class="full-width" appearance="outline">
              <mat-label>Password</mat-label>
              <input matInput formControlName="password" [type]="hide ? 'password' : 'text'">
              <button mat-icon-button matSuffix (click)="hide = !hide" type="button">
                <mat-icon>{{hide ? 'visibility_off' : 'visibility'}}</mat-icon>
              </button>
            </mat-form-field>
            <button mat-raised-button color="primary" class="full-width" type="submit" [disabled]="form.invalid || loading">
              {{loading ? 'Signing in...' : 'Sign In'}}
            </button>
          </form>
          <p class="hint">Demo: admin&#64;expensotrack.com / Password123!</p>
        </mat-card-content>
      </mat-card>
    </div>
  `,
  styles: [`
    .login-wrapper { display: flex; justify-content: center; align-items: center; min-height: 80vh; }
    .login-card { max-width: 400px; width: 100%; padding: 24px; }
    .full-width { width: 100%; }
    .hint { text-align: center; color: #888; margin-top: 16px; font-size: 13px; }
  `]
})
export class LoginComponent {
  form = this.fb.group({ email: ['', [Validators.required, Validators.email]], password: ['', Validators.required] });
  hide = true;
  loading = false;

  constructor(private fb: FormBuilder, private authService: AuthService, private store: Store, private router: Router, private snackBar: MatSnackBar) {}

  onSubmit() {
    if (this.form.invalid) return;
    this.loading = true;
    this.authService.login(this.form.value as any).subscribe({
      next: res => {
        this.authService.setSession(res);
        this.store.dispatch(loginSuccess({ user: res.user, token: res.token }));
        this.router.navigate(['/dashboard']);
      },
      error: (err) => { this.loading = false; console.error('Login error:', err); this.snackBar.open('Error: ' + (err?.error?.error || err?.message || err?.status || 'Unknown'), 'Close', { duration: 5000 }); }
    });
  }
}
