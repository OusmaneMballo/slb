/* eslint-disable max-lines */
import { inject } from '@angular/core';
import {
  patchState,
  signalStoreFeature,
  type,
  withMethods,
} from '@ngrx/signals';
import { tapResponse } from '@ngrx/component-store';
import { rxMethod } from '@ngrx/signals/rxjs-interop';
import { pipe, switchMap } from 'rxjs';

import { sortBuildsByCreatedDate } from 'src/app/utils';
import { NotificationService, BuildService } from '../../services';
import { UpdateStatus, BuildStatus } from '../../models';

import { BuildToggleType, BuildsState, initialState } from './builds.store';

export function withBuildsMethods() {
  return signalStoreFeature(
    { state: type<BuildsState>() },
    withMethods((store, buildService = inject(BuildService)) => ({
      loadBuilds: rxMethod<string | undefined>(
        pipe(
          switchMap((pluginId: string) => {
            patchState(store, {
              loading: true,
              loadingError: '',
              pluginId,
            });
            return buildService
              .getBuildsByStatus(pluginId, BuildStatus.New)
              .pipe(
                tapResponse({
                  next: (items) =>
                    patchState(store, {
                      builds: sortBuildsByCreatedDate(items),
                      loadingError: '',
                    }),
                  error: (response: any) => {
                    console.error(response.error);
                    patchState(store, {
                      loadingError: response?.error?.detail,
                    });
                  },
                  finalize: () => patchState(store, { loading: false }),
                }),
              );
          }),
        ),
      ),
      loadArchivedBuilds: rxMethod<string | undefined>(
        pipe(
          switchMap((pluginId: string) => {
            patchState(store, {
              loading: true,
              loadingError: '',
              pluginId,
            });
            return buildService
              .getBuildsByStatus(pluginId, BuildStatus.Archived)
              .pipe(
                tapResponse({
                  next: (items) =>
                    patchState(store, {
                      archivedBuilds: sortBuildsByCreatedDate(items),
                      loadingError: '',
                    }),
                  error: (response: any) => {
                    console.error(response.error);
                    patchState(store, {
                      loadingError: response?.error?.detail,
                    });
                  },
                  finalize: () => patchState(store, { loading: false }),
                }),
              );
          }),
        ),
      ),
      loadReleaseBuilds: rxMethod<string | undefined>(
        pipe(
          switchMap((pluginId: string) => {
            patchState(store, {
              loading: true,
              loadingError: '',
              pluginId,
            });
            return buildService
              .getBuildsByStatus(pluginId, BuildStatus.Release)
              .pipe(
                tapResponse({
                  next: (items) =>
                    patchState(store, {
                      releaseCandidates: sortBuildsByCreatedDate(items),
                      loadingError: '',
                    }),
                  error: (response: any) => {
                    console.error(response.error);
                    patchState(store, {
                      loadingError: response?.error?.detail,
                    });
                  },
                  finalize: () => patchState(store, { loading: false }),
                }),
              );
          }),
        ),
      ),
      loadProductionBuilds: rxMethod<string | undefined>(
        pipe(
          switchMap((pluginId: string) => {
            patchState(store, {
              loading: true,
              loadingError: '',
              pluginId,
            });
            return buildService
              .getBuildsByStatus(pluginId, BuildStatus.Production)
              .pipe(
                tapResponse({
                  next: (items) =>
                    patchState(store, {
                      productionBuilds: sortBuildsByCreatedDate(items),
                      loadingError: '',
                    }),
                  error: (response: any) => {
                    console.error(response.error);
                    patchState(store, {
                      loadingError: response?.error?.detail,
                    });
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
      setToggleType(toggleType: BuildToggleType): void {
        patchState(store, (state) => ({
          filter: { ...state.filter, toggleType },
        }));
      },
      resetStatus(): void {
        patchState(store, { ...initialState });
      },
      setPluginId(pluginId: string): void {
        patchState(store, { pluginId });
      },
    })),
    withMethods(
      (
        store,
        buildService = inject(BuildService),
        notificationService = inject(NotificationService),
      ) => ({
        updateManyBuildsToRelease: rxMethod<string[]>(
          pipe(
            switchMap((buildIds: string[]) => {
              patchState(store, {
                updateStatus: UpdateStatus.Started,
                updateError: undefined,
              });
              return buildService
                .updateManyBuildsStatus(buildIds, BuildStatus.Release)
                .pipe(
                  tapResponse({
                    next: (builds) => {
                      patchState(store, {
                        builds: sortBuildsByCreatedDate([
                          ...store
                            .builds()
                            .filter(
                              (b) =>
                                !builds
                                  .map((nb) => nb.buildId)
                                  .includes(b.buildId),
                            ),
                          ...builds,
                        ]),
                        archivedBuilds: sortBuildsByCreatedDate([
                          ...store
                            .archivedBuilds()
                            .filter(
                              (b) =>
                                !builds
                                  .map((nb) => nb.buildId)
                                  .includes(b.buildId),
                            ),
                        ]),
                        releaseCandidates: sortBuildsByCreatedDate([
                          ...store.releaseCandidates(),
                          ...builds,
                        ]),
                        updateStatus: UpdateStatus.Success,
                        updateError: undefined,
                      });
                    },
                    error: (response: any) => {
                      console.error(response.error);

                      patchState(store, {
                        updateStatus: UpdateStatus.Error,
                        updateError: {
                          statusCode: response?.status,
                          errorMessage: response?.error?.detail,
                        },
                      });
                      notificationService.showErrorMessage(
                        response?.error?.detail,
                        response?.error?.title,
                      );
                    },
                    finalize: () => patchState(store, { loading: false }),
                  }),
                );
            }),
          ),
        ),
        updateManyBuildsToProduction: rxMethod<string[]>(
          pipe(
            switchMap((buildIds: string[]) => {
              patchState(store, {
                updateStatus: UpdateStatus.Started,
                updateError: undefined,
              });
              return buildService
                .updateManyBuildsStatus(buildIds, BuildStatus.Production)
                .pipe(
                  tapResponse({
                    next: (builds) => {
                      patchState(store, {
                        archivedBuilds: sortBuildsByCreatedDate([
                          ...store
                            .archivedBuilds()
                            .filter(
                              (b) =>
                                !builds
                                  .map((nb) => nb.buildId)
                                  .includes(b.buildId),
                            ),
                        ]),
                        productionBuilds: sortBuildsByCreatedDate([
                          ...store.productionBuilds(),
                          ...builds,
                        ]),
                        updateStatus: UpdateStatus.Success,
                        updateError: undefined,
                      });
                    },
                    error: (response: any) => {
                      console.error(response.error);

                      patchState(store, {
                        updateStatus: UpdateStatus.Error,
                        updateError: {
                          statusCode: response?.status,
                          errorMessage: response?.error?.detail,
                        },
                      });
                      notificationService.showErrorMessage(
                        response?.error?.detail,
                        response?.error?.title,
                      );
                    },
                    finalize: () => patchState(store, { loading: false }),
                  }),
                );
            }),
          ),
        ),
        archiveManyBuilds: rxMethod<string[]>(
          pipe(
            switchMap((buildIds: string[]) => {
              patchState(store, {
                updateStatus: UpdateStatus.Started,
                updateError: undefined,
              });
              return buildService.archiveRestoreBuilds(buildIds, true).pipe(
                tapResponse({
                  next: (builds) => {
                    patchState(store, {
                      builds: sortBuildsByCreatedDate([
                        ...store
                          .builds()
                          .filter(
                            (b) =>
                              !builds
                                .map((nb) => nb.buildId)
                                .includes(b.buildId),
                          ),
                      ]),
                      releaseCandidates: sortBuildsByCreatedDate([
                        ...store
                          .releaseCandidates()
                          .filter(
                            (b) =>
                              !builds
                                .map((nb) => nb.buildId)
                                .includes(b.buildId),
                          ),
                      ]),
                      productionBuilds: sortBuildsByCreatedDate([
                        ...store
                          .productionBuilds()
                          .filter(
                            (b) =>
                              !builds
                                .map((nb) => nb.buildId)
                                .includes(b.buildId),
                          ),
                      ]),
                      archivedBuilds: sortBuildsByCreatedDate([
                        ...store.archivedBuilds(),
                        ...builds,
                      ]),
                      updateStatus: UpdateStatus.Success,
                      updateError: undefined,
                    });
                  },
                  error: (response: any) => {
                    console.error(response.error);

                    patchState(store, {
                      updateStatus: UpdateStatus.Error,
                      updateError: {
                        statusCode: response?.status,
                        errorMessage: response?.error?.detail,
                      },
                    });
                    notificationService.showErrorMessage(
                      response?.error?.detail,
                      response?.error?.title,
                    );
                  },
                  finalize: () => patchState(store, { loading: false }),
                }),
              );
            }),
          ),
        ),
        restoreManyBuilds: rxMethod<string[]>(
          pipe(
            switchMap((buildIds: string[]) => {
              patchState(store, {
                updateStatus: UpdateStatus.Started,
                updateError: undefined,
              });
              return buildService.archiveRestoreBuilds(buildIds, false).pipe(
                tapResponse({
                  next: (builds) => {
                    const newBuilds = builds.filter(
                      (x) => x.buildType === BuildStatus.New,
                    );
                    const releaseCandidates = builds.filter(
                      (x) => x.buildType === BuildStatus.Release,
                    );
                    const productionBuilds = builds.filter(
                      (x) => x.buildType === BuildStatus.Production,
                    );
                    patchState(store, {
                      builds: sortBuildsByCreatedDate([
                        ...store.builds(),
                        ...newBuilds,
                      ]),
                      releaseCandidates: sortBuildsByCreatedDate([
                        ...store.releaseCandidates(),
                        ...releaseCandidates,
                      ]),
                      productionBuilds: sortBuildsByCreatedDate([
                        ...store.productionBuilds(),
                        ...productionBuilds,
                      ]),
                      archivedBuilds: sortBuildsByCreatedDate([
                        ...store
                          .archivedBuilds()
                          .filter(
                            (b) =>
                              !builds
                                .map((nb) => nb.buildId)
                                .includes(b.buildId),
                          ),
                      ]),
                      updateStatus: UpdateStatus.Success,
                      updateError: undefined,
                    });
                  },
                  error: (response: any) => {
                    console.error(response.error);

                    patchState(store, {
                      updateStatus: UpdateStatus.Error,
                      updateError: {
                        statusCode: response?.status,
                        errorMessage: response?.error?.detail,
                      },
                    });
                    notificationService.showErrorMessage(
                      response?.error?.detail,
                      response?.error?.title,
                    );
                  },
                  finalize: () => patchState(store, { loading: false }),
                }),
              );
            }),
          ),
        ),
        updateManyBuildsToNew: rxMethod<string[]>(
          pipe(
            switchMap((buildIds: string[]) => {
              patchState(store, {
                updateStatus: UpdateStatus.Started,
                updateError: undefined,
              });
              return buildService
                .updateManyBuildsStatus(buildIds, BuildStatus.New)
                .pipe(
                  tapResponse({
                    next: (builds) => {
                      patchState(store, {
                        archivedBuilds: sortBuildsByCreatedDate([
                          ...store
                            .archivedBuilds()
                            .filter(
                              (b) =>
                                !builds
                                  .map((nb) => nb.buildId)
                                  .includes(b.buildId),
                            ),
                          ...builds,
                        ]),
                        builds: sortBuildsByCreatedDate([
                          ...store.builds(),
                          ...builds,
                        ]),
                        updateStatus: UpdateStatus.Success,
                        updateError: undefined,
                      });
                    },
                    error: (response: any) => {
                      console.error(response.error);

                      patchState(store, {
                        updateStatus: UpdateStatus.Error,
                        updateError: {
                          statusCode: response?.status,
                          errorMessage: response?.error?.detail,
                        },
                      });
                      notificationService.showErrorMessage(
                        response?.error?.detail,
                        response?.error?.title,
                      );
                    },
                    finalize: () => patchState(store, { loading: false }),
                  }),
                );
            }),
          ),
        ),
        hideManyBuilds: rxMethod<string[]>(
          pipe(
            switchMap((buildIds: string[]) => {
              patchState(store, {
                updateStatus: UpdateStatus.Started,
                updateError: undefined,
              });
              return buildService.hideOrRestorManyBuilds(buildIds, true).pipe(
                tapResponse({
                  next: (builds) => {
                    const oldBuilds = store
                      .productionBuilds()
                      .filter(
                        (b) =>
                          !builds.map((nb) => nb.buildId).includes(b.buildId),
                      );
                    patchState(store, {
                      productionBuilds: sortBuildsByCreatedDate([
                        ...oldBuilds,
                        ...builds,
                      ]),
                      updateStatus: UpdateStatus.Success,
                      updateError: undefined,
                    });
                  },
                  error: (response: any) => {
                    console.error(response.error);

                    patchState(store, {
                      updateStatus: UpdateStatus.Error,
                      updateError: {
                        statusCode: response?.status,
                        errorMessage: response?.error?.detail,
                      },
                    });
                    notificationService.showErrorMessage(
                      response?.error?.detail,
                      response?.error?.title,
                    );
                  },
                  finalize: () => patchState(store, { loading: false }),
                }),
              );
            }),
          ),
        ),
        restoreManyHiddenBuilds: rxMethod<string[]>(
          pipe(
            switchMap((buildIds: string[]) => {
              patchState(store, {
                updateStatus: UpdateStatus.Started,
                updateError: undefined,
              });
              return buildService.hideOrRestorManyBuilds(buildIds, false).pipe(
                tapResponse({
                  next: (builds) => {
                    const oldBuilds = store
                      .productionBuilds()
                      .filter(
                        (b) =>
                          !builds.map((nb) => nb.buildId).includes(b.buildId),
                      );
                    patchState(store, {
                      productionBuilds: sortBuildsByCreatedDate([
                        ...oldBuilds,
                        ...builds,
                      ]),
                      updateStatus: UpdateStatus.Success,
                      updateError: undefined,
                    });
                  },
                  error: (response: any) => {
                    console.error(response.error);

                    patchState(store, {
                      updateStatus: UpdateStatus.Error,
                      updateError: {
                        statusCode: response?.status,
                        errorMessage: response?.error?.detail,
                      },
                    });
                    notificationService.showErrorMessage(
                      response?.error?.detail,
                      response?.error?.title,
                    );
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
