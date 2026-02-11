import { RoleType } from '../core/models';

export function getRoleLabel(role: RoleType): string {
  switch (role) {
    case RoleType.Admin:
      return 'Admin';
    case RoleType.Contributors:
      return 'Contributors';
    case RoleType.Reader:
      return 'Readers';
    case RoleType.Business:
      return 'Business Approver';
    case RoleType.Technical:
      return 'Technical Approver';
    case RoleType.QA:
      return 'QA Approver';
    case RoleType.DeploymentManager:
      return 'Deployment Manager';

    default:
      return 'Readers';
  }
}

export function getRoleFromLabel(label: string): RoleType {
  switch (label) {
    case 'Admin':
      return RoleType.Admin;
    case 'Contributors':
      return RoleType.Contributors;
    case 'Readers':
      return RoleType.Reader;
    case 'Business Approver':
      return RoleType.Business;
    case 'Technical Approver':
      return RoleType.Technical;
    case 'QA Approver':
      return RoleType.QA;
    case 'Deployment Manager':
      return RoleType.DeploymentManager;

    default:
      return RoleType.Reader;
  }
}

export function getAllRoleLabels(): string[] {
  return [
    'Admin',
    'Business Approver',
    'Contributors',
    'Deployment Manager',
    'QA Approver',
    'Readers',
    'Technical Approver',
  ];
}

export function getAllRoleTypes(): RoleType[] {
  return [
    RoleType.Admin,
    RoleType.Business,
    RoleType.Contributors,
    RoleType.DeploymentManager,
    RoleType.QA,
    RoleType.Reader,
    RoleType.Technical,
  ];
}
