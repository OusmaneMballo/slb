import { LightStatus } from '../components/status-light/status-light.component';

export enum PluginStatus {
  New = 'New',
  ReadyForReview = 'ReadyForReview',
  SubmittedForReview = 'SubmittedForReview',
  PendingBusinessReview = 'PendingBusinessReview',
  AcceptedBusinessReview = 'AcceptedBusinessReview',
  RejectedBusinessReview = 'RejectedBusinessReview',
  PendingTechnicalReview = 'PendingTechnicalReview',
  AcceptedTechnicalReview = 'AcceptedTechnicalReview',
  RejectedTechnicalReview = 'RejectedTechnicalReview',
  Accepted = 'Accepted',
  Rejected = 'Rejected',
}

export interface StatusLight {
  title: string;
  status: LightStatus;
}

export const pluginStatusMap: { [key in PluginStatus]: StatusLight } = {
  [PluginStatus.New]: {
    title: 'Draft',
    status: LightStatus.New,
  },
  [PluginStatus.ReadyForReview]: {
    title: 'Pending Review',
    status: LightStatus.Pending,
  },
  [PluginStatus.SubmittedForReview]: {
    title: 'Submitted for Review',
    status: LightStatus.Approved,
  },
  [PluginStatus.PendingBusinessReview]: {
    title: 'Business Review',
    status: LightStatus.Pending,
  },
  [PluginStatus.AcceptedBusinessReview]: {
    title: 'Business Review',
    status: LightStatus.Approved,
  },
  [PluginStatus.RejectedBusinessReview]: {
    title: 'Business Review',
    status: LightStatus.Rejected,
  },
  [PluginStatus.PendingTechnicalReview]: {
    title: 'Technical Review',
    status: LightStatus.Pending,
  },
  [PluginStatus.AcceptedTechnicalReview]: {
    title: 'Technical Review',
    status: LightStatus.Approved,
  },
  [PluginStatus.RejectedTechnicalReview]: {
    title: 'Technical Review',
    status: LightStatus.Rejected,
  },
  [PluginStatus.Accepted]: {
    title: 'Accepted',
    status: LightStatus.Approved,
  },
  [PluginStatus.Rejected]: {
    title: 'Rejected',
    status: LightStatus.Rejected,
  },
};

export enum ReleaseStatus {
  New = 'New',
  PendingQaValidation = 'Pending QA Validation',
  QaValidationFailed = 'QA Validation Failed',
  QaValidationPassed = 'QA Validation Passed',
  PendingArchitectValidation = 'Pending Architect Validation',
  ArchitectValidationFailed = 'Architect Validation Failed',
  ArchitectValidationPassed = 'Architect Validation Passed',
  PendingRelease = 'Pending Release',
  AvailableInStore = 'Available in store',
  HiddenFromStore = 'Hidden from store',
}

export const releaseStatusMap: { [value in ReleaseStatus]: StatusLight } = {
  [ReleaseStatus.New]: {
    title: 'New',
    status: LightStatus.New,
  },
  [ReleaseStatus.PendingQaValidation]: {
    title: 'QA Validation',
    status: LightStatus.Pending,
  },
  [ReleaseStatus.QaValidationPassed]: {
    title: 'QA Validation',
    status: LightStatus.Approved,
  },
  [ReleaseStatus.QaValidationFailed]: {
    title: 'QA Validation',
    status: LightStatus.Rejected,
  },
  [ReleaseStatus.PendingArchitectValidation]: {
    title: 'Architect Validation',
    status: LightStatus.Pending,
  },
  [ReleaseStatus.ArchitectValidationPassed]: {
    title: 'Architect Validation',
    status: LightStatus.Approved,
  },
  [ReleaseStatus.ArchitectValidationFailed]: {
    title: 'Architect Validation',
    status: LightStatus.Rejected,
  },
  [ReleaseStatus.PendingRelease]: {
    title: 'Ready for Production',
    status: LightStatus.Ready,
  },
  [ReleaseStatus.AvailableInStore]: {
    title: 'Available in store',
    status: LightStatus.Approved,
  },
  [ReleaseStatus.HiddenFromStore]: {
    title: 'Hidden from store',
    status: LightStatus.Hidden,
  },
};

export enum BuildStatus {
  New = 'New',
  Release = 'ReleaseCandidate',
  Archived = 'Archived',
  Production = 'Production',
}
