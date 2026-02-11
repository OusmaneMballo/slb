import { computed } from '@angular/core';
import { signalStoreFeature, type, withComputed } from '@ngrx/signals';

import { PluginStatus, UpdateStatus } from '../../../models';
import { SinglePluginState } from './single-plugin.store';

export function withSinglePluginSelectors() {
  return signalStoreFeature(
    { state: type<SinglePluginState>() },
    withComputed(
      ({ plugin: currentPlugin, updateStatus, deleteStatus, loading }) => ({
        pluginById: computed(() => currentPlugin()),
        accepted: computed(
          () => currentPlugin()?.status === PluginStatus.Accepted,
        ),
        rejected: computed(
          () => currentPlugin()?.status === PluginStatus.Rejected,
        ),
        readyForReview: computed(
          () => currentPlugin()?.status === PluginStatus.ReadyForReview,
        ),
        draft: computed(() => currentPlugin()?.status === PluginStatus.New),

        updating: computed(() => updateStatus() === UpdateStatus.Started),
        updateSuccess: computed(() => updateStatus() === UpdateStatus.Success),
        deleting: computed(() => deleteStatus() === UpdateStatus.Started),
        deleteSuccess: computed(() => deleteStatus() === UpdateStatus.Success),
        isWorking: computed(
          () =>
            updateStatus() === UpdateStatus.Started ||
            deleteStatus() === UpdateStatus.Started ||
            loading(),
        ),
        fetchPlugin: computed(() => updateStatus() === UpdateStatus.Success),
        pluginStatus: computed(() => currentPlugin()?.status),
      }),
    ),
  );
}
