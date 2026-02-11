import { SelectionModel } from '@angular/cdk/collections';
import { CdkTableModule } from '@angular/cdk/table';
import { CommonModule } from '@angular/common';
import {
  ChangeDetectorRef,
  Component,
  ViewChild,
  effect,
  inject,
  signal,
} from '@angular/core';
import { MatIconModule } from '@angular/material/icon';
import {
  MatLegacyTableModule as MatTableModule,
  MatLegacyTableDataSource as MatTableDataSource,
} from '@angular/material/legacy-table';
import { MatSort, MatSortModule } from '@angular/material/sort';
import { RouterModule } from '@angular/router';
import { AsyncLoaderModule } from '@sdo/web-components/async-loader';
import { ButtonModule, ButtonType } from '@sdo/web-components/button';
import {
  CommonDialogConfig,
  SdoCommonDialogService,
  SdoThemePalette,
} from '@sdo/web-components/core';
import { IconModule } from '@sdo/web-components/icon';
import { TagModule } from '@sdo/web-components/tag';
import { PageRouteDataHandler } from '@sdo/web-components/layout';

import { ActionBarModule } from '@sdo/web-components/action-bar';
import { ButtonToggleModule } from '@sdo/web-components/button-toggle';
import { CheckboxModule } from '@sdo/web-components/checkbox';
import { MessageModule } from '@sdo/web-components/message';
import { PageWithActionBarModule } from '@sdo/web-components/page-with-action-bar';
import { ToastModule } from '@sdo/web-components/toast';

import { Build } from 'src/app/core/models/build.model';
import {
  BuildToggleType,
  BuildsStore,
  SinglePluginStore,
  UserInfoStore,
} from 'src/app/core/signal-stores';

import { SubHeaderComponent } from '../../../../../core/components/sub-header/sub-header.component';
import { SearchComponent } from '../../../../../core/components/search/search.component';
import { DateFormatPipe } from '../../../../../pipes/date-format/date-format.pipe';

@Component({
  standalone: true,
  selector: 'sdo-archived-builds',
  templateUrl: './archived-builds.component.html',
  styleUrls: ['./archived-builds.component.scss'],
  providers: [SdoCommonDialogService],
  imports: [
    MatIconModule,
    CommonModule,
    IconModule,
    MatTableModule,
    CdkTableModule,
    ButtonModule,
    MatSortModule,
    RouterModule,
    AsyncLoaderModule,
    TagModule,
    DateFormatPipe,
    ToastModule,
    MessageModule,
    PageWithActionBarModule,
    ActionBarModule,
    SubHeaderComponent,
    ButtonToggleModule,
    SearchComponent,
    CheckboxModule,
  ],
})
export class ArchivedBuildsComponent {
  public readonly uis = inject(UserInfoStore);
  public readonly cps = inject(SinglePluginStore);
  public readonly bs = inject(BuildsStore);
  public readonly dialogService = inject(SdoCommonDialogService);
  public readonly pageDataHandler = inject(PageRouteDataHandler);

  protected buildToggleTypes = Object.keys(BuildToggleType);

  public readonly ButtonType = ButtonType;
  public readonly SdoThemePalette = SdoThemePalette;

  @ViewChild('sort', { static: true })
  private sort: MatSort;

  protected columnsToDisplay: Array<string> = [
    'select',
    'version',
    'shortDescription',
    'createdDate',
    'artifact',
  ];

  protected tableDataSource: MatTableDataSource<Build>;
  protected selection = signal<SelectionModel<Build>>(
    new SelectionModel<Build>(true, []),
  );

  constructor(private ref: ChangeDetectorRef) {
    this.bs.filter().toggleType = BuildToggleType.Archived;

    effect(() => {
      const dataSource = new MatTableDataSource<Build>(
        this.bs.filteredArchivedBuilds(),
      );
      dataSource.sort = this.sort;
      this.tableDataSource = dataSource;
    });
  }

  protected onSearchChange = (searchString: string) =>
    this.bs.setSearchString(searchString);

  protected restoreBuilds(): void {
    const config: CommonDialogConfig = {
      title: 'Restore Builds',
      text: 'Are you sure you want to restore these Plugin Pack builds?',
      confirmButtonLabel: 'Restore',
      cancelButtonLabel: 'Cancel',
    };

    const confirmationHandler = () => {
      const builds = this.selection().selected.map((b) => b.id);
      if (builds.length > 0) {
        this.bs.restoreManyBuilds(builds);
      }

      this.selection().clear();
    };

    this.dialogService.openConfirmationDialog(config, confirmationHandler);
  }
}
