import { signalStore, withState } from '@ngrx/signals';
import { Error } from '../../models/error.model';
import { PlatformPluginRelease } from '../../models/platform-plugin-release';
import { withPlatformPluginReleaseMethods } from './platform-plugin-releases.methods';
import { withPlatformPluginReleasesSelectors } from './platform-plugin-releases.selectors';

export interface PlatformPluginReleasesState {
  platformPluginReleases: PlatformPluginRelease;
  platformReleases: string[];
  pluginReleases: {};
  loading: boolean;
  loadingError: Error;
}

export const initialState: PlatformPluginReleasesState = {
  platformPluginReleases: undefined,
  platformReleases: [],
  pluginReleases: [],
  loading: false,
  loadingError: undefined,
};

export const PlatformPluginReleasesStore = signalStore(
  { providedIn: 'root' },
  withState(initialState),
  withPlatformPluginReleasesSelectors(),
  withPlatformPluginReleaseMethods(),
);
