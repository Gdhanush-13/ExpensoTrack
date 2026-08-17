import { createReducer, on, createFeatureSelector, createSelector } from '@ngrx/store';
import { UserInfo } from '../core/services/auth.service';
import { loginSuccess, logout } from './auth.actions';

export interface AuthState { user: UserInfo | null; token: string | null; isAuthenticated: boolean; }

const stored = localStorage.getItem('user');
const initialState: AuthState = {
  user: stored ? JSON.parse(stored) : null,
  token: localStorage.getItem('token'),
  isAuthenticated: !!localStorage.getItem('token')
};

export const authReducer = createReducer(
  initialState,
  on(loginSuccess, (state, { user, token }) => ({ ...state, user, token, isAuthenticated: true })),
  on(logout, () => {
    localStorage.removeItem('token');
    localStorage.removeItem('refreshToken');
    localStorage.removeItem('user');
    return { user: null, token: null, isAuthenticated: false };
  })
);

const selectAuth = createFeatureSelector<AuthState>('auth');
export const selectCurrentUser = createSelector(selectAuth, s => s.user);
export const selectIsAuthenticated = createSelector(selectAuth, s => s.isAuthenticated);
