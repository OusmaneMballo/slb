import { signalStore, withState } from '@ngrx/signals';
import { Error } from '../../../models/error.model';
import { PendingBuild } from '../../../models';
import { withPacksSelectors } from './packs.selectors';
import { withPacksMethods } from './packs.methods';
import { PluginPack } from 'src/app/core/models/plugin-pack.model';

export enum ToggleType {
  All = 'all',
  Favorites = 'favorites',
  Pending = 'pending',
}

export interface FilterMeta {
  toggleType: ToggleType;
  searchString: string;
}

export interface PacksState {
  packs: PluginPack[];
  buildsRequiringAttention: PendingBuild[];
  loading: boolean;
  error: Error;
  filter: FilterMeta;
}

export const initialPacksState: PacksState = {
  packs: [],
  buildsRequiringAttention: [],
  loading: false,
  error: undefined,
  filter: {
    toggleType: ToggleType.All,
    searchString: '',
  },
};

export const PacksStore = signalStore(
  { providedIn: 'root' },
  withState(initialPacksState),
  withPacksSelectors(),
  withPacksMethods(),
);
