import { signalStore, withState } from '@ngrx/signals';
import { withSearchSelectors } from './search.selectors';
import { withSearchMethods } from './search.methods';

export interface SearchState {
  filter: any;
  searching: boolean;
}

export const initialState: SearchState = {
  filter: undefined,
  searching: false,
};

export const SearchStore = signalStore(
  { providedIn: 'root' },
  withState(initialState),
  withSearchSelectors(),
  withSearchMethods(),
);
