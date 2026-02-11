export const READERS = 'fuse:reader';
export const ADMINS = 'fuse:admin';
export const BUSINESS_APPROVERS = 'fuse:business-approvers';
export const TECHNICAL_APPROVERS = 'fuse:technical-approvers';
export const DEPLOYMENT_ENGINEERS = 'fuse:deployment-managers';
export const CONTRIBUTORS = 'fuse:contributors';
export const QUALITY_ASSURANCE = 'fuse:quality-assurance';

/// known role types
enum RoleType {
  Reader = 'fuse:reader',
  Technical = 'fuse:technical-approvers',
  QA = 'fuse:quality-assurance',
  DeploymentManager = 'fuse:deployment-managers',
  Contributors = 'fuse:contributors',
  Business = 'fuse:business-approvers',
  Admin = 'fuse:admin',
}

interface Role {
  id: string;
  roleType: string;
  users: string[];
}

export { Role, RoleType };
