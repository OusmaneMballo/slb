import { computed } from '@angular/core';
import { signalStoreFeature, type, withComputed } from '@ngrx/signals';
import { ButtonType } from '@sdo/web-components/button';
import { SdoThemePalette } from '@sdo/web-components/core';
import { FAVORITE_PLUGINS_KEY, THEME_KEY } from './constants';
import { UserPreferenceState } from './user-preference.store';

export function withUserPreferenceSelectors() {
  return signalStoreFeature(
    { state: type<UserPreferenceState>() },
    withComputed(({ userPreference: items, loading }) => ({
      theme: computed(() => {
        return items() ? items()[THEME_KEY] : 'light';
      }),
      isDarkMode: computed(() => {
        return items() ? items()[THEME_KEY] === 'dark' : false;
      }),
      isLightMode: computed(() => {
        return items() ? items()[THEME_KEY] === 'light' : true;
      }),
      favoritePlugins: computed(() => {
        const favoritePlugins = items() ? items()[FAVORITE_PLUGINS_KEY] : '';
        return favoritePlugins && favoritePlugins.length > 0
          ? favoritePlugins.split(',')
          : [];
      }),
      hasValidUserPreference: computed(() => {
        return loading() ? false : items() !== undefined;
      }),
      SdoThemePalette: computed(() => SdoThemePalette),
      ButtonType: computed(() => ButtonType),
    })),
  );
}
