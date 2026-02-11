import { computed } from '@angular/core';
import { signalStoreFeature, type, withComputed } from '@ngrx/signals';
import { PacksState, ToggleType } from './packs.store';

export function withPacksSelectors() {
  return signalStoreFeature(
    { state: type<PacksState>() },
    withComputed(({ packs, filter }) => ({
      filteredPluginPacks: computed(() => {
        const filteredPluginPacks = [];
        let searchStringArray = [];
        if (filter().searchString !== '')
          searchStringArray = filter().searchString.split(' ');

        packs().forEach((pack) => {
          let packFound: boolean = true;
          searchStringArray.forEach((searchString) => {
            packFound =
              pack.name?.toLowerCase().includes(searchString?.toLowerCase()) ||
              pack.projectManager
                ?.toLowerCase()
                .includes(searchString?.toLowerCase()) ||
              pack.createdBy?.displayName
                .toLowerCase()
                .includes(searchString?.toLowerCase()) ||
              pack.status
                ?.toString()
                .toLowerCase()
                .includes(searchString?.toLowerCase());
          });

          if (packFound) filteredPluginPacks.push(pack);
        });

        return filteredPluginPacks;
      }),
      getNoDataMessage: computed(() => {
        if (filter().toggleType === ToggleType.Favorites) {
          return 'There are no favorite plugin packs available.';
        }

        if (filter().toggleType === ToggleType.Pending) {
          return 'There are no plugin packs available that require attention.';
        }

        if (filter().toggleType === ToggleType.All) {
          return 'There are no plugin packs available.';
        }
      }),
    })),
  );
}
