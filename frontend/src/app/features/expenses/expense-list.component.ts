import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { MatTableModule } from '@angular/material/table';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatChipsModule } from '@angular/material/chips';
import { MatCardModule } from '@angular/material/card';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { Store } from '@ngrx/store';
import { loadExpenses } from '../../store/expense.actions';
import { selectAllExpenses, selectExpensesError, selectExpensesLoading } from '../../store/expense.reducer';
import { ExpenseService } from '../../core/services/expense.service';

@Component({
  selector: 'app-expense-list',
  standalone: true,
  imports: [CommonModule, RouterLink, MatTableModule, MatButtonModule, MatIconModule, MatChipsModule, MatCardModule, MatSnackBarModule],
  template: `
    <div class="page-header">
      <div>
        <span class="page-kicker">Expense management</span>
        <h1>Expenses</h1>
        <p class="page-subtitle">Review submissions, monitor status, and keep reimbursement records accurate.</p>
      </div>
      <a mat-flat-button color="primary" routerLink="/expenses/new"><mat-icon>add</mat-icon> New expense</a>
    </div>

    <mat-card class="panel-card">
      <mat-card-header>
        <mat-card-title>Recent submissions</mat-card-title>
      </mat-card-header>
      <mat-card-content>
        <ng-container *ngIf="loading$ | async; else loaded">
          <div class="loading-state">Loading expenses...</div>
        </ng-container>
        <ng-template #loaded>
          <div class="error-state" *ngIf="error$ | async as error" role="alert">{{ error }}</div>
          <ng-container *ngIf="expenses$ | async as expenses">
            <div class="table-wrap" *ngIf="expenses.length; else emptyState">
              <table mat-table [dataSource]="expenses" class="full-width">
                <ng-container matColumnDef="title"><th mat-header-cell *matHeaderCellDef>Title</th><td mat-cell *matCellDef="let expense"><strong>{{ expense.title }}</strong><br><small>{{ expense.userName }}</small></td></ng-container>
                <ng-container matColumnDef="amount"><th mat-header-cell *matHeaderCellDef>Amount</th><td mat-cell *matCellDef="let expense">{{ expense.amount | currency }}</td></ng-container>
                <ng-container matColumnDef="category"><th mat-header-cell *matHeaderCellDef>Category</th><td mat-cell *matCellDef="let expense">{{ expense.categoryName }}</td></ng-container>
                <ng-container matColumnDef="status"><th mat-header-cell *matHeaderCellDef>Status</th><td mat-cell *matCellDef="let expense"><mat-chip [class.status-approved]="expense.status === 'Approved'" [class.status-rejected]="expense.status === 'Rejected'" [class.status-pending]="expense.status === 'Pending'">{{ expense.status }}</mat-chip></td></ng-container>
                <ng-container matColumnDef="date"><th mat-header-cell *matHeaderCellDef>Submitted</th><td mat-cell *matCellDef="let expense">{{ expense.submittedAt | date:'mediumDate' }}</td></ng-container>
                <ng-container matColumnDef="actions"><th mat-header-cell *matHeaderCellDef>Actions</th><td mat-cell *matCellDef="let expense"><button mat-icon-button color="warn" (click)="onDelete(expense.id, expense.title)" [attr.aria-label]="'Delete ' + expense.title"><mat-icon>delete_outline</mat-icon></button></td></ng-container>
                <tr mat-header-row *matHeaderRowDef="columns"></tr>
                <tr mat-row *matRowDef="let row; columns: columns; trackBy: trackById"></tr>
              </table>
            </div>
            <ng-template #emptyState>
              <div class="empty-state"><mat-icon>receipt_long</mat-icon><strong>No expenses yet</strong><span>Submit your first expense to start tracking spend.</span><a mat-stroked-button color="primary" routerLink="/expenses/new">Add an expense</a></div>
            </ng-template>
          </ng-container>
        </ng-template>
      </mat-card-content>
    </mat-card>
  `
})
export class ExpenseListComponent implements OnInit {
  expenses$ = this.store.select(selectAllExpenses);
  loading$ = this.store.select(selectExpensesLoading);
  error$ = this.store.select(selectExpensesError);
  columns = ['title', 'amount', 'category', 'status', 'date', 'actions'];

  constructor(private store: Store, private expenseService: ExpenseService, private snackBar: MatSnackBar) {}

  ngOnInit(): void { this.store.dispatch(loadExpenses()); }

  trackById(_: number, expense: { id: number }): number { return expense.id; }

  onDelete(id: number, title: string): void {
    if (!window.confirm(`Delete "${title}"? This action cannot be undone.`)) return;
    this.expenseService.delete(id).subscribe({
      next: () => { this.store.dispatch(loadExpenses()); this.snackBar.open('Expense deleted', 'Close', { duration: 2500 }); },
      error: () => this.snackBar.open('Unable to delete this expense', 'Close', { duration: 3500 })
    });
  }
}
