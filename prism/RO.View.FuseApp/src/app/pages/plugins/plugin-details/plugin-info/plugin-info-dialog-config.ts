import {
  CommonDialogConfig,
  SdoDialogConfig,
  SdoThemePalette,
} from '@sdo/web-components/core';
import { acceptCommentDefinition } from 'src/app/core/components/comments-dialog/comments.form';
import { ApprovalType } from 'src/app/core/models/approval.model';
import {
  CommentDialogData,
  CommentDialogSettings,
} from 'src/app/core/models/comments-dialog.model';

const businessApprovalDialogConfig: SdoDialogConfig = {
  panelClass: 'medium',
  disableClose: false,
  hasBackdrop: true,
  data: <CommentDialogSettings>{
    title: 'Business approval',
    submitButtonName: 'Save',
    submitButtonColor: SdoThemePalette.Primary,
    initialData: <CommentDialogData>{ comment: '', approval: '' },
    fieldDescriptors: acceptCommentDefinition,
  },
};

const technicalApprovalDialogConfig: SdoDialogConfig = {
  panelClass: 'medium',
  disableClose: false,
  hasBackdrop: true,
  data: <CommentDialogSettings>{
    title: 'Technical approval',
    submitButtonName: 'Save',
    submitButtonColor: SdoThemePalette.Primary,
    initialData: <CommentDialogData>{ comment: '', approval: '' },
    fieldDescriptors: acceptCommentDefinition,
  },
};

const qualityAssuranceApprovalDialogConfig: SdoDialogConfig = {
  panelClass: 'medium',
  disableClose: false,
  hasBackdrop: true,
  data: <CommentDialogSettings>{
    title: 'Quality Assurance approval',
    submitButtonName: 'Save',
    submitButtonColor: SdoThemePalette.Primary,
    initialData: <CommentDialogData>{ comment: '', approval: '' },
    fieldDescriptors: acceptCommentDefinition,
  },
};

const architectApprovalDialogConfig: SdoDialogConfig = {
  panelClass: 'medium',
  disableClose: false,
  hasBackdrop: true,
  data: <CommentDialogSettings>{
    title: 'Architect approval',
    submitButtonName: 'Save',
    submitButtonColor: SdoThemePalette.Primary,
    initialData: <CommentDialogData>{ comment: '', approval: '' },
    fieldDescriptors: acceptCommentDefinition,
  },
};

export function getDialogConfig(approvalType: ApprovalType) {
  switch (approvalType) {
    case ApprovalType.Business:
      return businessApprovalDialogConfig;
    case ApprovalType.Technical:
      return technicalApprovalDialogConfig;
    case ApprovalType.QualityAssurance:
      return qualityAssuranceApprovalDialogConfig;
    case ApprovalType.Architect:
      return architectApprovalDialogConfig;
  }
}

export const revokeBusinessDialogConfig: CommonDialogConfig = {
  title: 'Revoke Business Approval',
  text: 'Are you sure you want to revoke your approval for this plugin?',

  confirmButtonLabel: 'Revoke',
  cancelButtonLabel: 'Cancel',
};

export const revokeTechnicalDialogConfig: CommonDialogConfig = {
  title: 'Revoke Technical Approval',
  text: 'Are you sure you want to revoke your approval for this plugin?',

  confirmButtonLabel: 'Revoke',
  cancelButtonLabel: 'Cancel',
};

export const revokeQADialogConfig: CommonDialogConfig = {
  title: 'Revoke QA Approval',
  text: 'Are you sure you want to revoke approval for this release?',

  confirmButtonLabel: 'Revoke',
  cancelButtonLabel: 'Cancel',
};

export const revokeArchitectDialogConfig: CommonDialogConfig = {
  title: 'Revoke Architect Approval',
  text: 'Are you sure you want to revoke approval for this release?',

  confirmButtonLabel: 'Revoke',
  cancelButtonLabel: 'Cancel',
};
