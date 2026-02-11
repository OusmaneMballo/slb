import {
  patchState,
  signalStoreFeature,
  type,
  withMethods,
} from '@ngrx/signals';
import { SearchState, initialState } from './search.store';

export function withSearchMethods() {
  return signalStoreFeature(
    { state: type<SearchState>() },
    withMethods((store) => ({
      setFilter(searchFilter: any): void {
        patchState(store, { filter: searchFilter });
      },
      reset(): void {
        patchState(store, { ...initialState });
      },
    })),
  );
}
