import { CommonModule } from '@angular/common';
import {
  Component,
  OnDestroy,
  Signal,
  ViewChild,
  computed,
  effect,
  inject,
  signal,
} from '@angular/core';
import { MatDialogModule } from '@angular/material/dialog';
import { MatIconModule } from '@angular/material/icon';
import { MatListModule } from '@angular/material/list';
import { ActivatedRoute, ParamMap, RouterModule } from '@angular/router';
import { ActionBarModule } from '@sdo/web-components/action-bar';
import { AsyncLoaderModule } from '@sdo/web-components/async-loader';
import { ButtonModule, ButtonType } from '@sdo/web-components/button';
import { CardModule } from '@sdo/web-components/card';
import {
  CommonDialogConfig,
  CommonDialogModule,
  SdoCommonDialogService,
  SdoThemePalette,
} from '@sdo/web-components/core';
import { PanelModule } from '@sdo/web-components/expansion-panel';
import { IconModule } from '@sdo/web-components/icon';
import { PageWithActionBarModule } from '@sdo/web-components/page-with-action-bar';

import {
  FieldModule,
  FieldValidationModule,
  FormComponent,
} from '@sdo/web-components/field';
import { TabsModule } from '@sdo/web-components/tabs';
import { TagModule } from '@sdo/web-components/tag';
import { TextEditorModule } from '@sdo/web-components/text-editor';

import { Subscription } from 'rxjs';
import { NgxJsonViewerModule } from 'ngx-json-viewer';

import {
  AuditLogsComponent,
  CommentsDialogComponent,
  StatusLightComponent,
  SubHeaderComponent,
} from 'src/app/core/components/index';

import {
  ActionType,
  AddApproval,
  Approval,
  ApprovalType,
  AuditLogEntry,
  Build,
  CommentDialogData,
  Manifest,
  ReleaseStatus,
  RevokeApproval,
  releaseStatusMap,
} from 'src/app/core/models/index';
import { BuildPullingService } from 'src/app/core/services/index';
import {
  BuildsStore,
  SingleBuildStore,
  UserInfoStore,
} from 'src/app/core/signal-stores/index';
import { downloadPackage } from 'src/app/utils';

import { DateFormatPipe } from 'src/app/pipes/date-format/date-format.pipe';

import { ICON_BASE64_PATTERN } from 'src/app/pages/plugins/constants';

import { ReleaseStatusComponent } from '../release-status/release-status.component';
import { metaDataFormDefinition } from './release-form';

import {
  getDialogConfig,
  revokeArchitectDialogConfig,
  revokeQADialogConfig,
} from 'src/app/pages/plugins/plugin-details/plugin-info/plugin-info-dialog-config';

@Component({
  selector: 'sdo-release-info',
  standalone: true,
  templateUrl: './release-info.component.html',
  styleUrls: ['./release-info.component.scss'],
  imports: [
    CommonModule,
    PanelModule,
    MatListModule,
    IconModule,
    MatDialogModule,
    MatIconModule,
    DateFormatPipe,
    ButtonModule,
    RouterModule,
    TextEditorModule,
    TagModule,
    CommonDialogModule,
    TabsModule,
    PageWithActionBarModule,
    ActionBarModule,
    AsyncLoaderModule,
    SubHeaderComponent,
    StatusLightComponent,
    FieldModule,
    FieldValidationModule,
    CardModule,
    ReleaseStatusComponent,
    NgxJsonViewerModule,
    AuditLogsComponent,
  ],
})
export class ReleaseInfoComponent implements OnDestroy {
  public readonly sbs = inject(SingleBuildStore);
  public readonly bs = inject(BuildsStore);
  public readonly uis = inject(UserInfoStore);

  protected readonly ApprovalType = ApprovalType;
  protected readonly route = inject(ActivatedRoute);
  protected readonly dialogService = inject(SdoCommonDialogService);
  protected readonly buildPullingService = inject(BuildPullingService);

  public readonly ButtonType = ButtonType;
  public readonly SdoThemePalette = SdoThemePalette;
  public build = signal<Partial<Build>>({});
  public buildManifest = signal<Partial<Manifest>>({});
  protected qaApproval: Signal<Approval>;
  protected architectApproval: Signal<Approval>;
  protected auditLogs: Signal<AuditLogEntry[]>;

  protected subscription = new Subscription();

  protected releaseStatusMap = signal(releaseStatusMap);

  @ViewChild('form', { static: true })
  protected formComponent: FormComponent<Partial<Build>>;

  constructor() {
    this.subscription.add(
      this.route.paramMap.subscribe((paramMap: ParamMap) => {
        if (paramMap.get('buildId')) {
          this.fetchBuild(paramMap.get('buildId'));
        }
      }),
    );

    this.qaApproval = computed(() => {
      if (!this.uis.isQA()) {
        return undefined;
      }

      if (
        this.sbs.build()?.approvals &&
        this.sbs.build()?.approvals.length > 0
      ) {
        const approvals = this.sbs
          .build()
          .approvals.filter(
            (approval) =>
              approval.user.email === this.uis.currentLoggedInUser().email &&
              approval.approvalType === ApprovalType.QualityAssurance,
          );

        if (approvals.length > 0) {
          return approvals[0];
        }
      }

      return undefined;
    });

    this.architectApproval = computed(() => {
      if (!this.uis.isDeploymentEngineer()) {
        return undefined;
      }

      if (
        this.sbs.build()?.approvals &&
        this.sbs.build()?.approvals.length > 0
      ) {
        const approvals = this.sbs
          .build()
          .approvals.filter(
            (approval) =>
              approval.user.email === this.uis.currentLoggedInUser().email &&
              approval.approvalType === ApprovalType.Architect,
          );

        if (approvals.length > 0) {
          return approvals[0];
        }
      }

      return undefined;
    });

    this.auditLogs = computed(() => {
      const logs = this.sbs.auditLogs();
      if (logs) {
        return logs;
      }

      return [];
    });

    effect(
      () => {
        if (this.sbs.isWorking()) return;

        const build = this.sbs.build();
        if (build) {
          this.formComponent.dynamicFieldDescriptors = metaDataFormDefinition;

          this.build.set({
            ...build,
          });

          const manifest = JSON.parse(build.manifest);
          manifest.date = this.createDateForDisplay(manifest.date);
          this.buildManifest.set(manifest);
        }
      },
      { allowSignalWrites: true },
    );
  }

