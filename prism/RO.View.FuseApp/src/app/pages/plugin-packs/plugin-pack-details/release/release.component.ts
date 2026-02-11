import { SelectionModel } from '@angular/cdk/collections';
import { CdkTableModule } from '@angular/cdk/table';
import { CommonModule } from '@angular/common';
import {
  Component,
  computed,
  effect,
  inject,
  Signal,
  signal,
} from '@angular/core';
import { MatLegacyTableModule as MatTableModule } from '@angular/material/legacy-table';
import { MatSortModule } from '@angular/material/sort';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';
import { ActionBarModule } from '@sdo/web-components/action-bar';
import { ButtonModule, ButtonType } from '@sdo/web-components/button';
import { CheckboxModule } from '@sdo/web-components/checkbox';
import {
  SdoCommonDialogService,
  SdoThemePalette,
} from '@sdo/web-components/core';
import { PanelModule } from '@sdo/web-components/expansion-panel';
import { IconModule } from '@sdo/web-components/icon';
import { PageRouteDataHandler } from '@sdo/web-components/layout';
import { MessageModule } from '@sdo/web-components/message';
import { PageWithActionBarModule } from '@sdo/web-components/page-with-action-bar';

import {
  SearchComponent,
  StatusLightComponent,
  SubHeaderComponent,
} from 'src/app/core/components/index';
import { Build, ReleaseStatus, releaseStatusMap } from 'src/app/core/models';
import {
  BuildsStore,
  BuildToggleType,
  SingleBuildStore,
  SinglePackStore,
} from 'src/app/core/signal-stores/index';
import { DateFormatPipe } from 'src/app/pipes/date-format/date-format.pipe';

@Component({
  selector: 'sdo-release',
  standalone: true,
  templateUrl: './release.component.html',
  styleUrls: ['./release.component.scss'],
  providers: [SdoCommonDialogService],
  imports: [
    CommonModule,
    ActionBarModule,
    PageWithActionBarModule,
    StatusLightComponent,
    PanelModule,
    MatTableModule,
    CdkTableModule,
    ButtonModule,
    MatSortModule,
    CheckboxModule,
    DateFormatPipe,
    IconModule,
    SubHeaderComponent,
    MessageModule,
    RouterModule,
    SearchComponent,
  ],
})
export class ReleaseComponent {
  public readonly sbs = inject(SingleBuildStore);
  public readonly cps = inject(SinglePackStore);
  public readonly bs = inject(BuildsStore);
  public readonly router = inject(Router);
  public readonly route = inject(ActivatedRoute);
  public readonly dialogService = inject(SdoCommonDialogService);
  public readonly pageDataHandler = inject(PageRouteDataHandler);

  public readonly ButtonType = ButtonType;
  public readonly SdoThemePalette = SdoThemePalette;

  protected selection = signal<SelectionModel<Build>>(
    new SelectionModel<Build>(true, []),
  );
  protected releaseStatusMap = signal(releaseStatusMap);
  public expandRelease: boolean = false;
  public productionBuilds: Signal<Build[]>;
  public hiddenBuilds: Signal<Build[]>;

  constructor() {
    this.bs.filter().toggleType = BuildToggleType.Release;

    this.productionBuilds = computed(() => {
      if (!this.bs.productionBuilds()) return undefined;

      return this.bs.productionBuilds().filter((b) => !b.isHidden);
    });

    this.hiddenBuilds = computed(() => {
      if (!this.bs.productionBuilds()) return undefined;

      return this.bs.productionBuilds().filter((b) => b.isHidden);
    });
    effect(
      () => {
        if (
          !this.bs.loading() &&
          (this.bs.releaseCandidates().length > 0 ||
            this.bs.productionBuilds().length > 0)
        ) {
          const buildId = this.route.snapshot.firstChild?.params.buildId;
          const build =
            buildId &&
            (this.bs.releaseCandidates().find((b) => b.id === buildId) ??
              this.bs.productionBuilds().find((b) => b.id === buildId));

          if (build) {
            this.expandRelease = build.buildType === 'Production';
            this.sbs.setBuild(build, this.cps.pack().id);
            this.sbs.getAuditLogsById(build.id);
            this.router.navigate([
              'plugin-packs',
              this.cps.pack().id,
              'releases',
              buildId,
            ]);
          } else {
            this.selectFirstBuild();
          }
        }
      },
      { allowSignalWrites: true },
    );
  }

  private selectFirstBuild() {
    if (this.bs.releaseCandidates().length > 0) {
      this.sbs.setBuild(this.bs.releaseCandidates()[0], this.cps.pack().id);
      this.sbs.getAuditLogsById(this.bs.releaseCandidates()[0].id);
      this.expandRelease = false;
      this.router.navigate([
        'plugin-packs',
        this.cps.pack().id,
        'releases',
        this.bs.releaseCandidates()[0].id,
      ]);
    }
  }

  protected getStatus(release: Build) {
    /*
     * if (release?.isHidden) {
     *   return releaseStatusMap[ReleaseStatus.HiddenFromStore];
     * }
     */

    return releaseStatusMap[<ReleaseStatus>release.releaseStatus];
  }

  protected getShortVersion(release: Build) {
    const version = release.version.split('-');
    return version[0];
  }

  public loadRelease(build: Build) {
    this.sbs.setBuild(build, this.cps.pack().id);
    this.sbs.getAuditLogsById(build.id);
  }
}
