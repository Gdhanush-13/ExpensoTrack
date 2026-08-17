import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { ExpenseService } from '../../core/services/expense.service';

@Component({
  selector: 'app-expense-form',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, MatCardModule, MatFormFieldModule, MatInputModule, MatSelectModule, MatButtonModule, MatIconModule, MatSnackBarModule],
  template: `
    <div class="page-header">
      <div>
        <span class="page-kicker">Expense management</span>
        <h1>Submit an expense</h1>
        <p class="page-subtitle">Add the details your approver needs to review and reimburse this expense.</p>
      </div>
    </div>
    <mat-card class="form-card">
      <mat-card-header><mat-card-title>Expense details</mat-card-title></mat-card-header>
      <mat-card-content>
        <form [formGroup]="form" (ngSubmit)="onSubmit()" class="form-grid">
          <mat-form-field appearance="outline"><mat-label>Title</mat-label><input matInput formControlName="title" placeholder="e.g. Client travel" autocomplete="off"><mat-error *ngIf="form.controls.title.hasError('required')">A title is required.</mat-error><mat-error *ngIf="form.controls.title.hasError('maxlength')">Keep the title under 200 characters.</mat-error></mat-form-field>
          <mat-form-field appearance="outline"><mat-label>Amount</mat-label><span matTextPrefix>$&nbsp;</span><input matInput type="number" formControlName="amount" min="0.01" max="100000" step="0.01" placeholder="0.00"><mat-error *ngIf="form.controls.amount.hasError('required')">Enter an amount.</mat-error><mat-error *ngIf="form.controls.amount.hasError('min')">Amount must be greater than zero.</mat-error></mat-form-field>
          <mat-form-field appearance="outline"><mat-label>Category</mat-label><mat-select formControlName="categoryId"><mat-option [value]="1">Travel</mat-option><mat-option [value]="2">Office supplies</mat-option><mat-option [value]="3">Software licenses</mat-option><mat-option [value]="4">Training</mat-option><mat-option [value]="5">Meals &amp; entertainment</mat-option></mat-select></mat-form-field>
          <mat-form-field appearance="outline" class="description-field"><mat-label>Description</mat-label><textarea matInput formControlName="description" rows="5" placeholder="Explain the business purpose and any useful context."></textarea></mat-form-field>
          <div class="form-actions description-field"><button mat-flat-button color="primary" type="submit" [disabled]="form.invalid || submitting"><mat-icon>{{ submitting ? 'hourglass_empty' : 'send' }}</mat-icon>{{ submitting ? 'Submitting...' : 'Submit expense' }}</button><button mat-button type="button" (click)="router.navigate(['/expenses'])">Cancel</button></div>
        </form>
      </mat-card-content>
    </mat-card>
  `
})
export class ExpenseFormComponent {
  form = this.fb.nonNullable.group({
    title: ['', [Validators.required, Validators.maxLength(200)]],
    amount: [0, [Validators.required, Validators.min(0.01), Validators.max(100000)]],
    categoryId: [1, Validators.required],
    description: ['']
  });
  submitting = false;

  constructor(private fb: FormBuilder, private expenseService: ExpenseService, public router: Router, private snackBar: MatSnackBar) {}

  onSubmit(): void {
    if (this.form.invalid || this.submitting) { this.form.markAllAsTouched(); return; }
    this.submitting = true;
    this.expenseService.create(this.form.getRawValue()).subscribe({
      next: () => { this.snackBar.open('Expense submitted for review', 'Close', { duration: 2500 }); this.router.navigate(['/expenses']); },
      error: () => { this.submitting = false; this.snackBar.open('Unable to submit the expense', 'Close', { duration: 3500 }); }
    });
  }
}
