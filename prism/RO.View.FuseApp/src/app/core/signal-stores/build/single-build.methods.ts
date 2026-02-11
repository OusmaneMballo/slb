import {
  patchState,
  signalStoreFeature,
  type,
  withMethods,
} from '@ngrx/signals';
import { inject } from '@angular/core';
import { tapResponse } from '@ngrx/component-store';
import { rxMethod } from '@ngrx/signals/rxjs-interop';
import { pipe, switchMap } from 'rxjs';

import {
  Build,
  UpdateStatus,
  AddApproval,
  RevokeApproval,
  PluginPackCreateBuild,
} from '../../models';
import {
  AuditLogsService,
  BuildService,
  PluginPackService,
  NotificationService,
} from '../../services';
import { BuildsStore } from '../builds/builds.store';
import { SingleBuildState, initialState } from './single-build.store';

export function withSingleBuildMethods() {
  return signalStoreFeature(
    { state: type<SingleBuildState>() },
    withMethods(
      (
        store,
        buildService = inject(BuildService),
        notificationService = inject(NotificationService),
      ) => ({
        getBuildById: rxMethod<string>(
          pipe(
            switchMap((id: string) => {
              patchState(store, {
                loading: true,
                updateStatus: UpdateStatus.None,
                loadingError: undefined,
                updateError: undefined,
              });
              return buildService.getBuildById(id).pipe(
                tapResponse({
                  next: (build) =>
                    patchState(store, {
                      build,
                      loadingError: undefined,
                    }),
                  error: (response: any) => {
                    console.error(response.error);
                    patchState(store, {
                      loadingError: {
                        statusCode: response?.statusCode,
                        errorMessage: response?.error,
                      },
                    });
                    notificationService.showErrorMessage(
                      'Error loading build.',
                    );
                  },
                  finalize: () => patchState(store, { loading: false }),
                }),
              );
            }),
          ),
        ),

        update: rxMethod<Build>(
          pipe(
            switchMap((build: Build) => {
              patchState(store, {
                updateStatus: UpdateStatus.Started,
                updateError: undefined,
              });
              return buildService.update(build).pipe(
                tapResponse({
                  next: (build) =>
                    patchState(store, {
                      build,
                      updateStatus: UpdateStatus.Success,
                      updateError: undefined,
                    }),
                  error: (response: any) => {
                    console.error(response.error);
                    patchState(store, {
                      updateStatus: UpdateStatus.Error,
                      updateError: {
                        statusCode: response?.statusCode,
                        errorMessage: response?.error,
                      },
                    });
                    notificationService.showErrorMessage(
                      'Error updating plugin.',
                    );
                  },
                }),
              );
            }),
          ),
        ),

        resetStatus(): void {
          patchState(store, { ...initialState });
        },
        setBuild(build: Build, pluginId: string): void {
          patchState(store, { build }, { pluginId });
        },
        updateReleaseStatus(status: string): void {
          patchState(store, {
            build: { ...store.build(), releaseStatus: status },
          });
        },
      }),
    ),
    withMethods(
      (
        store,
        buildsStore = inject(BuildsStore),
        buildService = inject(BuildService),
        auditLogsService = inject(AuditLogsService),
        notificationService = inject(NotificationService),
      ) => ({
        addApproval: rxMethod<AddApproval>(
          pipe(
            switchMap((addApproval: AddApproval) => {
              patchState(store, {
                updateStatus: UpdateStatus.Started,
                updateError: undefined,
              });
              return buildService.addApproval(addApproval).pipe(
                tapResponse({
                  next: (approval) => {
                    const currentApprovals = store.build().approvals || [];
                    patchState(store, {
                      build: {
                        ...store.build(),
                        approvals: [...currentApprovals, approval],
                      },
                      updateStatus: UpdateStatus.Success,
                      updateError: undefined,
                    });
                    store.getBuildById(store.build().id);
                    buildsStore.loadReleaseBuilds(store.pluginId());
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
                }),
              );
            }),
          ),
        ),
        revokeApproval: rxMethod<RevokeApproval>(
          pipe(
            switchMap((revokeApproval: RevokeApproval) => {
              patchState(store, {
                updateStatus: UpdateStatus.Started,
                updateError: undefined,
              });
              return buildService.revokeApproval(revokeApproval).pipe(
                tapResponse({
                  next: () => {
                    patchState(store, {
                      build: {
                        ...store.build(),
                        approvals: store
                          .build()
                          .approvals.filter(
                            (approval) =>
                              approval.id !== revokeApproval.approvalId,
                          ),
                      },
                      updateStatus: UpdateStatus.Success,
                      updateError: undefined,
                    });
                    store.getBuildById(store.build().id);
                    buildsStore.loadReleaseBuilds(store.pluginId());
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
                }),
              );
            }),
          ),
        ),
        submitBuildForReview: rxMethod<string>(
          pipe(
            switchMap((buildId: string) => {
              patchState(store, {
                updateStatus: UpdateStatus.Started,
                updateError: undefined,
              });
              return buildService.submitBuildForReview(buildId).pipe(
                tapResponse({
                  next: (build) => {
                    patchState(store, {
                      build,
                      updateStatus: UpdateStatus.Success,
                      updateError: undefined,
                    });
                    buildsStore.loadReleaseBuilds(store.pluginId());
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
        submitBuildForStore: rxMethod<string>(
          pipe(
            switchMap((buildId: string) => {
              patchState(store, {
                updateStatus: UpdateStatus.Started,
                updateError: undefined,
              });
              return buildService.submitBuildForStore(buildId).pipe(
                tapResponse({
                  next: (build) => {
                    patchState(store, {
                      build,
                      updateStatus: UpdateStatus.Success,
                      updateError: undefined,
                    });
                    store.getBuildById(store.build().id);
                    buildsStore.loadReleaseBuilds(store.pluginId());
                    buildsStore.loadProductionBuilds(store.pluginId());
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
        getAuditLogsById: rxMethod<string>(
          pipe(
            switchMap((id: string) => {
              patchState(store, {
                auditLogs: undefined,
                loadingAuditLogs: true,
              });
              return auditLogsService.getLogs(id).pipe(
                tapResponse({
                  next: (logs) =>
                    patchState(store, {
                      auditLogs: [...logs],
                      loadingAuditLogs: false,
                    }),
                  error: (response: any) => {
                    console.error(response.error);
                  },
                  finalize: () =>
                    patchState(store, { loadingAuditLogs: false }),
                }),
              );
            }),
          ),
        ),
      }),
    ),
    withMethods(
      (
        store,
        pluginPackService = inject(PluginPackService),
        notificationService = inject(NotificationService),
      ) => ({
        createPluginPackBuild: rxMethod<PluginPackCreateBuild>(
          pipe(
            switchMap((buildBack: PluginPackCreateBuild) => {
              patchState(store, {
                updateStatus: UpdateStatus.Started,
                updateError: undefined,
              });
              return pluginPackService.createBuild(buildBack).pipe(
                tapResponse({
                  next: (build) =>
                    patchState(store, {
                      build,
                      updateStatus: UpdateStatus.Success,
                      updateError: undefined,
                    }),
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
                }),
              );
            }),
          ),
        ),
      }),
    ),
  );
}
