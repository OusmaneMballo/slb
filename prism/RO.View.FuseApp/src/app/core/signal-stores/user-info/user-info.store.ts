import { signalStore, withState } from '@ngrx/signals';
import { RoleType } from '../../models';
import { User } from '../../models/user.model';
import { withUserInfoMethods } from './user-info.methods';
import { withUserInfoSelectors } from './user-info.selectors';

export interface FilterMeta {
  toggleType: ToggleType;
  searchString: string;
}

export enum Toggle {
  All = 'all',
}

export type ToggleType = Toggle | RoleType;

export interface UserInfoState {
  currentUser: User;
  currentGroup: RoleType;
  users: User[];
  filter: FilterMeta;
  loadingCurrentUser: boolean;
  loadingUsers: boolean;
}

export const initialState: UserInfoState = {
  currentUser: new User(),
  currentGroup: undefined,
  users: [],
  filter: {
    toggleType: Toggle.All,
    searchString: '',
  },
  loadingCurrentUser: false,
  loadingUsers: false,
};

export const UserInfoStore = signalStore(
  { providedIn: 'root' },
  withState(initialState),
  withUserInfoSelectors(),
  withUserInfoMethods(),
);
