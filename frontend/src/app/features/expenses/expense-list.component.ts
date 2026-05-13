import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { MatTableModule } from '@angular/material/table';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatChipsModule } from '@angular/material/chips';
import { MatCardModule } from '@angular/material/card';
import { MatDialogModule, MatDialog } from '@angular/material/dialog';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { Store } from '@ngrx/store';
import { loadExpenses } from '../../store/expense.actions';
import { selectAllExpenses, selectExpensesLoading } from '../../store/expense.reducer';
import { ExpenseService } from '../../core/services/expense.service';

@Component({
  selector: 'app-expense-list',
  standalone: true,
  imports: [CommonModule, RouterLink, MatTableModule, MatButtonModule, MatIconModule, MatChipsModule, MatCardModule, MatDialogModule, MatSnackBarModule],
  template: `
    <div style="display:flex;justify-content:space-between;align-items:center;margin-bottom:16px">
      <h1>Expenses</h1>
      <a mat-raised-button color="primary" routerLink="/expenses/new"><mat-icon>add</mat-icon> New Expense</a>
    </div>
    <mat-card>
      <table mat-table [dataSource]="(expenses$ | async) || []" class="full-width">
        <ng-container matColumnDef="title"><th mat-header-cell *matHeaderCellDef>Title</th><td mat-cell *matCellDef="let e">{{e.title}}</td></ng-container>
        <ng-container matColumnDef="amount"><th mat-header-cell *matHeaderCellDef>Amount</th><td mat-cell *matCellDef="let e">{{e.amount | currency}}</td></ng-container>
        <ng-container matColumnDef="category"><th mat-header-cell *matHeaderCellDef>Category</th><td mat-cell *matCellDef="let e">{{e.categoryName}}</td></ng-container>
        <ng-container matColumnDef="status"><th mat-header-cell *matHeaderCellDef>Status</th><td mat-cell *matCellDef="let e"><mat-chip [color]="e.status==='Approved'?'primary':e.status==='Rejected'?'warn':'accent'" selected>{{e.status}}</mat-chip></td></ng-container>
        <ng-container matColumnDef="date"><th mat-header-cell *matHeaderCellDef>Date</th><td mat-cell *matCellDef="let e">{{e.submittedAt | date:'mediumDate'}}</td></ng-container>
        <ng-container matColumnDef="actions"><th mat-header-cell *matHeaderCellDef>Actions</th><td mat-cell *matCellDef="let e">
          <button mat-icon-button color="warn" (click)="onDelete(e.id)"><mat-icon>delete</mat-icon></button>
        </td></ng-container>
        <tr mat-header-row *matHeaderRowDef="columns"></tr>
        <tr mat-row *matRowDef="let row; columns: columns;"></tr>
      </table>
    </mat-card>
  `
})
export class ExpenseListComponent implements OnInit {
  expenses$ = this.store.select(selectAllExpenses);
  loading$ = this.store.select(selectExpensesLoading);
  columns = ['title', 'amount', 'category', 'status', 'date', 'actions'];

  constructor(private store: Store, private expenseService: ExpenseService, private snackBar: MatSnackBar) {}

  ngOnInit() { this.store.dispatch(loadExpenses()); }

  onDelete(id: number) {
    this.expenseService.delete(id).subscribe({
      next: () => { this.store.dispatch(loadExpenses()); this.snackBar.open('Deleted', 'Close', { duration: 2000 }); },
      error: () => this.snackBar.open('Error deleting', 'Close', { duration: 3000 })
    });
  }
}
