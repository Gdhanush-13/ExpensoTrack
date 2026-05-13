import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatButtonModule } from '@angular/material/button';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { ExpenseService } from '../../core/services/expense.service';

@Component({
  selector: 'app-expense-form',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, MatCardModule, MatFormFieldModule, MatInputModule, MatSelectModule, MatButtonModule, MatSnackBarModule],
  template: `
    <h1>Submit New Expense</h1>
    <mat-card style="max-width:600px">
      <form [formGroup]="form" (ngSubmit)="onSubmit()">
        <mat-form-field class="full-width" appearance="outline">
          <mat-label>Title</mat-label><input matInput formControlName="title">
        </mat-form-field>
        <mat-form-field class="full-width" appearance="outline">
          <mat-label>Amount</mat-label><input matInput type="number" formControlName="amount">
        </mat-form-field>
        <mat-form-field class="full-width" appearance="outline">
          <mat-label>Category</mat-label>
          <mat-select formControlName="categoryId">
            <mat-option [value]="1">Travel</mat-option>
            <mat-option [value]="2">Office Supplies</mat-option>
            <mat-option [value]="3">Software Licenses</mat-option>
            <mat-option [value]="4">Training</mat-option>
            <mat-option [value]="5">Meals & Entertainment</mat-option>
          </mat-select>
        </mat-form-field>
        <mat-form-field class="full-width" appearance="outline">
          <mat-label>Description</mat-label><textarea matInput formControlName="description" rows="3"></textarea>
        </mat-form-field>
        <button mat-raised-button color="primary" type="submit" [disabled]="form.invalid">Submit</button>
        <button mat-button type="button" (click)="router.navigate(['/expenses'])">Cancel</button>
      </form>
    </mat-card>
  `
})
export class ExpenseFormComponent {
  form = this.fb.group({
    title: ['', [Validators.required, Validators.maxLength(200)]],
    amount: [0, [Validators.required, Validators.min(0.01), Validators.max(100000)]],
    categoryId: [1, Validators.required],
    description: ['']
  });

  constructor(private fb: FormBuilder, private expenseService: ExpenseService, public router: Router, private snackBar: MatSnackBar) {}

  onSubmit() {
    if (this.form.invalid) return;
    this.expenseService.create(this.form.value as any).subscribe({
      next: () => { this.snackBar.open('Expense submitted!', 'Close', { duration: 2000 }); this.router.navigate(['/expenses']); },
      error: () => this.snackBar.open('Error submitting expense', 'Close', { duration: 3000 })
    });
  }
}
