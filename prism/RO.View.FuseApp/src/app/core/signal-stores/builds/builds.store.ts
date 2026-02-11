import { signalStore, withState } from '@ngrx/signals';
import { withBuildsSelectors } from './builds.selectors';
import { withBuildsMethods } from './builds.methods';
import { Build } from '../../models/build.model';
import { UpdateStatus } from '../../models/update-status.model';
import { Error } from '../../models/error.model';

export enum BuildToggleType {
  All = 'All',
  New = 'New',
  Archived = 'Archived',
  Release = 'ReleaseCandidate',
}

export interface FilterMeta {
  toggleType: BuildToggleType;
  searchString: string;
}

export interface BuildsState {
  pluginId: string;
  builds: Build[];
  releaseCandidates: Build[];
  archivedBuilds: Build[];
  productionBuilds: Build[];
  loading: boolean;
  loadingError: string;
  updateStatus: UpdateStatus;
  updateError: Error;

  filter: FilterMeta;
}

export const initialState: BuildsState = {
  pluginId: undefined,
  builds: [],
  releaseCandidates: [],
  archivedBuilds: [],
  productionBuilds: [],
  loading: false,
  loadingError: '',
  updateStatus: UpdateStatus.None,
  updateError: undefined,

  filter: {
    toggleType: BuildToggleType.All,
    searchString: '',
  },
};

export const BuildsStore = signalStore(
  { providedIn: 'root' },
  withState(initialState),
  withBuildsSelectors(),
  withBuildsMethods(),
);
