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
import { NotificationService } from '../../../services/notification.service';
import { PluginService } from '../../../services/plugin.service';
import { BuildsStore } from '../../builds/builds.store';
import { SinglePluginStore } from '../plugin/single-plugin.store';
import { PluginsState, ToggleType } from './plugins.store';

export function withPluginsMethods() {
  return signalStoreFeature(
    { state: type<PluginsState>() },
    withMethods(
      (
        store,
        pluginService = inject(PluginService),
        notificationService = inject(NotificationService),
        singlePluginStore = inject(SinglePluginStore),
        buildStore = inject(BuildsStore),
      ) => ({
        loadPlugins: rxMethod<void>(
          pipe(
            switchMap(() => {
              singlePluginStore.resetToInitialState();
              buildStore.resetStatus();
              patchState(store, { loading: true, error: undefined });
              return pluginService.getPlugins().pipe(
                tapResponse({
                  next: (items) =>
                    patchState(store, { plugins: items, error: undefined }),
                  error: (response: any) => {
                    console.error(response.error);
                    patchState(store, {
                      error: {
                        statusCode: response?.statusCode,
                        errorMessage: response?.error,
                      },
                    });
                    notificationService.showErrorMessage(
                      'Error loading plugins.',
                    );
                  },
                  finalize: () => patchState(store, { loading: false }),
                }),
              );
            }),
          ),
        ),
        loadBuildsRequiringAttention: rxMethod<string>(
          pipe(
            switchMap((role: string) =>
              pluginService.getBuildsRequiringAttention(role).pipe(
                tapResponse({
                  next: (items) =>
                    patchState(store, {
                      buildsRequiringAttention: items,
                      error: undefined,
                    }),
                  error: (response: any) => {
                    console.error(response.error);
                    patchState(store, {
                      buildsRequiringAttention: [],
                    });
                    notificationService.showErrorMessage(
                      'Error loading builds requiring attention.',
                    );
                  },
                }),
              ),
            ),
          ),
        ),
        setSearchString(searchString: string): void {
          patchState(store, (state) => ({
            filter: { ...state.filter, searchString },
          }));
        },
        setToggleType(toggleType: ToggleType): void {
          patchState(store, (state) => ({
            filter: { ...state.filter, toggleType },
          }));
        },
      }),
    ),
  );
}
