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
import { PacksState, ToggleType } from './packs.store';
import { SinglePackStore } from '../pack/single-pack.store';
import { PluginPackService } from 'src/app/core/services/plugin-pack.service';
import { BuildsStore } from '../../builds/builds.store';

export function withPacksMethods() {
  return signalStoreFeature(
    { state: type<PacksState>() },
    withMethods(
      (
        store,
        pluginPackService = inject(PluginPackService),
        notificationService = inject(NotificationService),
        singlePackStore = inject(SinglePackStore),
        buildStore = inject(BuildsStore),
      ) => ({
        loadPluginPacks: rxMethod<void>(
          pipe(
            switchMap(() => {
              singlePackStore.resetToInitialState();
              buildStore.resetStatus();
              patchState(store, { loading: true, error: undefined });
              return pluginPackService.getPluginPacks().pipe(
                tapResponse({
                  next: (items) =>
                    patchState(store, { packs: items, error: undefined }),
                  error: (response: any) => {
                    console.error(response.error);
                    patchState(store, {
                      error: {
                        statusCode: response?.statusCode,
                        errorMessage: response?.error,
                      },
                    });
                    notificationService.showErrorMessage(
                      'Error loading packs.',
                    );
                  },
                  finalize: () => patchState(store, { loading: false }),
                }),
              );
            }),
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
