import { computed } from '@angular/core';
import { signalStoreFeature, type, withComputed } from '@ngrx/signals';
import { PluginRelease } from '../../models/platform-plugin-release';
import { PlatformPluginReleasesState } from './platform-plugin-releases.store';

export function withPlatformPluginReleasesSelectors() {
  return signalStoreFeature(
    { state: type<PlatformPluginReleasesState>() },
    withComputed(({ platformPluginReleases, platformReleases, loading }) => ({
      stackDataset: computed<any[]>(() => {
        const pluginPlatformReleases = platformPluginReleases();
        if (!pluginPlatformReleases) return [];

        const dataSets = [];

        for (const platform in pluginPlatformReleases) {
          const pluginRelease: PluginRelease[] =
            pluginPlatformReleases[platform];
          if (pluginRelease.length <= 0) return;

          const data = [];
          let prevIndex = 0;
          const totalReleases = platformReleases().length - 1;
          pluginRelease.forEach((release, currentIndex) => {
            if (release.plugin) {
              if (data.length === 0) {
                data.push({
                  key: release.plugin.version,
                  value: [currentIndex, totalReleases],
                });
              } else {
                data[data.length - 1].value[1] = currentIndex - prevIndex;

                data.push({
                  key: release.plugin.version,
                  value: [0, totalReleases - currentIndex],
                });
                prevIndex = currentIndex;
              }
            }
          });

          if (data.length > 0) {
            Object.keys(pluginPlatformReleases).forEach((platform) => {
              dataSets.push({
                label: '',
                stack: platform,
                data: [[0, 0]],
              });
            });

            data.forEach((item) => {
              dataSets.push({
                label: item.key,
                stack: platform,
                data: [item.value],
              });
            });
          }
        }

        return dataSets;
      }),
      platforms: computed<string[]>(() => {
        const pluginPlatformReleases = platformPluginReleases();
        if (!pluginPlatformReleases) return [];

        return Object.keys(pluginPlatformReleases);
      }),
    })),
  );
}
