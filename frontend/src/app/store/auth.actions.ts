import { createAction, props } from '@ngrx/store';
import { UserInfo } from '../core/services/auth.service';

export const loginSuccess = createAction('[Auth] Login Success', props<{ user: UserInfo; token: string }>());
export const logout = createAction('[Auth] Logout');
export const loadUserFromStorage = createAction('[Auth] Load User From Storage');
