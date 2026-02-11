import { CommonModule } from '@angular/common';
import {
  Component,
  Signal,
  ViewChild,
  computed,
  inject,
  signal,
} from '@angular/core';
import { FormsModule } from '@angular/forms';
import { MatIconModule } from '@angular/material/icon';
import { MatLegacyInputModule as MatInputModule } from '@angular/material/legacy-input';
import {
  MatLegacyTableDataSource as MatTableDataSource,
  MatLegacyTableModule as MatTableModule,
} from '@angular/material/legacy-table';
import { MatSort, MatSortModule } from '@angular/material/sort';
import { Router, RouterLink } from '@angular/router';
import { ActionBarModule } from '@sdo/web-components/action-bar';
import { AsyncLoaderModule } from '@sdo/web-components/async-loader';
import { ButtonModule } from '@sdo/web-components/button';
import { ButtonToggleModule } from '@sdo/web-components/button-toggle';
import {
  SdoCommonDialogService,
  SdoThemePalette,
} from '@sdo/web-components/core';
import { IconModule } from '@sdo/web-components/icon';
import { ColumnFilterModule } from '@sdo/web-components/material-table/column-filter';
import { PageWithActionBarModule } from '@sdo/web-components/page-with-action-bar';

import { MatLegacySelectModule as MatSelectModule } from '@angular/material/legacy-select';

import { PortalModule } from '@angular/cdk/portal';
import { CdkTableModule } from '@angular/cdk/table';
import { MatLegacyMenuModule as MatMenuModule } from '@angular/material/legacy-menu';
import { FieldLayout } from '@sdo/web-components/field';
import {
  FileUploadModule,
  FileUploader,
} from '@sdo/web-components/file-upload';
import { ProgressBarModule } from '@sdo/web-components/progress-bar';
import { TooltipModule } from '@sdo/web-components/tooltip';
import { AppTitleDirective } from 'src/app/core/directives/portal.directive';

import {
  PluginStatus,
  pluginStatusMap,
} from 'src/app/core/models/status.model';
import { SearchComponent } from '../../../core/components/search/search.component';
import { StatusLightComponent } from '../../../core/components/status-light/status-light.component';

import {
  BuildsStore,
  SinglePluginStore,
  UserInfoStore,
} from 'src/app/core/signal-stores';

import { Plugin, RoleType } from 'src/app/core/models';

import { PlatformPluginReleasesStore } from 'src/app/core/signal-stores/platform-pluing-releases/platform-plugin-releases.store';
import {
  PluginsStore,
  ToggleType,
} from 'src/app/core/signal-stores/plugins-stores/plugins/plugins.store';

import { UserPreferenceStore } from '../../../core/signal-stores/user-preference/user-preference.store';
import { DateFormatPipe } from '../../../pipes/date-format/date-format.pipe';

@Component({
  standalone: true,
  selector: 'sdo-plugins-list',
  templateUrl: './plugins-list.component.html',
  styleUrls: ['./plugins-list.component.scss'],
  providers: [SdoCommonDialogService],
  imports: [
    CommonModule,
    MatTableModule,
    MatInputModule,
    IconModule,
    PageWithActionBarModule,
    ActionBarModule,
    ButtonModule,
    ButtonToggleModule,
    MatSortModule,
    RouterLink,
    AsyncLoaderModule,
    MatIconModule,
    MatSelectModule,
    MatMenuModule,
    ColumnFilterModule,
    CdkTableModule,
    FormsModule,
    DateFormatPipe,
    FileUploadModule,
    ProgressBarModule,
    PortalModule,
    AppTitleDirective,
    SearchComponent,
    StatusLightComponent,
    TooltipModule,
  ],
})
export class PluginsListComponent {
  public readonly SearchFieldLayout = FieldLayout;
  public fileUploader = new FileUploader({ queueLimit: 1 });

