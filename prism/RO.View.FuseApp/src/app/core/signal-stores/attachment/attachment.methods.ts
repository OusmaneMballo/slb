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
import { Upload } from '../../models/attachment.model';
import { UpdateStatus } from '../../models/update-status.model';
import { AttachmentService } from '../../services/attachment.service';
import { NotificationService } from '../../services/notification.service';
import { AttachmentState, initialState } from './attachment.store';

export function withAttachmentMethods() {
  return signalStoreFeature(
    { state: type<AttachmentState>() },
    withMethods(
      (
        store,
        attachmentService = inject(AttachmentService),
        notificationService = inject(NotificationService),
      ) => ({
        fetchAttachments: rxMethod<string>(
          pipe(
            switchMap((parentId: string) => {
              patchState(store, {
                loading: true,
                updateStatus: UpdateStatus.None,
                loadingError: undefined,
                updateError: undefined,
              });
              return attachmentService.getAttachments(parentId).pipe(
                tapResponse({
                  next: (attachments) =>
                    patchState(store, {
                      attachments,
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
                      'Error loading attachment.',
                    );
                  },
                  finalize: () => patchState(store, { loading: false }),
                }),
              );
            }),
          ),
        ),
        upload: rxMethod<Upload>(
          pipe(
            switchMap((uploadData: Upload) => {
              patchState(store, {
                updateStatus: UpdateStatus.Started,
                updateError: undefined,
              });
              return attachmentService.upload(uploadData).pipe(
                tapResponse({
                  next: (attachments) =>
                    patchState(store, {
                      attachments: [...store.attachments(), ...attachments],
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
                      'Error uploading file.',
                    );
                  },
                }),
              );
            }),
          ),
        ),
        delete: rxMethod<string>(
          pipe(
            switchMap((id: string) => {
              patchState(store, {
                updateStatus: UpdateStatus.Started,
                updateError: undefined,
              });
              return attachmentService.delete(id).pipe(
                tapResponse({
                  next: () =>
                    patchState(store, {
                      attachments: [
                        ...store
                          .attachments()
                          .filter((attachment) => attachment.id !== id),
                      ],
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
                      'Error deleting attachment.',
                    );
                  },
                }),
              );
            }),
          ),
        ),
        download: rxMethod<string>(
          pipe(
            switchMap((id: string) => {
              return attachmentService.download(id);
            }),
          ),
        ),
        resetStatus(): void {
          patchState(store, { ...initialState });
        },
      }),
    ),
  );
}
