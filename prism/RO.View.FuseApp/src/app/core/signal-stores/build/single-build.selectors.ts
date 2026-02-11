import { signalStoreFeature, type, withComputed } from '@ngrx/signals';
import { SingleBuildState } from './single-build.store';
import { computed } from '@angular/core';
import { UpdateStatus } from '../../models/update-status.model';
import { ReleaseStatus } from '../../models/status.model';

export function withSingleBuildSelectors() {
  return signalStoreFeature(
    { state: type<SingleBuildState>() },
    withComputed(({ build: currentBuild, updateStatus, loading }) => ({
      pluginById: computed(() => currentBuild()),
      releaseStatus: computed(() => currentBuild()?.releaseStatus),
      updating: computed(() => updateStatus() === UpdateStatus.Started),
      updateSuccess: computed(() => updateStatus() === UpdateStatus.Success),

      releaseStatusNew: computed(
        () => currentBuild()?.releaseStatus === ReleaseStatus.New,
      ),
      releaseStatusPendingQaValidation: computed(
        () =>
          currentBuild()?.releaseStatus === ReleaseStatus.PendingQaValidation,
      ),
      releaseStatusQaValidationFailed: computed(
        () =>
          currentBuild()?.releaseStatus === ReleaseStatus.QaValidationFailed,
      ),
      releaseStatusPendingArchitectValidation: computed(
        () =>
          currentBuild()?.releaseStatus ===
          ReleaseStatus.PendingArchitectValidation,
      ),
      releaseStatusArchitectValidationFailed: computed(
        () =>
          currentBuild()?.releaseStatus ===
          ReleaseStatus.ArchitectValidationFailed,
      ),
      releaseStatusPendingRelease: computed(
        () => currentBuild()?.releaseStatus === ReleaseStatus.PendingRelease,
      ),
      releaseStatusAvailableInStore: computed(
        () => currentBuild()?.releaseStatus === ReleaseStatus.AvailableInStore,
      ),

      isWorking: computed(
        () => updateStatus() === UpdateStatus.Started || loading(),
      ),
      fetchPlugin: computed(() => updateStatus() === UpdateStatus.Success),
    })),
  );
}
