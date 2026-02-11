import { computed } from '@angular/core';
import { signalStoreFeature, type, withComputed } from '@ngrx/signals';
import { UpdateStatus } from '../../models/update-status.model';
import { AttachmentState } from './attachment.store';

export function withAttachmentSelectors() {
  return signalStoreFeature(
    { state: type<AttachmentState>() },
    withComputed(({ updateStatus, loading }) => ({
      uploading: computed(() => updateStatus() === UpdateStatus.Started),
      uploadSuccess: computed(() => updateStatus() === UpdateStatus.Success),
      isWorking: computed(
        () => updateStatus() === UpdateStatus.Started || loading(),
      ),
      acceptedFiles: computed(() => [
        '.pdf',
        '.png',
        '.jpeg',
        '.jpg',
        '.docx',
        '.xlsx',
        '.doc',
        '.xls',
        '.txt',
        '.csv',
      ]),
    })),
  );
}
