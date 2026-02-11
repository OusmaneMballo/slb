import { signalStore, withState } from '@ngrx/signals';

import { UpdateStatus, AuditLogEntry, Error } from '../../../models';
import { withSinglePackSelectors } from './single-pack.selectors';
import { withSinglePackMethods } from './single-pack.methods';
import { PluginPack } from 'src/app/core/models/plugin-pack.model';

export interface SinglePackState {
  pack: PluginPack;
  auditLogs: AuditLogEntry[];
  loading: boolean;
  loadingAuditLogs: boolean;
  loadingError: Error;
  updateStatus: UpdateStatus;
  updateError: Error;
  deleteStatus: UpdateStatus;
  deleteError: Error;
}

export const initialState: SinglePackState = {
  pack: undefined,
  auditLogs: undefined,
  loading: false,
  loadingAuditLogs: false,
  loadingError: undefined,
  updateStatus: UpdateStatus.None,
  updateError: undefined,
  deleteStatus: UpdateStatus.None,
  deleteError: undefined,
};

export const SinglePackStore = signalStore(
  { providedIn: 'root' },
  withState(initialState),
  withSinglePackSelectors(),
  withSinglePackMethods(),
);
