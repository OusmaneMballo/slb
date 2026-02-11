import { signalStore, withState } from '@ngrx/signals';

import { Plugin, UpdateStatus, AuditLogEntry, Error } from '../../../models';
import { withSinglePluginSelectors } from './single-plugin.selectors';
import { withSinglePluginMethods } from './single-plugin.methods';

export interface SinglePluginState {
  plugin: Plugin;
  auditLogs: AuditLogEntry[];
  loading: boolean;
  loadingAuditLogs: boolean;
  loadingError: Error;
  updateStatus: UpdateStatus;
  updateError: Error;
  deleteStatus: UpdateStatus;
  deleteError: Error;
}

export const initialState: SinglePluginState = {
  plugin: undefined,
  auditLogs: undefined,
  loading: false,
  loadingAuditLogs: false,
  loadingError: undefined,
  updateStatus: UpdateStatus.None,
  updateError: undefined,
  deleteStatus: UpdateStatus.None,
  deleteError: undefined,
};

export const SinglePluginStore = signalStore(
  { providedIn: 'root' },
  withState(initialState),
  withSinglePluginSelectors(),
  withSinglePluginMethods(),
);
