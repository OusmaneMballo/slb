import { RoleType } from './role.model';

export interface UserInfo {
  email: string;
  fullName: string;
  firstName: string;
  lastName?: string;
}

export interface UserInfoResponse {
  userEmail: string;
  userName: string;
}

export class User {
  public displayName: string;
  public surname: string;
  public givenName: string;
  public email: string;
  public id?: string;
  public roles?: RoleType[];
  constructor(userInfo?: UserInfo) {
    if (userInfo) {
      this.displayName = userInfo.fullName;
      this.surname = userInfo.lastName;
      this.givenName = userInfo.firstName;
      this.email = userInfo.email;
      this.id = userInfo.email;
      this.roles = [RoleType.Contributors];
    } else {
      this.displayName = 'Test User';
      this.surname = 'User';
      this.givenName = 'Test';
      this.email = 'test@gmail.com';
      this.id = 'test123';
      this.roles = [RoleType.Contributors];
    }
  }
}

export interface DelfiUser {
  email: string;
  firstName: string;
  lastName: string;
  userId: string;
  displayLabel?: string;
}

export interface TeamMember extends User {
  customDesignation?: string;
  subscribeToNotification?: boolean;
}
