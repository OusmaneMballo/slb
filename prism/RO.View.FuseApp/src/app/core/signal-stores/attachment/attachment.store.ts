import { signalStore, withState } from '@ngrx/signals';
import { Attachment } from '../../models/attachment.model';
import { Error } from '../../models/error.model';
import { UpdateStatus } from '../../models/update-status.model';
import { withAttachmentMethods } from './attachment.methods';
import { withAttachmentSelectors } from './attachment.selectors';

export interface AttachmentState {
  attachments: Attachment[];
  progress: number;
  loading: boolean;
  loadingError: Error;
  updateStatus: UpdateStatus;
  updateError: Error;
  deleteStatus: UpdateStatus;
  deleteError: Error;
}

export const initialState: AttachmentState = {
  attachments: [],
  progress: -1,
  loading: false,
  loadingError: undefined,
  updateStatus: UpdateStatus.None,
  updateError: undefined,
  deleteStatus: UpdateStatus.None,
  deleteError: undefined,
};

export const AttachmentStore = signalStore(
  { providedIn: 'root' },
  withState(initialState),
  withAttachmentSelectors(),
  withAttachmentMethods(),
);
