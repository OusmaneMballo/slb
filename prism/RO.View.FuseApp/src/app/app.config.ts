import {
  HTTP_INTERCEPTORS,
  provideHttpClient,
  withInterceptorsFromDi,
} from '@angular/common/http';
import {
  APP_INITIALIZER,
  ApplicationConfig,
  importProvidersFrom,
  isDevMode,
  signal,
} from '@angular/core';
import { provideAnimations } from '@angular/platform-browser/animations';
import { provideRouter } from '@angular/router';
import { ThemeModule } from '@sdo/web-components/core';
import { FieldValidationModule } from '@sdo/web-components/field';
import { ToastModule } from '@sdo/web-components/toast';

import { Observable, Subject, interval, takeUntil } from 'rxjs';

import { routes } from './app.routes';
import { PrismInterceptor } from './core/interceptors/prism-interceptor';
import {
  AuthStore,
  UserInfoStore,
  UserPreferenceStore,
} from './core/signal-stores';

function redirect() {
  if (isDevMode()) location.href = '/errors/unauthorized-dev.html';
  else location.href = '/fuse/errors/unauthorized.html';
}

function nodepartment() {
  location.href = '/errors/nodepartment.html';
}

export function initializeApp(authStore, userInfoStore, userPreferenceStore) {
  return (): Observable<any> => {
    console.info('Initializing Fuze...');
    authStore.loadContext();
    const dispatched = signal<boolean>(false);
    const timer = interval(500);
    const stop$ = new Subject();
    const timeOb$ = timer.pipe(takeUntil(stop$));

    timeOb$.subscribe((val) => {
      if (!authStore.loading() && !authStore.isAuthorized()) {
        redirect();
      }

      if (!authStore.loading() && authStore.isAuthorized()) {
        if (!dispatched()) {
          userInfoStore.loadUserInfo();
          userPreferenceStore.loadAllUserPreferences();
          dispatched.set(true);
        } else {
          if (
            !userInfoStore.loadingCurrentUser() &&
            !userInfoStore.isValidUser()
          ) {
            nodepartment();
          }

          if (
            userInfoStore.isValidUser() &&
            userPreferenceStore.hasValidUserPreference()
          ) {
            stop$.next('');
          }
        }
      }

      if (val >= 6) {
        stop$.next('');
      }
    });

    return timeOb$;
  };
}

export const appConfig: ApplicationConfig = {
  providers: [
    provideAnimations(),
    provideHttpClient(withInterceptorsFromDi()),
    provideRouter(routes),
    importProvidersFrom(ToastModule.forRoot()),
    importProvidersFrom(FieldValidationModule.forRoot()),
    importProvidersFrom(
      ThemeModule.forRoot('light', {
        light: ['assets/global_theme_light.css'],
        dark: ['assets/global_theme_dark.css'],
      }),
    ),
    {
      provide: HTTP_INTERCEPTORS,
      useClass: PrismInterceptor,
      multi: true,
    },
    {
      provide: APP_INITIALIZER,
      useFactory: initializeApp,
      multi: true,
      deps: [AuthStore, UserInfoStore, UserPreferenceStore],
    },
  ],
};
