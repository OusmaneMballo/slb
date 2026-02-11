import { signalStore, withState } from '@ngrx/signals';

import { Build, UpdateStatus, Error, AuditLogEntry } from '../../models/index';
import { withSingleBuildSelectors } from './single-build.selectors';
import { withSingleBuildMethods } from './single-build.methods';

export interface SingleBuildState {
  pluginId: string;
  build: Build;
  auditLogs: AuditLogEntry[];
  loadingAuditLogs: boolean;
  loading: boolean;
  loadingError: Error;
  updateStatus: UpdateStatus;
  updateError: Error;
}

export const initialState: SingleBuildState = {
  pluginId: undefined,
  build: undefined,
  auditLogs: undefined,
  loadingAuditLogs: false,
  loading: false,
  loadingError: undefined,
  updateStatus: UpdateStatus.None,
  updateError: undefined,
};

export const SingleBuildStore = signalStore(
  { providedIn: 'root' },
  withState(initialState),
  withSingleBuildSelectors(),
  withSingleBuildMethods(),
);
