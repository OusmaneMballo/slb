import { signalStore, withState } from '@ngrx/signals';
import { withUserPreferenceSelectors } from './user-preference.selectors';
import { withUserPreferenceMethods } from './user-preference.methods';
import { UserPreferences } from '../../models/user-preference.model';

export interface UserPreferenceState {
  userPreference: UserPreferences;
  loading: boolean;
}

export const initialState: UserPreferenceState = {
  userPreference: undefined,
  loading: false,
};

export const UserPreferenceStore = signalStore(
  { providedIn: 'root' },
  withState(initialState),
  withUserPreferenceSelectors(),
  withUserPreferenceMethods(),
);
