import { CommonModule } from '@angular/common';
import {
  Component,
  Signal,
  computed,
  effect,
  inject,
  signal,
} from '@angular/core';
import { PipesModule } from '@sdo/web-components/pipes';
import { StatusLightCardComponent } from 'src/app/core/components/status-light-card/status-light-card.component';
import { LightStatus } from 'src/app/core/components/status-light/status-light.component';
import { ActionType, Approval, ApprovalType } from 'src/app/core/models';
import {
  ReleaseStatus,
  releaseStatusMap,
} from 'src/app/core/models/status.model';
import { SingleBuildStore } from 'src/app/core/signal-stores/build/single-build.store';
import { DateFormatPipe } from 'src/app/pipes/date-format/date-format.pipe';

@Component({
  selector: 'sdo-release-status',
  standalone: true,
  imports: [
    CommonModule,
    StatusLightCardComponent,
    DateFormatPipe,
    PipesModule,
  ],
  templateUrl: './release-status.component.html',
  styleUrls: ['./release-status.component.scss'],
})
export class ReleaseStatusComponent {
  protected readonly sbs = inject(SingleBuildStore);

  protected Status = ReleaseStatus;
  protected releaseStatusMap = signal(releaseStatusMap);
  protected approval: Signal<void>;
  protected qualityAssuranceApproval: Approval = undefined;
  protected architectApproval: Approval = undefined;

  // Refactoring the getStatus method by breaking down into smaller functions for clarity and maintainability.

  protected getStatus(status: string) {
    switch (status) {
      case 'draft':
        return this.getDraftStatus();
      case 'qa':
        return this.getQAStatus();
      case 'architect':
        return this.getArchitectStatus();
      case 'store':
        return this.getStoreStatus();
      default:
        return { title: 'Unknown Status', status: LightStatus.New };
    }
  }

  private getDraftStatus() {
    const { releaseStatus } = this.sbs.build();
    if (releaseStatus === ReleaseStatus.New) {
      return releaseStatusMap[ReleaseStatus.New];
    } else {
      return {
        title: 'Submitted for Review',
        status: LightStatus.Approved,
      };
    }
  }

  private getQAStatus() {
    const build = this.sbs.build();
    if (!build.submittedForReviewBy) {
      return {
        title: 'QA Validation',
        status: LightStatus.New,
      };
    }

    if (!this.qualityAssuranceApproval) {
      return releaseStatusMap[ReleaseStatus.PendingQaValidation];
    }

    if (this.qualityAssuranceApproval.action === ActionType.Rejected) {
      return releaseStatusMap[ReleaseStatus.QaValidationFailed];
    } else {
      return releaseStatusMap[ReleaseStatus.QaValidationPassed];
    }
  }

  private getArchitectStatus() {
    const build = this.sbs.build();
    if (!build.submittedForReviewBy) {
      return {
        title: 'Architect Validation',
        status: LightStatus.New,
      };
    }

    if (!this.architectApproval) {
      return releaseStatusMap[ReleaseStatus.PendingArchitectValidation];
    }

    if (this.architectApproval.action === ActionType.Rejected) {
      return releaseStatusMap[ReleaseStatus.ArchitectValidationFailed];
    } else {
      return releaseStatusMap[ReleaseStatus.ArchitectValidationPassed];
    }
  }

  private getStoreStatus() {
    const { releaseStatus } = this.sbs.build();
    if (releaseStatus === ReleaseStatus.PendingRelease) {
      return releaseStatusMap[ReleaseStatus.PendingRelease];
    } else if (releaseStatus === ReleaseStatus.AvailableInStore) {
      return releaseStatusMap[ReleaseStatus.AvailableInStore];
    } else {
      return {
        title: 'Available in store',
        status: LightStatus.New,
      };
    }
  }
  constructor() {
    this.approval = computed(() => {
      this.updateApprovals();
    });
    effect(
      () => {
        if (this.sbs.isWorking()) return;
        this.updateApprovals();
      },
      { allowSignalWrites: true },
    );
  }

  protected updateApprovals() {
    if (this.sbs.build()) {
      const approvals = this.sbs.build().approvals || [];

      if (approvals.length > 0) {
        this.qualityAssuranceApproval = approvals.find(
          (approval) => approval.approvalType === ApprovalType.QualityAssurance,
        );
        this.architectApproval = approvals.find(
          (approval) => approval.approvalType === ApprovalType.Architect,
        );
      } else {
        this.qualityAssuranceApproval = undefined;
        this.architectApproval = undefined;
      }
    }
  }
}
