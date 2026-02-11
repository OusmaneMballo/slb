import { signalStoreFeature, type, withComputed } from '@ngrx/signals';

import { SearchState } from './search.store';

export function withSearchSelectors() {
  return signalStoreFeature(
    { state: type<SearchState>() },
    withComputed(({ filter, searching }) => ({})),
  );
}
