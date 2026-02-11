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

import {
  AddApproval,
  RevokeApproval,
  PluginStatus,
  UpdateStatus,
} from '../../../models';
import {
  NotificationService,
  PluginService,
  AuditLogsService,
} from '../../../services';
import { initialState, SinglePackState } from './single-pack.store';
import { PluginPackService } from 'src/app/core/services/plugin-pack.service';
import { PluginPack } from 'src/app/core/models/plugin-pack.model';

export function withSinglePackMethods() {
  return signalStoreFeature(
    { state: type<SinglePackState>() },
    withMethods(
      (
        store,
        pluginPackService = inject(PluginPackService),
        notificationService = inject(NotificationService),
      ) => ({
        getPluginById: rxMethod<string>(
          pipe(
            switchMap((id: string) => {
              if (store.pack()?.id) {
                patchState(store, {
                  updateStatus: UpdateStatus.Started,
                  updateError: undefined,
                });
              } else
                patchState(store, {
                  loading: true,
                  updateStatus: UpdateStatus.None,
                  deleteStatus: UpdateStatus.None,
                  loadingError: undefined,
                  updateError: undefined,
                  deleteError: undefined,
                });
              return pluginPackService.getPluginPackById(id).pipe(
                tapResponse({
                  next: (pack) =>
                    patchState(store, {
                      pack,
                      loading: false,
                      updateStatus: UpdateStatus.Success,
                      loadingError: undefined,
                    }),
                  error: (response: any) => {
                    console.error(response.error);
                    patchState(store, {
                      loadingError: {
                        statusCode: response?.status,
                        errorMessage: response?.error?.detail,
                      },
                    });

                    //notificationService.showErrorMessage(response?.error?.detail, response?.error?.title);
                  },
                  finalize: () => patchState(store, { loading: false }),
                }),
              );
            }),
          ),
        ),
        delete: rxMethod<PluginPack>(
          pipe(
            switchMap((pack: PluginPack) => {
              patchState(store, {
                deleteStatus: UpdateStatus.Started,
                deleteError: undefined,
              });
              return pluginPackService.delete(pack.id).pipe(
                tapResponse({
                  next: () => {
                    patchState(store, {
                      deleteStatus: UpdateStatus.Success,
                      pack: undefined,
                      deleteError: undefined,
                    });
                  },
                  error: (response: any) => {
                    console.error(response.error);
                    patchState(store, {
                      deleteStatus: UpdateStatus.Error,
                      deleteError: {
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
        create: rxMethod<PluginPack>(
          pipe(
            switchMap((pack: PluginPack) => {
              patchState(store, {
                updateStatus: UpdateStatus.Started,
                updateError: undefined,
              });
              return pluginPackService.create(pack).pipe(
                tapResponse({
                  next: (pack) =>
                    patchState(store, {
                      pack,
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
        update: rxMethod<PluginPack>(
          pipe(
            switchMap((pack: PluginPack) => {
              patchState(store, {
                updateStatus: UpdateStatus.Started,
                updateError: undefined,
              });
              return pluginPackService.update(pack).pipe(
                tapResponse({
                  next: (pack) =>
                    patchState(store, {
                      pack,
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
        submitForReview: rxMethod<PluginPack>(
          pipe(
            switchMap((pack: PluginPack) => {
              patchState(store, {
                updateStatus: UpdateStatus.Started,
                updateError: undefined,
              });
              return pluginPackService.submitForReview(pack.id).pipe(
                tapResponse({
                  next: (pack) =>
                    patchState(store, {
                      pack,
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
        resetStatus: rxMethod<PluginPack>(
          pipe(
            switchMap((pack: PluginPack) => {
              patchState(store, {
                updateStatus: UpdateStatus.Started,
                updateError: undefined,
              });
              return pluginPackService.resetApprovalToNew(pack.id).pipe(
                tapResponse({
                  next: (pack) =>
                    patchState(store, {
                      pack,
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
        resetToInitialState(): void {
          patchState(store, { ...initialState });
        },
        setPluginPack(pack: PluginPack): void {
          patchState(store, { pack });
        },
        updatePluginStatus(status: PluginStatus): void {
          patchState(store, { pack: { ...store.pack(), status } });
        },
      }),
    ),
    withMethods(
      (
        store,
        pluginPackService = inject(PluginService),
        notificationService = inject(NotificationService),
      ) => ({
        addApproval: rxMethod<AddApproval>(
          pipe(
            switchMap((addApproval: AddApproval) => {
              patchState(store, {
                updateStatus: UpdateStatus.Started,
                updateError: undefined,
              });
              return pluginPackService.addApproval(addApproval).pipe(
                tapResponse({
                  next: (approval) => {
                    const currentApprovals = store.pack().approvals || [];
                    patchState(store, {
                      pack: {
                        ...store.pack(),
                        approvals: [...currentApprovals, approval],
                      },
                      updateStatus: UpdateStatus.Success,
                      updateError: undefined,
                    });
                    store.getPluginById(store.pack().id);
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
              return pluginPackService.revokeApproval(revokeApproval).pipe(
                tapResponse({
                  next: () => {
                    patchState(store, {
                      pack: {
                        ...store.pack(),
                        approvals: store
                          .pack()
                          .approvals.filter(
                            (approval) =>
                              approval.id !== revokeApproval.approvalId,
                          ),
                      },
                      updateStatus: UpdateStatus.Success,
                      updateError: undefined,
                    });
                    store.getPluginById(store.pack().id);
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
      }),
    ),
    withMethods((store, auditLogsService = inject(AuditLogsService)) => ({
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
                finalize: () => patchState(store, { loadingAuditLogs: false }),
              }),
            );
          }),
        ),
      ),
    })),
  );
}
