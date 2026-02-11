import {
  patchState,
  signalStoreFeature,
  type,
  withMethods,
} from '@ngrx/signals';
import { UserPreferenceState } from './user-preference.store';
import { inject } from '@angular/core';
import { tapResponse } from '@ngrx/component-store';
import { rxMethod } from '@ngrx/signals/rxjs-interop';
import { pipe, switchMap, reduce } from 'rxjs';
import {
  UserPreference,
  UserPreferences,
} from '../../models/user-preference.model';
import { UserPreferenceService } from '../../services/user-preference.service';
import { FAVORITE_PLUGINS_KEY, THEME_KEY } from './constants';
import { ThemeService } from '@sdo/web-components/core';
import { Plugin } from '../../models/plugin.model';

export function withUserPreferenceMethods() {
  return signalStoreFeature(
    { state: type<UserPreferenceState>() },
    withMethods(
      (
        store,
        userPreferenceService = inject(UserPreferenceService),
        themeService = inject(ThemeService),
      ) => ({
        loadAllUserPreferences: rxMethod<void>(
          pipe(
            switchMap(() => {
              patchState(store, { loading: true });
              return userPreferenceService
                .getPreferences()
                .pipe(switchMap((data) => <UserPreference[]>data))
                .pipe(
                  reduce((acc: UserPreferences, d) => {
                    const result = { ...acc, ...{ [d.key]: d.value } };
                    return result;
                  }, {}),
                )
                .pipe(
                  tapResponse({
                    next: (items) => {
                      themeService.theme = items[THEME_KEY];
                      patchState(store, { userPreference: items });
                    },
                    error: console.error,
                    finalize: () => patchState(store, { loading: false }),
                  }),
                );
            }),
          ),
        ),
        setPreference: rxMethod<UserPreference>(
          pipe(
            switchMap((preference) => {
              patchState(store, { loading: true });
              return userPreferenceService.setPreference(preference).pipe(
                tapResponse({
                  next: () =>
                    patchState(store, {
                      userPreference: {
                        ...store.userPreference(),
                        ...preference,
                      },
                    }),
                  error: console.error,
                  finalize: () => patchState(store, { loading: false }),
                }),
              );
            }),
          ),
        ),
        setTheme: rxMethod<string>(
          pipe(
            switchMap((preference) => {
              patchState(store, { loading: true });
              return userPreferenceService
                .setPreference(<UserPreference>{
                  key: THEME_KEY,
                  value: preference,
                })
                .pipe(
                  tapResponse({
                    next: () => {
                      themeService.theme = preference;
                      patchState(store, {
                        userPreference: {
                          ...store.userPreference(),
                          ...{ [THEME_KEY]: preference },
                        },
                      });
                    },
                    error: console.error,
                    finalize: () => patchState(store, { loading: false }),
                  }),
                );
            }),
          ),
        ),
        setFavoritePlugins: rxMethod<Plugin>(
          pipe(
            switchMap((plugin: Plugin) => {
              let favorites = [];
              const userPreferences = store.userPreference();
              if (userPreferences) {
                const currentFavorites =
                  userPreferences[FAVORITE_PLUGINS_KEY]?.split(',');
                if (currentFavorites === undefined) {
                  favorites.push(plugin.id);
                } else {
                  if (currentFavorites.includes(plugin.id)) {
                    favorites = currentFavorites.filter(
                      (pid) => pid !== plugin.id,
                    );
                  } else {
                    favorites = [...currentFavorites, plugin.id];
                  }
                }
              }

              patchState(store, { loading: true });
              return userPreferenceService
                .setPreference(<UserPreference>{
                  key: FAVORITE_PLUGINS_KEY,
                  value: favorites.toString(),
                })
                .pipe(
                  tapResponse({
                    next: () =>
                      patchState(store, {
                        userPreference: {
                          ...store.userPreference(),
                          ...{ [FAVORITE_PLUGINS_KEY]: favorites.toString() },
                        },
                      }),
                    error: console.error,
                    finalize: () => patchState(store, { loading: false }),
                  }),
                );
            }),
          ),
        ),
      }),
    ),
  );
}
