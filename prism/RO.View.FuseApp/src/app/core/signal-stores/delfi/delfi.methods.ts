import { inject } from '@angular/core';
import { tapResponse } from '@ngrx/component-store';
import {
  patchState,
  signalStoreFeature,
  type,
  withMethods,
} from '@ngrx/signals';
import { rxMethod } from '@ngrx/signals/rxjs-interop';
import { pipe, switchMap } from 'rxjs';
import { DelfiUser } from '../../models';
import { Association } from '../../models/delfi-association.model';
import { DelfiService } from '../../services/delfi.service';
import { DelfiState } from './delfi.store';

export function withDelfiMethods() {
  return signalStoreFeature(
    { state: type<DelfiState>() },
    withMethods((store, delfiService = inject(DelfiService)) => ({
      loadDepartmentAssociations: rxMethod<void>(
        pipe(
          switchMap(() => {
            patchState(store, { loadingDepartmentAssociations: true });

            return delfiService
              .getUserAssociations()
              .pipe(switchMap((data) => <Association[]>data))
              .pipe(
                tapResponse({
                  next: (items) =>
                    patchState(store, {
                      departmentAssociations: items.departmentAssociations,
                    }),
                  error: console.error,
                  finalize: () =>
                    patchState(store, {
                      loadingDepartmentAssociations: false,
                    }),
                }),
              );
          }),
        ),
      ),
      getUsersByDepartment: rxMethod<void>(
        pipe(
          switchMap(() => {
            patchState(store, { delfiUsers: [], loadingUsers: true });

            const departmentIds = store
              .departmentAssociations()
              .map((da) => da.departmentId);

            return delfiService.getUsersByDepartment(departmentIds[0]).pipe(
              tapResponse({
                next: (items) => {
                  const delfiUsers: DelfiUser[] = items.map((item) => {
                    return {
                      firstName: item.firstName,
                      lastName: item.lastName,
                      email: item.email,
                      userId: item.userId,
                      displayLabel: `${item.firstName} ${item.lastName} (${item.email})`,
                    };
                  });
                  patchState(store, {
                    delfiUsers,
                  });
                },
                error: console.error,
                finalize: () => patchState(store, { loadingUsers: false }),
              }),
            );
          }),
        ),
      ),
    })),
  );
}
