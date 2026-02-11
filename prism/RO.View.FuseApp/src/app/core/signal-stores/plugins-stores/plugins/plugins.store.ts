import { signalStore, withState } from '@ngrx/signals';
import { withPluginsSelectors } from './plugins.selectors';
import { withPluginsMethods } from './plugins.methods';
import { Plugin } from '../../../models/plugin.model';
import { Error } from '../../../models/error.model';
import { PendingBuild } from '../../../models';

export enum ToggleType {
  All = 'all',
  Favorites = 'favorites',
  Pending = 'pending',
}

export interface FilterMeta {
  toggleType: ToggleType;
  searchString: string;
}

export interface PluginsState {
  plugins: Plugin[];
  buildsRequiringAttention: PendingBuild[];
  loading: boolean;
  error: Error;
  filter: FilterMeta;
}

export const initialPluginsState: PluginsState = {
  plugins: [],
  buildsRequiringAttention: [],
  loading: false,
  error: undefined,
  filter: {
    toggleType: ToggleType.All,
    searchString: '',
  },
};

export const PluginsStore = signalStore(
  { providedIn: 'root' },
  withState(initialPluginsState),
  withPluginsSelectors(),
  withPluginsMethods(),
);
