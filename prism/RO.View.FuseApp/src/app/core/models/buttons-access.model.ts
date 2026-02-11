export interface PluginInfo {
  pluginStatus: boolean;
  currentGroup: string;
  pluginButton: string;
  approvalType: string[];
}
export interface ButtonAccess {
  hide: boolean;
  desable: boolean;
}
export enum PluginButtons {
  Save = 'Save',
  Delete = 'Delete',
  SubmitForReview = 'Submit for review',
  RevokeSubmission = 'Revoke submission',
  BusinessApproval = 'Business approval',
  TechnicalApproval = 'Technical approval',
  RevokeBusinessApproval = 'Revoke business approval',
  RevokeTechnicalApproval = 'Revoke technical approval',
}
