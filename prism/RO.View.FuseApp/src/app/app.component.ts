import { HttpClientModule } from '@angular/common/http';
import {
  Component,
  Signal,
  computed,
  effect,
  inject,
  isDevMode,
} from '@angular/core';
import { Route, Router, RouterModule } from '@angular/router';
import { BehaviorSubject, Observable, of } from 'rxjs';

import { CommonModule } from '@angular/common';
import { AsyncLoaderModule } from '@sdo/web-components/async-loader';
import {
  CommonDialogConfig,
  SdoCommonDialogService,
} from '@sdo/web-components/core';
import { DialogModule } from '@sdo/web-components/dialog';
import {
  AppItem,
  DashboardHeaderToolbarItem,
  DashboardWidgetsModule,
  PageRouteDataHandler,
  DashboardModule as WCDashboardModule,
} from '@sdo/web-components/layout';
import { MessageModule } from '@sdo/web-components/message';
import { FuseDashboardComponent } from 'src/app/core/components/layout/dashboard/fuse-dashboard.component';
import { routes } from './app.routes';
import { UnauthorizedComponent } from './core/components/errors/unauthorized.component';
import { UserAssistanceItemComponent } from './core/components/header-toolbar/user-assistance/user-assistance-item.component';
import { UserToolbarItemComponent } from './core/components/header-toolbar/user-toolbar-item/user-toolbar-item.component';
import { AppNavComponent } from './core/components/layout/dashboard/app-nav/app-nav.component';
import { TokenRefreshService } from './core/services/token-refresh.service';
import {
  AuthStore,
  UserInfoStore,
  UserPreferenceStore,
} from './core/signal-stores';

@Component({
  standalone: true,
  selector: 'app-root',
  templateUrl: './app.component.html',
  styleUrls: ['./app.component.scss'],
  providers: [SdoCommonDialogService],
  imports: [
    RouterModule,
    DashboardWidgetsModule,
    WCDashboardModule,
    HttpClientModule,
    CommonModule,
    AsyncLoaderModule,
    MessageModule,
    DialogModule,
    FuseDashboardComponent,
    UnauthorizedComponent,
    AppNavComponent,
  ],
})
export class AppComponent {
  public readonly authStore = inject(AuthStore);
  public readonly ups = inject(UserPreferenceStore);
  public readonly uis = inject(UserInfoStore);
  public readonly tokenRefreshService = inject(TokenRefreshService);
  public readonly pageRouteDataHandler = inject(PageRouteDataHandler);
  public readonly dialogService = inject(SdoCommonDialogService);
  public readonly router = inject(Router);
  public readonly pageDataHandler = inject(PageRouteDataHandler);

  public appItems$: BehaviorSubject<Array<AppItem>> = new BehaviorSubject([]);
  public toolBarItems: Array<DashboardHeaderToolbarItem<any>>;
  public productName$: Observable<string>;
  public loading: Signal<boolean>;
  public initSuccess: Signal<boolean>;
  public appGoodToStart: Signal<boolean>;

  constructor() {
    this.pageRouteDataHandler.selectedRoute$.subscribe((route) => {
      const appItems = this.getAppItems(routes);
      if (!route || !appItems) return;

      appItems.forEach((appItem) => {
        const [, topRoute] = route.pathFromRoot;
        if (topRoute) {
          appItem.isThisApp = topRoute?.data?.name === appItem.title;
        }
      });

      this.appItems$.next(appItems);
    });

    this.loading = computed(
      () =>
        this.authStore.loading() ||
        this.uis.loadingCurrentUser() ||
        this.ups.loading(),
    );

    this.initSuccess = computed(
      () =>
        this.authStore.isAuthorized() &&
        this.uis.isValidUser() &&
        this.ups.hasValidUserPreference(),
    );

    this.appGoodToStart = computed(
      () => this.authStore.isAuthorized() && this.uis.isValidUser(),
    );

    this.toolBarItems = [
      {
        type: UserAssistanceItemComponent,
        displayOrder: 1,
      },
      {
        type: UserToolbarItemComponent,
        displayOrder: 2,
      },
    ];

    this.productName$ = of('DrillOps Fuse');

    effect(() => {
      if (this.authStore.isUnAuthorized()) {
        this.dialogService
          .openConfirmationDialog(this.confirmationDialogConfig, () => {
            if (isDevMode()) {
              location.href = '/localdev/login';
            } else {
              location.reload();
            }
          })
          .afterClosed();
      }
    });
  }

  protected isGlobalNavOpen: boolean = false;

  protected changeGlobalNavigationVisibility(
    visibility: boolean = !this.isGlobalNavOpen,
  ): void {
    this.isGlobalNavOpen = visibility;
  }

  private getAppItems(routes: Route[]): Array<AppItem> {
    let appItemsByRoutes = routes
      .filter((route) => route.data && !route.data.isChild)
      .map(
        (route) =>
          <AppItem>{
            path: route.path,
            title: route.data.name,
            icon: route.data.icon,
            isThisApp: false,
            enabled: true,
          },
      );

    if (!this.uis.isAdmin()) {
      appItemsByRoutes = appItemsByRoutes.filter((x) => x.path !== 'groups');
    }

    return appItemsByRoutes;
  }

  private confirmationDialogConfig: CommonDialogConfig = {
    title: 'Session timeout',
    text: 'Refresh the page to recover',
    confirmButtonLabel: 'Refresh',
    cancelButtonLabel: 'Cancel',
  };
}
