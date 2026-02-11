import {
  patchState,
  signalStoreFeature,
  type,
  withMethods,
} from '@ngrx/signals';
import { AuthState } from './auth.store';
import { inject } from '@angular/core';
import { tapResponse } from '@ngrx/component-store';
import { rxMethod } from '@ngrx/signals/rxjs-interop';
import { pipe, switchMap } from 'rxjs';
import { AuthService } from '../../services/auth.service';
import { AUTHORIZED, ERROR_FETCHING_TOKEN, UNAUTHORIZED } from './constants';

export function withAuthMethods() {
  return signalStoreFeature(
    { state: type<AuthState>() },
    withMethods((store, authService = inject(AuthService)) => ({
      loadContext: rxMethod<void>(
        pipe(
          switchMap(() => {
            patchState(store, { loading: true });
            return authService.getContext().pipe(
              tapResponse({
                next: (context) => {
                  patchState(store, { context, status: AUTHORIZED });
                },
                error: (response: any) => {
                  console.error(response);
                  const status = response?.status;
                  if (status === 401) {
                    patchState(store, { status: UNAUTHORIZED });
                  } else if (status >= 400 && status < 600) {
                    patchState(store, { status: ERROR_FETCHING_TOKEN });
                  }
                },
                finalize: () => patchState(store, { loading: false }),
              }),
            );
          }),
        ),
      ),
      loadToken: rxMethod<void>(
        pipe(
          switchMap(() => {
            patchState(store, { loading: true });
            return authService.getToken().pipe(
              tapResponse({
                next: (auth) => {
                  patchState(store, { context: { auth }, status: AUTHORIZED });
                },
                error: (response: any) => {
                  console.error(response);
                  const status = response?.status;
                  if (status === 401) {
                    patchState(store, { status: UNAUTHORIZED });
                  } else if (status >= 400 && status < 600) {
                    patchState(store, { status: ERROR_FETCHING_TOKEN });
                  }
                },
                finalize: () => patchState(store, { loading: false }),
              }),
            );
          }),
        ),
      ),
      getLogout: rxMethod<void>(
        pipe(
          switchMap(() => {
            patchState(store, { loading: true });
            return authService.logout().pipe(
              tapResponse({
                next: () => {
                  patchState(store, { context: null, status: UNAUTHORIZED });
                },
                error: (response: any) => {
                  console.error(response);
                  const status = response?.status;
                  if (status === 401) {
                    patchState(store, { status: UNAUTHORIZED });
                  } else if (status >= 400 && status < 600) {
                    patchState(store, { status: ERROR_FETCHING_TOKEN });
                  }
                },
                finalize: () => patchState(store, { loading: false }),
              }),
            );
          }),
        ),
      ),
    })),
  );
}