  public readonly ps = inject(PluginsStore);
  public readonly bs = inject(BuildsStore);
  public readonly sps = inject(SinglePluginStore);
  public readonly uis = inject(UserInfoStore);
  public readonly ups = inject(UserPreferenceStore);
  public readonly ppss = inject(PlatformPluginReleasesStore);
  public readonly router = inject(Router);
  protected toggleTypes = Object.keys(ToggleType);
  protected pluginStatusMap = signal(pluginStatusMap);

  protected SdoThemePalette = SdoThemePalette;

  protected columnsToDisplay: Array<string> = [
    'fav',
    'name',
    'status',
    'projectManager',
    'createdBy',
    'createdDate',
    'modifiedDate',
  ];

  protected tableDataSource: Signal<MatTableDataSource<Plugin>>;

  @ViewChild('sort', { static: true })
  private sort: MatSort;

  constructor() {
    this.ps.loadPlugins();
    if (
      this.uis.currentGroup() === RoleType.QA ||
      this.uis.currentGroup() === RoleType.DeploymentManager
    )
      this.ps.loadBuildsRequiringAttention(this.uis.currentGroup());

    this.tableDataSource = computed(() => {
      let plugins = this.ps.filteredPlugins();
      switch (this.ps.filter().toggleType) {
        case ToggleType.Favorites:
          plugins = plugins.filter((plugin) =>
            this.ups.favoritePlugins().includes(plugin.id),
          );
          break;
        case ToggleType.Pending:
          plugins = plugins.filter(
            (plugin) => this.checkRequiringAttention(plugin) !== '',
          );
          break;
      }

      const dataSource = new MatTableDataSource<Plugin>(plugins);
      dataSource.sort = this.sort;
      return dataSource;
    });
  }

  public addToFavorites(plugin: Plugin): void {
    this.ups.setFavoritePlugins(plugin);
  }

  public onSearchChange = (searchString: string) =>
    this.ps.setSearchString(searchString);

  public onToggleChanged = (toggleValue: string) =>
    this.ps.setToggleType(<ToggleType>toggleValue);

  public getFavoritesIconColor(pluginId: string): SdoThemePalette {
    return this.ups.favoritePlugins().includes(pluginId)
      ? SdoThemePalette.Warning
      : SdoThemePalette.Primary;
  }

  public loadPlugin(plugin: Plugin) {
    this.sps.setPlugin(plugin);
    this.sps.getAuditLogsById(plugin.id);
    this.bs.loadBuilds(plugin.id);
    this.bs.loadArchivedBuilds(plugin.id);
    this.bs.loadProductionBuilds(plugin.id);
    this.bs.loadReleaseBuilds(plugin.id);
    this.ppss.getPlatformPluginReleaseById(plugin.id);
  }

  public getTagType = (status) => pluginStatusMap[status];

  public checkRequiringAttention(plugin: Plugin): string {
    if (
      this.uis.currentGroup() === RoleType.Business &&
      plugin.status === PluginStatus.PendingBusinessReview
    )
      return `${plugin.id}/info`;
    if (
      this.uis.currentGroup() === RoleType.Technical &&
      plugin.status === PluginStatus.PendingTechnicalReview
    )
      return `${plugin.id}/info`;
    const buildsRequiringAttention = this.ps.buildsRequiringAttention();
    for (const build of buildsRequiringAttention) {
      if (plugin.id === build.pluginId) {
        return `${build.pluginId}/releases/${build.builds[0].buildId}`;
      }
    }

    return '';
  }

  public getAttentionTooltip(id: string): string {
    const buildsRequiringAttention = this.ps.buildsRequiringAttention();
    for (const build of buildsRequiringAttention) {
      if (id === build.pluginId) {
        return `This plugin has ${build.builds.length} build(s) requiring your attention`;
      }
    }
  }

  public routeToBuild(plugin: Plugin): void {
    const route = this.checkRequiringAttention(plugin);
    if (route !== '') {
      this.loadPlugin(plugin);
      this.router.navigate([`../plugins/${route}`]);
    }
  }
}
