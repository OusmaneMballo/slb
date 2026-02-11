import { DateTime } from 'luxon';
import { User } from './user.model';

export interface Approval extends ApprovalDetail {
  id: string;
  date: DateTime;
  user: User;
}

export interface ApprovalDetail {
  approvalType: ApprovalType;
  action: ActionType;
  comment: string;
}

export enum ActionType {
  Accepted = 'Accepted',
  Rejected = 'Rejected',
}

export enum ApprovalType {
  Business = 'Business',
  Technical = 'Technical',
  QualityAssurance = 'QA',
  Architect = 'Architect',
}

export interface IconColor {
  icon: string;
  color: string;
}

export interface RevokeApproval {
  id: string;
  approvalId: string;
}

export interface AddApproval {
  id: string;
  approvalDetail: ApprovalDetail;
}
