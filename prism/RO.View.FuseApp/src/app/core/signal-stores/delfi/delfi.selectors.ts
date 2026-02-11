import { computed } from '@angular/core';
import { signalStoreFeature, type, withComputed } from '@ngrx/signals';

import { DelfiState } from './delfi.store';

export function withDelfiSelectors() {
  return signalStoreFeature(
    { state: type<DelfiState>() },
    withComputed(
      ({ loadingDepartmentAssociations, departmentAssociations }) => ({
        loading: computed(() => {
          return loadingDepartmentAssociations();
        }),

        hasValidDepartmentAssociations: computed(() => {
          return loadingDepartmentAssociations()
            ? false
            : departmentAssociations().length !== 0;
        }),
      }),
    ),
  );
}
