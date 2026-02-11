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
import { FileUploadModule } from '@sdo/web-components/file-upload';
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
  SinglePackStore,
  UserInfoStore,
} from 'src/app/core/signal-stores';

import { Plugin, RoleType } from 'src/app/core/models';

import { PlatformPluginReleasesStore } from 'src/app/core/signal-stores/platform-pluing-releases/platform-plugin-releases.store';
import { ToggleType } from 'src/app/core/signal-stores/plugins-stores/plugins/plugins.store';

import { UserPreferenceStore } from '../../../core/signal-stores/user-preference/user-preference.store';
import { DateFormatPipe } from '../../../pipes/date-format/date-format.pipe';
import { PacksStore } from 'src/app/core/signal-stores/plugin-pack-stores/packs/packs.store';
import { PluginPack } from 'src/app/core/models/plugin-pack.model';

@Component({
  standalone: true,
  selector: 'sdo-plugin-pack-list',
  templateUrl: './plugin-pack-list.component.html',
  styleUrls: ['./plugin-pack-list.component.scss'],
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
export class PluginPackListComponent {
  public readonly SearchFieldLayout = FieldLayout;
  public readonly ps = inject(PacksStore);
  public readonly bs = inject(BuildsStore);
  public readonly sps = inject(SinglePackStore);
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
    'createdBy',
    'createdDate',
    'modifiedDate',
  ];

  protected tableDataSource: Signal<MatTableDataSource<PluginPack>>;

  @ViewChild('sort', { static: true })
  private sort: MatSort;

  constructor() {
    this.ps.loadPluginPacks();

    this.tableDataSource = computed(() => {
      let pluginPacks = this.ps.filteredPluginPacks();
      switch (this.ps.filter().toggleType) {
        case ToggleType.Favorites:
          pluginPacks = pluginPacks.filter((plugin) =>
            this.ups.favoritePlugins().includes(plugin.id),
          );
          break;
        case ToggleType.Pending:
          pluginPacks = pluginPacks.filter(
            (pack) => this.checkRequiringAttention(pack) !== '',
          );
          break;
      }

      const dataSource = new MatTableDataSource<PluginPack>(pluginPacks);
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

  public loadPlugin(pack: PluginPack) {
    this.sps.setPluginPack(pack);
    this.sps.getAuditLogsById(pack.id);
    this.bs.loadBuilds(pack.id);
    this.bs.loadArchivedBuilds(pack.id);
    this.bs.loadProductionBuilds(pack.id);
    this.bs.loadReleaseBuilds(pack.id);
  }

  public getTagType = (status) => pluginStatusMap[status];

  public checkRequiringAttention(pack: PluginPack): string {
    if (
      this.uis.currentGroup() === RoleType.Business &&
      pack.status === PluginStatus.PendingBusinessReview
    )
      return `${pack.id}/info`;
    if (
      this.uis.currentGroup() === RoleType.Technical &&
      pack.status === PluginStatus.PendingTechnicalReview
    )
      return `${pack.id}/info`;
    const buildsRequiringAttention = this.ps.buildsRequiringAttention();
    for (const build of buildsRequiringAttention) {
      if (pack.id === build.pluginId) {
        return `${build.pluginId}/releases/${build.builds[0].buildId}`;
      }
    }

    return '';
  }

  public getAttentionTooltip(id: string): string {
    const buildsRequiringAttention = this.ps.buildsRequiringAttention();
    for (const build of buildsRequiringAttention) {
      if (id === build.pluginId) {
        return `This plugin pack has ${build.builds.length} build(s) requiring your attention`;
      }
    }
  }

  public routeToBuild(pack: PluginPack): void {
    const route = this.checkRequiringAttention(pack);
    if (route !== '') {
      this.loadPlugin(pack);
      this.router.navigate([`../plugin-packs/${route}`]);
    }
  }
}
