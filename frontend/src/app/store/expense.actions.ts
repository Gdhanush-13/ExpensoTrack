import { createAction, props } from '@ngrx/store';
import { Expense } from '../core/services/expense.service';

export const loadExpenses = createAction('[Expense] Load');
export const loadExpensesSuccess = createAction('[Expense] Load Success', props<{ expenses: Expense[] }>());
export const loadExpensesFailure = createAction('[Expense] Load Failure', props<{ error: string }>());
