import { signalStore, withState } from '@ngrx/signals';
import { Context } from '../../models/auth.model';
import { withAuthSelectors } from './auth.selectors';
import { withAuthMethods } from './auth.methods';
import { INIT } from './constants';

export interface AuthState {
  context: Context;
  status: string;
  loading: boolean;
}

export const initialState: AuthState = {
  context: { auth: { userToken: '', maxAge: -1, ttl: '' }, apiEndPoints: [] },
  status: INIT,
  loading: false,
};

export const AuthStore = signalStore(
  { providedIn: 'root' },
  withState(initialState),
  withAuthSelectors(),
  withAuthMethods(),
);
