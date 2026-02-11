import { computed } from '@angular/core';
import { signalStoreFeature, type, withComputed } from '@ngrx/signals';
import { BuildToggleType, BuildsState } from './builds.store';

export function withBuildsSelectors() {
  return signalStoreFeature(
    { state: type<BuildsState>() },
    withComputed(({ builds, archivedBuilds, filter }) => ({
      filteredBuilds: computed(() => {
        const filteredBuilds = [];
        let searchStringArray = [];
        if (filter.searchString() !== '')
          searchStringArray = filter.searchString().split(' ');

        builds().forEach((build) => {
          let buildsFound: boolean = true;
          searchStringArray.forEach((searchString) => {
            buildsFound =
              build.name?.toLowerCase().includes(searchString?.toLowerCase()) ||
              build.buildId
                ?.toLowerCase()
                .includes(searchString?.toLowerCase()) ||
              build.buildNumber
                ?.toLowerCase()
                .includes(searchString?.toLowerCase()) ||
              build.createdBy?.displayName
                ?.toLowerCase()
                .includes(searchString?.toLowerCase()) ||
              build.buildType
                ?.toString()
                .toLowerCase()
                .includes(searchString?.toLowerCase());
          });

          if (buildsFound) filteredBuilds.push(build);
        });

        return filter().toggleType === BuildToggleType.All
          ? filteredBuilds
          : filteredBuilds.filter(
              (build) =>
                build.buildType === filter().toggleType && !build.isArchived,
            );
      }),
      filteredArchivedBuilds: computed(() => {
        const filteredBuilds = [];
        let searchStringArray = [];
        if (filter.searchString() !== '')
          searchStringArray = filter.searchString().split(' ');

        archivedBuilds().forEach((build) => {
          let buildsFound: boolean = true;
          searchStringArray.forEach((searchString) => {
            buildsFound =
              build.name?.toLowerCase().includes(searchString?.toLowerCase()) ||
              build.buildId
                ?.toLowerCase()
                .includes(searchString?.toLowerCase()) ||
              build.buildNumber
                ?.toLowerCase()
                .includes(searchString?.toLowerCase()) ||
              build.createdBy?.displayName
                ?.toLowerCase()
                .includes(searchString?.toLowerCase()) ||
              build.buildType
                ?.toString()
                .toLowerCase()
                .includes(searchString?.toLowerCase());
          });

          if (buildsFound) filteredBuilds.push(build);
        });

        return filteredBuilds;
      }),
      getNoDataMessage: computed(() => {
        if (filter().toggleType === BuildToggleType.Archived) {
          return 'There are no archived builds available.';
        }

        if (filter().toggleType === BuildToggleType.New) {
          return 'There are no new builds available.';
        }

        if (filter().toggleType === BuildToggleType.All) {
          return 'There are no builds available.';
        }
      }),
    })),
  );
}
