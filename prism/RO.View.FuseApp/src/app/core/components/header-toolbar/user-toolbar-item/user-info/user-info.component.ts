import { CommonModule } from '@angular/common';
import { Component, Signal, inject } from '@angular/core';
import { MatIconModule } from '@angular/material/icon';
import { MatLegacyButtonModule as MatButtonModule } from '@angular/material/legacy-button';
import { DashboardDrawerModule } from '@sdo/web-components/layout';
import { User } from 'src/app/core/models/user.model';

import { RouterModule } from '@angular/router';
import { ButtonModule } from '@sdo/web-components/button';

import { AvatarComponent } from 'src/app/core/components/avatar/avatar.component';
import { UserInfoStore } from 'src/app/core/signal-stores/user-info/user-info.store';
import { SelectRoleComponent } from '../select-role/select-role.component';
import { SelectThemeComponent } from '../select-theme/select-theme.component';
import { AuthStore } from 'src/app/core/signal-stores/auth/auth.store';

import { RoleType, RequestAccess } from 'src/app/core/models';
import { SdoCommonDialogService } from '@sdo/web-components/core';
import { RequestRoleComponent } from '../../../request-role/request-role.component';

@Component({
  standalone: true,
  selector: 'sdo-user-info',
  templateUrl: './user-info.component.html',
  styleUrls: ['./user-info.component.scss'],
  imports: [
    CommonModule,
    DashboardDrawerModule,
    MatButtonModule,
    MatIconModule,
    AvatarComponent,
    SelectThemeComponent,
    ButtonModule,
    RouterModule,
    SelectRoleComponent,
  ],
})
export class UserInfoComponent {
  public readonly uis = inject(UserInfoStore);
  public readonly userAuthStore = inject(AuthStore);
  public readonly dialogService = inject(SdoCommonDialogService);

  protected currentUser: Signal<User>;

  constructor() {
    this.currentUser = this.uis.currentLoggedInUser;
  }

  public logout() {
    this.currentUser = null;
    this.uis.currentUser = null;

    this.userAuthStore.getLogout();
  }

  public isNotOnlyReader(): boolean {
    const role = this.currentUser().roles?.filter((r) => r !== RoleType.Reader);
    return role === null || role?.length === 0;
  }

  public requestAccess() {
    this.dialogService
      .openCustomDialog(RequestRoleComponent, {
        panelClass: 'medium',
        disableClose: false,
        hasBackdrop: true,
        data: <any>{
          title: 'Request Access',
          userRoles: this.uis.currentUser().roles,
        },
      })
      .afterClosed()
      .subscribe((selectedRoles: any) => {
        if (!selectedRoles) return;
        const requestAccess: RequestAccess = { roles: selectedRoles };
        this.uis.requestAccess(requestAccess);
      });
  }
}
