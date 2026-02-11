import { signalStoreFeature, type, withComputed } from '@ngrx/signals';
import { computed } from '@angular/core';

import { AUTHORIZED, INIT, UNAUTHORIZED } from './constants';
import { AuthState } from './auth.store';

export function withAuthSelectors() {
  return signalStoreFeature(
    { state: type<AuthState>() },
    withComputed(({ context, status, loading }) => ({
      hasTokenExpired: computed(
        () => Date.now() >= context.auth.maxAge() * 1000,
      ),
      isUnAuthorized: computed(() => {
        return loading() ? true : status() === UNAUTHORIZED;
      }),
      isAuthorized: computed(() => {
        return loading() ? false : status() === AUTHORIZED;
      }),
      isInit: computed(() => status() === INIT),
      token: computed(() => context.auth.userToken()),
      tokenMaxAge: computed(() => context.auth.maxAge()),
      apiEndPoints: computed(() => context.apiEndPoints()),
    })),
  );
}
