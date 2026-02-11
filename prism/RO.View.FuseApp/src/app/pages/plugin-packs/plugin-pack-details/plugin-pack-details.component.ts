import { CommonModule } from '@angular/common';
import { Component, inject, signal } from '@angular/core';
import { ActivatedRoute, Route, Router, RouterModule } from '@angular/router';
import { AsyncLoaderModule } from '@sdo/web-components/async-loader';
import { ButtonModule, ButtonType } from '@sdo/web-components/button';
import {
  SdoCommonDialogService,
  SdoThemePalette,
} from '@sdo/web-components/core';
import { IconModule } from '@sdo/web-components/icon';
import {
  DashboardLayoutState,
  MenuItem,
  PageRouteDataHandler,
} from '@sdo/web-components/layout';
import { TagModule } from '@sdo/web-components/tag';
import { assign } from 'lodash';
import { Observable, combineLatest, map, of } from 'rxjs';

import { AppTitleDirective } from 'src/app/core/directives/portal.directive';
import { ActionType, pluginStatusMap } from 'src/app/core/models/index';
import {
  AttachmentStore,
  BuildsStore,
  SinglePackStore,
} from 'src/app/core/signal-stores/index';
import { PlatformPluginReleasesStore } from 'src/app/core/signal-stores/platform-pluing-releases/platform-plugin-releases.store';
import { PluginNotFoundComponent } from '../../../core/components/errors/plugin-not-found.component';
import { PageWithNavComponent } from '../../../core/components/layout/dashboard/page-with-nav/page-with-nav.component';
import { StatusLightComponent } from '../../../core/components/status-light/status-light.component';
import { SubHeaderComponent } from '../../../core/components/sub-header/sub-header.component';
import { DateFormatPipe } from '../../../pipes/date-format/date-format.pipe';
import { plugin_pack_details_routes } from './plugin-pack-details.routes';

@Component({
  standalone: true,
  selector: 'sdo-plugin-pack-details',
  templateUrl: './plugin-pack-details.component.html',
  styleUrls: ['./plugin-pack-details.component.scss'],
  providers: [SdoCommonDialogService],
  imports: [
    CommonModule,
    RouterModule,
    PluginNotFoundComponent,
    AsyncLoaderModule,
    PageWithNavComponent,
    AppTitleDirective,
    SubHeaderComponent,
    DateFormatPipe,
    TagModule,
    ButtonModule,
    IconModule,
    StatusLightComponent,
  ],
})
export class PluginPackDetailsComponent {
  public readonly sps = inject(SinglePackStore);
  public readonly bs = inject(BuildsStore);
  public readonly router = inject(Router);
  public readonly route = inject(ActivatedRoute);
  public readonly pageDataHandler = inject(PageRouteDataHandler);
  public readonly attachmentStore = inject(AttachmentStore);
  public readonly ppss = inject(PlatformPluginReleasesStore);

  public menuItems$: Observable<Array<MenuItem>>;
  public pageTitle$: Observable<string>;

  public readonly ButtonType = ButtonType;
  public readonly SdoThemePalette = SdoThemePalette;
  public readonly ActionType = ActionType;
  protected readonly DashboardLayoutState = DashboardLayoutState;
  protected pluginStatusMap = signal(pluginStatusMap);

  protected refetch = signal(false);

  constructor() {
    this.fetchPlugin(this.route.snapshot.params.pluginPackId);

    this.menuItems$ = this.autoSelectMenuItemBasedOnActiveRoute(
      of(this.getMenuItems(plugin_pack_details_routes)),
    );
    this.pageTitle$ = this.pageDataHandler.pageTitle$;
  }

  private fetchPlugin(pluginPackId: string) {
    if (
      pluginPackId &&
      (!this.sps.pack() || this.sps.pack()?.id !== pluginPackId)
    ) {
      this.sps.getPluginById(pluginPackId);
      this.sps.getAuditLogsById(pluginPackId);
      this.bs.loadBuilds(pluginPackId);
      this.bs.loadArchivedBuilds(pluginPackId);
      this.bs.loadProductionBuilds(pluginPackId);
      this.bs.loadReleaseBuilds(pluginPackId);

      this.ppss.getPlatformPluginReleaseById(pluginPackId);
    }
  }

  private autoSelectMenuItemBasedOnActiveRoute(
    menuItems: Observable<Array<MenuItem>>,
  ): Observable<Array<MenuItem>> {
    return combineLatest([menuItems, this.pageDataHandler.selectedRoute$]).pipe(
      map(([items, selectedRoute]) =>
        items.map((item: MenuItem) => {
          if (item.children) {
            item.children.forEach(
              (child: MenuItem) =>
                (child.selected = selectedRoute.routeConfig.path.includes(
                  child.path,
                )),
            );
            return item;
          } else {
            let selected: boolean = selectedRoute.routeConfig.path.includes(
              item.path,
            );
            if (selectedRoute.routeConfig.data?.parent)
              selected = selectedRoute.routeConfig.data?.parent.includes(
                item.path,
              );

            return assign({}, item, { selected, disabled: selected });
          }
        }),
      ),
    );
  }

  private getMenuItems(
    routes: Route[],
    force: boolean = false,
  ): Array<MenuItem> {
    const menuItemsByRoutes = routes
      .filter((route) => route.data && (force || !route.data.isChild))
      .map(
        (route) =>
          <MenuItem>{
            path: route.path,
            name: route.data.name,
            icon: route.data.icon,
            enabled: true,
            expanded: route.data?.expanded || false,
            children: route.data.children
              ? this.getMenuItems(
                  routes.filter(
                    (globalRoute) =>
                      route.data.children.indexOf(globalRoute.path) >= 0,
                  ),
                  true,
                )
              : undefined,
          },
      );

    return menuItemsByRoutes;
  }

  protected getLastModifiedDate() {
    return this.sps.pack()?.modifiedDate
      ? this.sps.pack()?.modifiedDate
      : this.sps.pack()?.createdDate;
  }

  protected getLastModifiedName() {
    return this.sps.pack()?.modifiedDate
      ? this.sps.pack()?.modifiedBy?.displayName
      : this.sps.pack()?.createdBy?.displayName;
  }
}
