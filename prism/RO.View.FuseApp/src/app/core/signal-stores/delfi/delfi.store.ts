import { signalStore, withState } from '@ngrx/signals';
import { DelfiUser } from '../../models';
import { DepartmentAssociation } from '../../models/delfi-association.model';
import { withDelfiMethods } from './delfi.methods';
import { withDelfiSelectors } from './delfi.selectors';

export interface DelfiState {
  delfiUsers: DelfiUser[];
  departmentAssociations: DepartmentAssociation[];
  loadingUsers: boolean;
  loadingDepartmentAssociations: boolean;
}

export const initialState: DelfiState = {
  departmentAssociations: [],
  delfiUsers: [],
  loadingUsers: false,
  loadingDepartmentAssociations: false,
};

export const DelfiStore = signalStore(
  { providedIn: 'root' },
  withState(initialState),
  withDelfiSelectors(),
  withDelfiMethods(),
);