  public ngOnDestroy(): void {
    this.subscription.unsubscribe();
    this.buildPullingService.stop();
  }

  protected onDownload() {
    const url = this.sbs.build().packageUrl;
    if (url) {
      downloadPackage(url);
    }
  }

  protected getStatus(key: string) {
    return releaseStatusMap[<ReleaseStatus>key];
  }

  public submit() {
    this.sbs.update(this.buildFormValue);
  }

  public submitForReview() {
    this.sbs.submitBuildForReview(this.build().id);
  }

  public submitForStore() {
    const config: CommonDialogConfig = {
      title: 'Publish to store',
      text: 'You are about to publish a plugin pack to the production store.\n Are you sure you want to proceed?',
      confirmButtonLabel: 'Publish',
      cancelButtonLabel: 'Cancel',
    };

    const confirmationHandler = () => {
      this.sbs.submitBuildForStore(this.build().id);
    };

    this.dialogService.openConfirmationDialog(config, confirmationHandler);
  }

  public get isValid$() {
    return this.formComponent?.isValid$;
  }

  protected get buildFormValue(): Build {
    return <Build>{
      ...this.formComponent.value,
    };
  }

  private fetchBuild(buildId: string) {
    if (buildId) {
      this.buildPullingService.start(buildId, 3000);
    }
  }

  protected getLastModifiedDate() {
    return this.sbs.build()?.modifiedDate
      ? this.sbs.build()?.modifiedDate
      : this.sbs.build()?.createdDate;
  }

  protected archiveBuilds(): void {
    const config: CommonDialogConfig = {
      title: 'Archive Release',
      text: 'Are you sure you want to archive this release?',
      confirmButtonLabel: 'Archive',
      cancelButtonLabel: 'Cancel',
    };

    const confirmationHandler = () => {
      this.bs.archiveManyBuilds([this.sbs.build().id]);
    };

    this.dialogService.openConfirmationDialog(config, confirmationHandler);
  }

  protected hideReleaseFromStore(): void {
    const config: CommonDialogConfig = {
      title: 'Hide release from store',
      text: 'Are you sure, you want to hide this release?',
      confirmButtonLabel: 'Hide',
      cancelButtonLabel: 'Cancel',
    };

    const confirmationHandler = () => {
      this.bs.hideManyBuilds([this.sbs.build().id]);
    };

    this.dialogService.openConfirmationDialog(config, confirmationHandler);
  }

  protected restoreReleaseToStore(): void {
    const config: CommonDialogConfig = {
      title: 'Restore release to store',
      text: 'Are you sure, you want to restore this release?',
      confirmButtonLabel: 'Restore',
      cancelButtonLabel: 'Cancel',
    };

    const confirmationHandler = () => {
      this.bs.restoreManyHiddenBuilds([this.sbs.build().id]);
    };

    this.dialogService.openConfirmationDialog(config, confirmationHandler);
  }

  public getIconOnBase64(pluginIcon: string): string {
    if (pluginIcon?.startsWith(ICON_BASE64_PATTERN)) return pluginIcon;
    return '';
  }

  protected revokeApproval(approvalType: ApprovalType): void {
    const confirmationHandler = () => {
      const revokeApproval: RevokeApproval = {
        id: this.sbs.build().id,
        approvalId:
          approvalType === ApprovalType.Architect
            ? this.architectApproval().id
            : this.qaApproval().id,
      };
      this.sbs.revokeApproval(revokeApproval);
    };

    this.dialogService.openConfirmationDialog(
      approvalType === ApprovalType.QualityAssurance
        ? revokeQADialogConfig
        : revokeArchitectDialogConfig,
      confirmationHandler,
    );
  }

  protected approveOrReject(approvalType: ApprovalType): void {
    this.dialogService
      .openCustomDialog(CommentsDialogComponent, getDialogConfig(approvalType))
      .afterClosed()
      .subscribe((commentDialogData: CommentDialogData) => {
        if (!commentDialogData) return;

        const approval: AddApproval = {
          id: this.sbs.build().id,
          approvalDetail: {
            action:
              commentDialogData.approval.toLowerCase() === 'approve'
                ? ActionType.Accepted
                : ActionType.Rejected,
            approvalType,
            comment: commentDialogData.comment,
          },
        };
        this.sbs.addApproval(approval);
      });
  }

  protected getUserApprovalType() {
    if (this.uis.isQA()) return ApprovalType.QualityAssurance;
    if (this.uis.isDeploymentEngineer()) return ApprovalType.Architect;
    return null;
  }

  private createDateForDisplay(date: string): string {
    const transform = new DateFormatPipe();
    return transform.transform(date);
  }

  protected getApprovalDisabled(type: ApprovalType): any {
    switch (type) {
      case ApprovalType.QualityAssurance:
        return this.sbs
          .build()
          ?.approvals?.some(
            (x) => x.approvalType === ApprovalType.QualityAssurance,
          );
      case ApprovalType.Architect:
        return this.sbs
          .build()
          ?.approvals?.some((x) => x.approvalType === ApprovalType.Architect);
      default:
        return false;
    }
  }
}
