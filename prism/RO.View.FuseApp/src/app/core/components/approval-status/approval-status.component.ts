import { CommonModule } from '@angular/common';
import {
  ChangeDetectorRef,
  Component,
  Input,
  OnChanges,
  signal,
  SimpleChanges,
} from '@angular/core';
import { SdoThemePalette } from '@sdo/web-components/core';
import { IconModule } from '@sdo/web-components/icon';
import { PipesModule } from '@sdo/web-components/pipes';
import { StatusLightCardComponent } from 'src/app/core/components/status-light-card/status-light-card.component';
import { LightStatus } from 'src/app/core/components/status-light/status-light.component';
import {
  ActionType,
  Approval,
  ApprovalType,
  Plugin,
  PluginStatus,
  StatusLight,
  pluginStatusMap,
} from 'src/app/core/models/index';
import { PluginPack } from 'src/app/core/models/plugin-pack.model';
import { DateFormatPipe } from 'src/app/pipes/date-format/date-format.pipe';

@Component({
  selector: 'sdo-approval-status',
  standalone: true,
  imports: [
    CommonModule,
    StatusLightCardComponent,
    DateFormatPipe,
    IconModule,
    PipesModule,
  ],
  templateUrl: './approval-status.component.html',
  styleUrls: ['./approval-status.component.scss'],
})
export class ApprovalStatusComponent implements OnChanges {
  public businessApprovals: Approval[] = [];
  public technicalApprovals: Approval[] = [];

  protected SdoThemePalette = SdoThemePalette;
  protected Action = ActionType;
  protected Status = PluginStatus;
  protected pluginStatus = Object.keys(PluginStatus);
  protected pluginStatusMap = signal(pluginStatusMap);

  @Input() public entity: Plugin | PluginPack;

  constructor(private changeDetectorRef: ChangeDetectorRef) {
    this.updateApprovals(this.entity);
  }

  public ngOnChanges(changes: SimpleChanges): void {
    if (changes.entity) {
      this.updateApprovals(changes.entity.currentValue);
      this.changeDetectorRef.detectChanges();
    }
  }
  public getStatus(status: string) {
    switch (status) {
      case 'draft':
        return this.getDraftStatus(this.entity);
      case 'business':
        return this.getBusinessOrTechnicalStatus(
          this.entity,
          this.businessApprovals,
          'Business',
        );
      case 'technical':
        return this.getBusinessOrTechnicalStatus(
          this.entity,
          this.technicalApprovals,
          'Technical',
        );
      case 'state':
        return this.getStateStatus(this.entity);
      default:
        return { title: 'Unknown', status: LightStatus.Pending };
    }
  }

  private getDraftStatus(plugin): StatusLight {
    return plugin.status === PluginStatus.New
      ? pluginStatusMap[PluginStatus.New]
      : pluginStatusMap[PluginStatus.SubmittedForReview];
  }

  private getBusinessOrTechnicalStatus(
    plugin,
    approvals,
    type: 'Business' | 'Technical',
  ): StatusLight {
    if (!plugin.submittedBy) {
      return { title: `${type} Review`, status: LightStatus.New };
    }

    if (approvals.length < 1) {
      return pluginStatusMap[
        type === 'Business'
          ? PluginStatus.PendingBusinessReview
          : PluginStatus.PendingTechnicalReview
      ];
    }

    if (this.hasRejected(approvals)) {
      return pluginStatusMap[
        type === 'Business'
          ? PluginStatus.RejectedBusinessReview
          : PluginStatus.RejectedTechnicalReview
      ];
    }

    return pluginStatusMap[
      type === 'Business'
        ? PluginStatus.AcceptedBusinessReview
        : PluginStatus.AcceptedTechnicalReview
    ];
  }

  private getStateStatus(plugin): StatusLight {
    if (plugin.status === PluginStatus.Accepted) {
      return pluginStatusMap[PluginStatus.Accepted];
    } else if (plugin.status === PluginStatus.Rejected) {
      return pluginStatusMap[PluginStatus.Rejected];
    }

    return { title: 'Pending Reviews', status: LightStatus.Pending };
  }

  private hasRejected(approvals): boolean {
    return approvals.some(
      (approval) => approval.action === ActionType.Rejected,
    );
  }

  public updateApprovals(entity: Plugin | PluginPack) {
    if (entity !== undefined) {
      const approvals = entity.approvals || [];

      if (approvals.length > 0) {
        this.businessApprovals = approvals.filter(
          (approval) => approval.approvalType === ApprovalType.Business,
        );
        this.technicalApprovals = approvals.filter(
          (approval) => approval.approvalType === ApprovalType.Technical,
        );
      } else {
        this.businessApprovals = [];
        this.technicalApprovals = [];
      }
    }
  }
}
