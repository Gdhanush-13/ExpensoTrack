import { Injectable } from '@angular/core';
import { Actions, createEffect, ofType } from '@ngrx/effects';
import { of } from 'rxjs';
import { map, mergeMap, catchError } from 'rxjs/operators';
import { ExpenseService } from '../core/services/expense.service';
import { AuthService } from '../core/services/auth.service';
import { loadExpenses, loadExpensesSuccess, loadExpensesFailure } from './expense.actions';

@Injectable()
export class ExpenseEffects {
  loadExpenses$ = createEffect(() =>
    this.actions$.pipe(
      ofType(loadExpenses),
      mergeMap(() => {
        const role = this.authService.getUser()?.role;
        const request$ = role === 'Admin' || role === 'Manager' ? this.expenseService.getAll() : this.expenseService.getMy();
        return request$.pipe(
        map(expenses => loadExpensesSuccess({ expenses })),
        catchError(err => of(loadExpensesFailure({ error: err.message })))
        );
      })
    )
  );

  constructor(private actions$: Actions, private expenseService: ExpenseService, private authService: AuthService) {}
}
