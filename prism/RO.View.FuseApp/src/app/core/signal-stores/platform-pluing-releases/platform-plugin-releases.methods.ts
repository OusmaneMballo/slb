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

import { PluginRelease } from '../../models/platform-plugin-release';
import { PlatformPluginReleaseService } from '../../services/platform-plugin-release.service';
import { PlatformPluginReleasesState } from './platform-plugin-releases.store';

export function withPlatformPluginReleaseMethods() {
  return signalStoreFeature(
    { state: type<PlatformPluginReleasesState>() },
    withMethods(
      (
        store,
        platformPluginReleaseService = inject(PlatformPluginReleaseService),
      ) => ({
        getPlatformPluginReleaseById: rxMethod<string>(
          pipe(
            switchMap((id: string) => {
              patchState(store, {
                loading: true,
                loadingError: undefined,
              });

              return platformPluginReleaseService
                .getPlatformPluginReleaseById(id)
                .pipe(
                  tapResponse({
                    next: (platformPluginReleases) => {
                      let platformReleases = [];
                      let pluginReleases = {};
                      for (const platform in platformPluginReleases) {
                        const pluginRelease: PluginRelease[] =
                          platformPluginReleases[platform];

                        platformReleases = pluginRelease.reduce(
                          (acc: string[], val: PluginRelease) => {
                            if (acc.includes(val.platformVersion))
                              return [...acc];
                            return [...acc, val.platformVersion];
                          },
                          platformReleases,
                        );

                        pluginReleases = pluginRelease.reduce(
                          (acc: {}, val: PluginRelease) => {
                            if (!val.plugin || val.plugin?.version in acc)
                              return { ...acc };

                            acc[val.plugin?.version] = val.plugin;
                            return { ...acc };
                          },
                          pluginReleases,
                        );
                      }

                      platformReleases = [...platformReleases, 'Next'];

                      patchState(store, {
                        pluginReleases,
                        platformReleases,
                        platformPluginReleases,
                        loading: false,
                        loadingError: undefined,
                      });
                    },
                    error: (response: any) => {
                      console.error(response.error);
                      patchState(store, {
                        loadingError: {
                          statusCode: response?.status,
                          errorMessage: response?.error?.detail,
                        },
                      });
                    },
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
