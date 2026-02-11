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
  Plugin,
  PluginStatus,
  pluginStatusMap,
  CommentDialogData,
  AuditLogEntry,
  TeamMember,
} from 'src/app/core/models/index';
import {
  SinglePluginStore,
  UserInfoStore,
  UserPreferenceStore,
} from 'src/app/core/signal-stores/index';
import {
  PluginButtonAccessService,
  PluginPullingService,
} from 'src/app/core/services/index';

import { DateFormatPipe } from 'src/app/pipes/date-format/date-format.pipe';
import {
  StatusLightComponent,
  SubHeaderComponent,
  SupportingFilesComponent,
  AuditLogsComponent,
} from '../../../../core/components';
import {
  defaultPlugin,
  fieldDescriptorsDisable,
  pluginFormDefinition,
} from '../../plugin-form';
import { ApprovalStatusComponent } from '../../../../core/components/approval-status/approval-status.component';
import { TeamMembersComponent } from '../team-members/team-members.component';
import {
  getDialogConfig,
  revokeBusinessDialogConfig,
  revokeTechnicalDialogConfig,
} from './plugin-info-dialog-config';
import { NotificationSubscription } from 'src/app/core/models/notification-subscription.model';

@Component({
  standalone: true,
  selector: 'sdo-plugin-info',
  templateUrl: './plugin-info.component.html',
  styleUrls: ['./plugin-info.component.scss'],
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
    TeamMembersComponent,
    AuditLogsComponent,
  ],
})
export class PluginInfoComponent implements OnInit, OnDestroy {
  public readonly cps = inject(SinglePluginStore);
  public readonly ups = inject(UserPreferenceStore);
  public readonly uis = inject(UserInfoStore);
  public readonly dialogService = inject(SdoCommonDialogService);
  public readonly router = inject(Router);
  public readonly pageDataHandler = inject(PageRouteDataHandler);
  public readonly pluginPullingService = inject(PluginPullingService);
  public readonly pluginButtonAccessService = inject(PluginButtonAccessService);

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

  public isValid$: Observable<boolean>;
  public plugin = signal<Partial<Plugin>>({ ...defaultPlugin });
  public member: TeamMember;

  protected pluginStatus = Object.keys(PluginStatus);
  protected pluginStatusMap = signal(pluginStatusMap);

  @ViewChild('form', { static: true })
  protected formComponent: FormComponent<Partial<Plugin>>;

  constructor() {
    this.loading = this.cps.loading;

    this.isContributor = computed(() => {
      return this.uis.isContributor();
    });

    this.businessApproval = computed(() => {
      if (!this.uis.isBusinessApprover()) return undefined;

      if (
        this.cps.plugin().approvals &&
        this.cps.plugin().approvals.length > 0
      ) {
        const approvals = this.cps
          .plugin()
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

      if (
        this.cps.plugin().approvals &&
        this.cps.plugin().approvals.length > 0
      ) {
        const approvals = this.cps
          .plugin()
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
      if (this.cps.plugin().dloId) {
        const id = this.cps.plugin().dloId;
        if (id !== '') {
          return true;
        }
      }

      return false;
    });

    this.dlmIdUrl = computed(() => {
      if (this.cps.plugin().dloId) {
        const id = this.cps.plugin().dloId;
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

        if (this.cps.deleteSuccess() && !this.cps.plugin()) {
          this.router.navigate(['/']);
        }

        if (this.cps.plugin()) {
          const plugin = this.cps.plugin();
          this.member = plugin.team?.find(
            (m) => m.email === this.uis.currentLoggedInUser().email,
          );
          if (plugin) {
            this.formComponent.dynamicFieldDescriptors =
              plugin?.status === PluginStatus.Accepted
                ? this.disabledForm
                : pluginFormDefinition;

            this.plugin.set({
              ...plugin,
            });
          }
        }
      },
      { allowSignalWrites: true },
    );
  }

  public ngOnInit(): void {
    if (this.formComponent) {
      this.isValid$ = this.formComponent.isValid$;
    }

    this.pluginPullingService.start(this.cps.plugin().id, 3000);
  }

  public ngOnDestroy(): void {
    this.pluginPullingService.stop();
  }

  public Submit() {
    this.cps.update(<Plugin>{
      ...this.formComponent.value,
    });
  }

  protected get disabledForm() {
    return fieldDescriptorsDisable(pluginFormDefinition);
  }

  protected getLastModifiedDate() {
    return this.cps.plugin()?.modifiedDate
      ? this.cps.plugin()?.modifiedDate
      : this.cps.plugin()?.createdDate;
  }

  protected getLastModifiedName() {
    return this.cps.plugin()?.modifiedDate
      ? this.cps.plugin()?.modifiedBy?.displayName
      : this.cps.plugin()?.createdBy?.displayName;
  }

  protected hideActionButtons(type: string): boolean {
    const baseCheck =
      this.cps.plugin()?.status === PluginStatus.New ||
      this.cps.plugin()?.status === PluginStatus.Accepted;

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
      title: 'Delete Plugin',
      text: 'Are you sure you want to delete this plugin?',
      confirmButtonLabel: 'Delete',
      cancelButtonLabel: 'Cancel',
    };

    const confirmationHandler = () => {
      this.cps.delete(this.cps.plugin());
    };

    this.dialogService.openConfirmationDialog(config, confirmationHandler);
  }

  public submitForReview(): void {
    const config: CommonDialogConfig = {
      title: 'Submit for review',
      text: 'Are you sure you want to submit this plugin for review?',
      confirmButtonLabel: 'Submit',
      cancelButtonLabel: 'Cancel',
    };

    const confirmationHandler = () => {
      this.cps.submitForReview(this.cps.plugin());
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
      this.cps.resetStatus(this.cps.plugin());
    };

    this.dialogService.openConfirmationDialog(config, confirmationHandler);
  }

  public revokeBusinessApproval(): void {
    const confirmationHandler = () => {
      const revokeApproval: RevokeApproval = {
        id: this.cps.plugin().id,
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
        id: this.cps.plugin().id,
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
          id: this.cps.plugin().id,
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

  public NotificationSubscriptions(plugin: Plugin): void {
    if (this.member !== null) {
      const subscription: NotificationSubscription = {
        pluginId: plugin.id,
        userId: this.member.email,
        subsciption: !this.member.subscribeToNotification,
      };
      this.cps.subscriptionsTeamMembre(subscription);
    }
  }
}
