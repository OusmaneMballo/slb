import { CommonModule } from '@angular/common';
import {
  Component,
  OnDestroy,
  OnInit,
  Signal,
  ViewChild,
  computed,
  effect,
  inject,
  signal,
} from '@angular/core';
import { Router, RouterModule } from '@angular/router';
import { PanelModule } from '@sdo/web-components/expansion-panel';

import { MatIconModule } from '@angular/material/icon';
import { MatLegacyDialogModule as MatDialogModule } from '@angular/material/legacy-dialog';
import { MatLegacyListModule as MatListModule } from '@angular/material/legacy-list';
import { ActionBarModule } from '@sdo/web-components/action-bar';
import { AsyncLoaderModule } from '@sdo/web-components/async-loader';
import { ButtonModule, ButtonType } from '@sdo/web-components/button';
import {
  CommonDialogConfig,
  CommonDialogModule,
  SdoCommonDialogService,
} from '@sdo/web-components/core';
import {
  FieldModule,
  FieldValidationModule,
  FormComponent,
} from '@sdo/web-components/field';
import { IconModule } from '@sdo/web-components/icon';
import { PageRouteDataHandler } from '@sdo/web-components/layout';
import { MessageModule } from '@sdo/web-components/message';
import { PageWithActionBarModule } from '@sdo/web-components/page-with-action-bar';
import { TabsModule } from '@sdo/web-components/tabs';
import { TagModule } from '@sdo/web-components/tag';
import { TextEditorModule } from '@sdo/web-components/text-editor';
import { Observable } from 'rxjs';
import { CommentsDialogComponent } from 'src/app/core/components/comments-dialog/comments-dialog.component';
import { StatusLightCardComponent } from 'src/app/core/components/status-light-card/status-light-card.component';
import {
  ActionType,
  AddApproval,
  Approval,
  ApprovalType,
  RevokeApproval,
  PluginStatus,
  pluginStatusMap,
  CommentDialogData,
  AuditLogEntry,
  PluginPack,
} from 'src/app/core/models/index';
import {
  SinglePackStore,
  UserInfoStore,
  UserPreferenceStore,
} from 'src/app/core/signal-stores/index';
import {
  PluginPackPullingService,
  PluginButtonAccessService,
} from 'src/app/core/services';

import { DateFormatPipe } from 'src/app/pipes/date-format/date-format.pipe';
import {
  StatusLightComponent,
  SubHeaderComponent,
  SupportingFilesComponent,
  AuditLogsComponent,
} from '../../../../core/components';
import { ApprovalStatusComponent } from 'src/app/core/components/approval-status/approval-status.component';
import {
  getDialogConfig,
  revokeBusinessDialogConfig,
  revokeTechnicalDialogConfig,
} from 'src/app/pages/plugins/plugin-details/plugin-info/plugin-info-dialog-config';
import { fieldDescriptorsDisable } from 'src/app/pages/plugin-packs/plugin-pack-form';

import {
  defaultPluginPack,
  pluginPackFormDefinition,
} from '../../plugin-pack-form';

@Component({
  standalone: true,
  selector: 'sdo-plugin-pack-info',
  templateUrl: './plugin-pack-info.component.html',
  styleUrls: ['./plugin-pack-info.component.scss'],
  providers: [SdoCommonDialogService],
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
    MessageModule,
    SupportingFilesComponent,
    StatusLightCardComponent,
    FieldModule,
    FieldValidationModule,
    ApprovalStatusComponent,
    AuditLogsComponent,
  ],
})
export class PluginPackInfoComponent implements OnInit, OnDestroy {
  public readonly cps = inject(SinglePackStore);
  public readonly ups = inject(UserPreferenceStore);
  public readonly uis = inject(UserInfoStore);
  public readonly dialogService = inject(SdoCommonDialogService);
  public readonly router = inject(Router);
  public readonly pageDataHandler = inject(PageRouteDataHandler);
  public readonly pluginButtonAccessService = inject(PluginButtonAccessService);
  public readonly pluginPackPullingService = inject(PluginPackPullingService);

  public readonly ButtonType = ButtonType;
  public readonly ActionType = ActionType;
  public readonly ApprovalType = ApprovalType;

  protected loading: Signal<boolean>;
  protected businessApproval: Signal<Approval>;
  protected technicalApproval: Signal<Approval>;
  protected isContributor: Signal<boolean>;
  protected dlmIdVisible: Signal<boolean>;
  protected dlmIdUrl: Signal<String>;
  protected auditLogs: Signal<AuditLogEntry[]>;
  protected pluginsPackCollection: string[] = [];

  public isValid$: Observable<boolean>;
  public pack = signal<Partial<PluginPack>>({ ...defaultPluginPack });

  protected pluginStatus = Object.keys(PluginStatus);
  protected pluginStatusMap = signal(pluginStatusMap);

  @ViewChild('form', { static: true })
  protected formComponent: FormComponent<Partial<PluginPack>>;

