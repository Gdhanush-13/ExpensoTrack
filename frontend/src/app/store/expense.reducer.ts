import { createReducer, on, createFeatureSelector, createSelector } from '@ngrx/store';
import { Expense } from '../core/services/expense.service';
import { loadExpenses, loadExpensesSuccess, loadExpensesFailure } from './expense.actions';

export interface ExpenseState { expenses: Expense[]; loading: boolean; error: string | null; }

const initialState: ExpenseState = { expenses: [], loading: false, error: null };

export const expenseReducer = createReducer(
  initialState,
  on(loadExpenses, state => ({ ...state, loading: true, error: null })),
  on(loadExpensesSuccess, (state, { expenses }) => ({ ...state, expenses, loading: false })),
  on(loadExpensesFailure, (state, { error }) => ({ ...state, loading: false, error }))
);

const selectExpenseState = createFeatureSelector<ExpenseState>('expenses');
export const selectAllExpenses = createSelector(selectExpenseState, s => s.expenses);
export const selectExpensesLoading = createSelector(selectExpenseState, s => s.loading);
export const selectExpensesError = createSelector(selectExpenseState, s => s.error);
