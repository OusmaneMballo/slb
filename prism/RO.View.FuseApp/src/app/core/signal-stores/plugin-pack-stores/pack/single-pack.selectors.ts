import { computed } from '@angular/core';
import { signalStoreFeature, type, withComputed } from '@ngrx/signals';

import { PluginStatus, UpdateStatus } from '../../../models';
import { SinglePackState } from './single-pack.store';

export function withSinglePackSelectors() {
  return signalStoreFeature(
    { state: type<SinglePackState>() },
    withComputed(
      ({ pack: currentPack, updateStatus, deleteStatus, loading }) => ({
        packById: computed(() => currentPack()),
        accepted: computed(
          () => currentPack()?.status === PluginStatus.Accepted,
        ),
        rejected: computed(
          () => currentPack()?.status === PluginStatus.Rejected,
        ),
        readyForReview: computed(
          () => currentPack()?.status === PluginStatus.ReadyForReview,
        ),
        draft: computed(() => currentPack()?.status === PluginStatus.New),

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
        packStatus: computed(() => currentPack()?.status),
      }),
    ),
  );
}