  constructor() {
    this.loading = this.cps.loading;
    this.isContributor = computed(() => {
      return this.uis.isContributor();
    });

    this.businessApproval = computed(() => {
      if (!this.uis.isBusinessApprover()) return undefined;

      if (this.cps.pack().approvals && this.cps.pack().approvals.length > 0) {
        const approvals = this.cps
          .pack()
          .approvals.filter(
            (approval) =>
              approval.user.email === this.uis.currentLoggedInUser().email &&
              approval.approvalType === ApprovalType.Business,
          );

        if (approvals.length > 0) {
          return approvals[0];
        }
      }

      return undefined;
    });

    this.technicalApproval = computed(() => {
      if (!this.uis.isTechnicalApprover()) return undefined;

      if (this.cps.pack().approvals && this.cps.pack().approvals.length > 0) {
        const approvals = this.cps
          .pack()
          .approvals.filter(
            (approval) =>
              approval.user.email === this.uis.currentLoggedInUser().email &&
              approval.approvalType === ApprovalType.Technical,
          );

        if (approvals.length > 0) {
          return approvals[0];
        }
      }

      return undefined;
    });

    this.dlmIdVisible = computed(() => {
      if (this.cps.pack().dloId) {
        const id = this.cps.pack().dloId;
        if (id !== '') {
          return true;
        }
      }

      return false;
    });

    this.dlmIdUrl = computed(() => {
      if (this.cps.pack().dloId) {
        const id = this.cps.pack().dloId;
        if (id !== '') {
          return `https://dpm.slb.com/details/${id}`;
        }
      }

      return '';
    });

    this.auditLogs = computed(() => {
      const logs = this.cps.auditLogs();
      if (logs) {
        return logs;
      }

      return [];
    });

    effect(
      () => {
        if (this.cps.isWorking()) return;

        if (this.cps.deleteSuccess() && !this.cps.pack()) {
          this.router.navigate(['/plugin-packs']);
        }

        if (this.cps.pack()) {
          const pack = this.cps.pack();
          if (pack) {
            this.formComponent.dynamicFieldDescriptors =
              pack?.status === PluginStatus.Accepted
                ? this.disabledForm
                : pluginPackFormDefinition;
            this.pluginsPackCollection = pack.plugins;
            this.pack.set({
              ...pack,
            });
          }
        }
      },
      { allowSignalWrites: true },
    );
  }

  public ngOnInit(): void {
    this.pluginPackPullingService.start(this.cps.pack().id, 3000);
    if (this.formComponent) {
      this.isValid$ = this.formComponent.isValid$;
    }
  }

  public ngOnDestroy(): void {
    this.pluginPackPullingService.stop();
  }

  public Submit() {
    this.cps.update(<PluginPack>{
      ...this.formComponent.value,
    });
  }

  protected get disabledForm() {
    return fieldDescriptorsDisable(pluginPackFormDefinition);
  }

  protected getLastModifiedDate() {
    return this.cps.pack()?.modifiedDate
      ? this.cps.pack()?.modifiedDate
      : this.cps.pack()?.createdDate;
  }

  protected getLastModifiedName() {
    return this.cps.pack()?.modifiedDate
      ? this.cps.pack()?.modifiedBy?.displayName
      : this.cps.pack()?.createdBy?.displayName;
  }

  protected hideActionButtons(type: string): boolean {
    const baseCheck =
      this.cps.pack()?.status === PluginStatus.New ||
      this.cps.pack()?.status === PluginStatus.Accepted;

    switch (type) {
      case 'business':
        return (
          baseCheck ||
          !this.uis.isBusinessApprover() ||
          this.businessApproval() !== undefined
        );
      case 'technical':
        return (
          baseCheck ||
          !this.uis.isTechnicalApprover() ||
          this.technicalApproval() !== undefined
        );
      default:
        return true;
    }
  }

  public deletePlugin(): void {
    const config: CommonDialogConfig = {
      title: 'Delete Plugin Pack',
      text: 'Are you sure you want to delete this plugin pack?',
      confirmButtonLabel: 'Delete',
      cancelButtonLabel: 'Cancel',
    };

    const confirmationHandler = () => {
      this.cps.delete(this.cps.pack());
    };

    this.dialogService.openConfirmationDialog(config, confirmationHandler);
  }

  public submitForReview(): void {
    const config: CommonDialogConfig = {
      title: 'Submit for review',
      text: 'Are you sure you want to submit this pack for review?',
      confirmButtonLabel: 'Submit',
      cancelButtonLabel: 'Cancel',
    };

    const confirmationHandler = () => {
      this.cps.submitForReview(this.cps.pack());
    };

    this.dialogService.openConfirmationDialog(config, confirmationHandler);
  }

  public resetStatus(): void {
    const config: CommonDialogConfig = {
      title: 'Revoke submission',
      text: 'Are you sure you want to revoke the submission?',
      confirmButtonLabel: 'Revoke',
      cancelButtonLabel: 'Cancel',
    };

    const confirmationHandler = () => {
      this.cps.resetStatus(this.cps.pack());
    };

    this.dialogService.openConfirmationDialog(config, confirmationHandler);
  }

  public revokeBusinessApproval(): void {
    const confirmationHandler = () => {
      const revokeApproval: RevokeApproval = {
        id: this.cps.pack().id,
        approvalId: this.businessApproval().id,
      };
      this.cps.revokeApproval(revokeApproval);
    };

    this.dialogService.openConfirmationDialog(
      revokeBusinessDialogConfig,
      confirmationHandler,
    );
  }

  public revokeTechnicalApproval(): void {
    const confirmationHandler = () => {
      const revokeApproval: RevokeApproval = {
        id: this.cps.pack().id,
        approvalId: this.technicalApproval().id,
      };
      this.cps.revokeApproval(revokeApproval);
    };

    this.dialogService.openConfirmationDialog(
      revokeTechnicalDialogConfig,
      confirmationHandler,
    );
  }

  public approveOrReject(approvalType: ApprovalType): void {
    this.dialogService
      .openCustomDialog(CommentsDialogComponent, getDialogConfig(approvalType))
      .afterClosed()
      .subscribe((commentDialogData: CommentDialogData) => {
        if (!commentDialogData) return;

        const approval: AddApproval = {
          id: this.cps.pack().id,
          approvalDetail: {
            action:
              commentDialogData.approval.toLowerCase() === 'approve'
                ? ActionType.Accepted
                : ActionType.Rejected,
            approvalType,
            comment: commentDialogData.comment,
          },
        };
        this.cps.addApproval(approval);
      });
  }
}
