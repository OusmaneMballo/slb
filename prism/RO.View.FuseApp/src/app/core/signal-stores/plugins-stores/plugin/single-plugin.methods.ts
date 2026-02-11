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
  Plugin,
  PluginStatus,
  UpdateStatus,
  TeamMember,
  NotificationSubscription,
} from '../../../models';
import {
  NotificationService,
  PluginService,
  AuditLogsService,
} from '../../../services';
import { SinglePluginState, initialState } from './single-plugin.store';

export function withSinglePluginMethods() {
  return signalStoreFeature(
    { state: type<SinglePluginState>() },
    withMethods(
      (
        store,
        pluginService = inject(PluginService),
        notificationService = inject(NotificationService),
      ) => ({
        getPluginById: rxMethod<string>(
          pipe(
            switchMap((id: string) => {
              if (store.plugin()?.id) {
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
              return pluginService.getPluginById(id).pipe(
                tapResponse({
                  next: (plugin) =>
                    patchState(store, {
                      plugin,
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
        delete: rxMethod<Plugin>(
          pipe(
            switchMap((plugin: Plugin) => {
              patchState(store, {
                deleteStatus: UpdateStatus.Started,
                deleteError: undefined,
              });
              return pluginService.delete(plugin.id).pipe(
                tapResponse({
                  next: () => {
                    patchState(store, {
                      deleteStatus: UpdateStatus.Success,
                      plugin: undefined,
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
        create: rxMethod<Plugin>(
          pipe(
            switchMap((plugin: Plugin) => {
              patchState(store, {
                updateStatus: UpdateStatus.Started,
                updateError: undefined,
              });
              return pluginService.create(plugin).pipe(
                tapResponse({
                  next: (plugin) =>
                    patchState(store, {
                      plugin,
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
        update: rxMethod<Plugin>(
          pipe(
            switchMap((plugin: Plugin) => {
              patchState(store, {
                updateStatus: UpdateStatus.Started,
                updateError: undefined,
              });
              return pluginService.update(plugin).pipe(
                tapResponse({
                  next: (plugin) =>
                    patchState(store, {
                      plugin,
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
        submitForReview: rxMethod<Plugin>(
          pipe(
            switchMap((plugin: Plugin) => {
              patchState(store, {
                updateStatus: UpdateStatus.Started,
                updateError: undefined,
              });
              return pluginService.submitForReview(plugin.id).pipe(
                tapResponse({
                  next: (plugin) =>
                    patchState(store, {
                      plugin,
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
        resetStatus: rxMethod<Plugin>(
          pipe(
            switchMap((plugin: Plugin) => {
              patchState(store, {
                updateStatus: UpdateStatus.Started,
                updateError: undefined,
              });
              return pluginService.resetApprovalToNew(plugin.id).pipe(
                tapResponse({
                  next: (plugin) =>
                    patchState(store, {
                      plugin,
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
        setPlugin(plugin: Plugin): void {
          patchState(store, { plugin });
        },
        updatePluginStatus(status: PluginStatus): void {
          patchState(store, { plugin: { ...store.plugin(), status } });
        },
      }),
    ),
    withMethods(
      (
        store,
        pluginService = inject(PluginService),
        notificationService = inject(NotificationService),
      ) => ({
        addApproval: rxMethod<AddApproval>(
          pipe(
            switchMap((addApproval: AddApproval) => {
              patchState(store, {
                updateStatus: UpdateStatus.Started,
                updateError: undefined,
              });
              return pluginService.addApproval(addApproval).pipe(
                tapResponse({
                  next: (approval) => {
                    const currentApprovals = store.plugin().approvals || [];
                    patchState(store, {
                      plugin: {
                        ...store.plugin(),
                        approvals: [...currentApprovals, approval],
                      },
                      updateStatus: UpdateStatus.Success,
                      updateError: undefined,
                    });
                    store.getPluginById(store.plugin().id);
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
              return pluginService.revokeApproval(revokeApproval).pipe(
                tapResponse({
                  next: () => {
                    patchState(store, {
                      plugin: {
                        ...store.plugin(),
                        approvals: store
                          .plugin()
                          .approvals.filter(
                            (approval) =>
                              approval.id !== revokeApproval.approvalId,
                          ),
                      },
                      updateStatus: UpdateStatus.Success,
                      updateError: undefined,
                    });
                    store.getPluginById(store.plugin().id);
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
        addTeamMember: rxMethod<TeamMember>(
          pipe(
            switchMap((member: TeamMember) => {
              patchState(store, {
                updateStatus: UpdateStatus.Started,
                updateError: undefined,
              });
              return pluginService
                .addTeamMember(store.plugin().id, member)
                .pipe(
                  tapResponse({
                    next: (team) => {
                      patchState(store, {
                        plugin: {
                          ...store.plugin(),
                          team,
                        },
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
                  }),
                );
            }),
          ),
        ),
        removeTeamMember: rxMethod<TeamMember>(
          pipe(
            switchMap((member: TeamMember) => {
              patchState(store, {
                updateStatus: UpdateStatus.Started,
                updateError: undefined,
              });
              return pluginService
                .removeTeamMember(store.plugin().id, member.id)
                .pipe(
                  tapResponse({
                    next: (team) => {
                      patchState(store, {
                        plugin: {
                          ...store.plugin(),
                          team,
                        },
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
                  }),
                );
            }),
          ),
        ),
        subscriptionsTeamMembre: rxMethod<NotificationSubscription>(
          pipe(
            switchMap((subscription: NotificationSubscription) => {
              patchState(store, {
                updateStatus: UpdateStatus.Started,
                updateError: undefined,
              });
              return pluginService
                .subscribeOrUnsubscribeNotification(subscription)
                .pipe(
                  tapResponse({
                    next: (team) => {
                      patchState(store, {
                        plugin: {
                          ...store.plugin(),
                          team,
                        },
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
