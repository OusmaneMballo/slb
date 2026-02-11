import { computed } from '@angular/core';
import { signalStoreFeature, type, withComputed } from '@ngrx/signals';
import { PluginsState, ToggleType } from './plugins.store';

export function withPluginsSelectors() {
  return signalStoreFeature(
    { state: type<PluginsState>() },
    withComputed(({ plugins, filter }) => ({
      filteredPlugins: computed(() => {
        const filteredPlugins = [];
        let searchStringArray = [];
        if (filter().searchString !== '')
          searchStringArray = filter().searchString.split(' ');

        plugins().forEach((plugin) => {
          let pluginFound: boolean = true;
          searchStringArray.forEach((searchString) => {
            pluginFound =
              plugin.name
                ?.toLowerCase()
                .includes(searchString?.toLowerCase()) ||
              plugin.projectManager
                ?.toLowerCase()
                .includes(searchString?.toLowerCase()) ||
              plugin.createdBy?.displayName
                .toLowerCase()
                .includes(searchString?.toLowerCase()) ||
              plugin.status
                ?.toString()
                .toLowerCase()
                .includes(searchString?.toLowerCase());
          });

          if (pluginFound) filteredPlugins.push(plugin);
        });

        return filteredPlugins;
      }),
      getNoDataMessage: computed(() => {
        if (filter().toggleType === ToggleType.Favorites) {
          return 'There are no favorite plugins available.';
        }

        if (filter().toggleType === ToggleType.Pending) {
          return 'There are no plugins available that require attention.';
        }

        if (filter().toggleType === ToggleType.All) {
          return 'There are no plugins available.';
        }
      }),
    })),
  );
}
