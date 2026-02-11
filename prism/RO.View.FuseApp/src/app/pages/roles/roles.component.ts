import { CommonModule } from '@angular/common';
import {
  Component,
  computed,
  inject,
  Signal,
  ViewEncapsulation,
} from '@angular/core';
import { RouterModule } from '@angular/router';

import { ActionBarModule } from '@sdo/web-components/action-bar';
import { ButtonModule } from '@sdo/web-components/button';
import { IconModule } from '@sdo/web-components/icon';
import { PageWithActionBarModule } from '@sdo/web-components/page-with-action-bar';

import { CdkTableModule } from '@angular/cdk/table';
import {
  MatLegacyTableDataSource as MatTableDataSource,
  MatLegacyTableModule as MatTableModule,
} from '@angular/material/legacy-table';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import {
  CommonDialogConfig,
  SdoCommonDialogService,
} from '@sdo/web-components/core';
import { FieldModule } from '@sdo/web-components/field';
import { ProgressBarModule } from '@sdo/web-components/progress-bar';

import { SearchComponent, UserDialogComponent } from 'src/app/core/components';
import { AppTitleDirective } from 'src/app/core/directives/portal.directive';
import { RoleType, User, AddUserDialogSettings } from 'src/app/core/models';
import { UserInfoStore, UserPreferenceStore } from 'src/app/core/signal-stores';
import { Toggle } from 'src/app/core/signal-stores/user-info/user-info.store';
import {
  getAllRoleLabels,
  getRoleFromLabel,
  getRoleLabel,
} from 'src/app/utils';

@Component({
  standalone: true,
  selector: 'sdo-roles',
  templateUrl: './roles.component.html',
  styleUrls: ['./roles.component.scss'],
  encapsulation: ViewEncapsulation.Emulated,
  imports: [
    ActionBarModule,
    AppTitleDirective,
    ButtonModule,
    IconModule,
    CommonModule,
    PageWithActionBarModule,
    RouterModule,
    MatProgressSpinnerModule,
    ProgressBarModule,
    MatTableModule,
    CdkTableModule,
    SearchComponent,
    FieldModule,
  ],
})
export class RolesComponent {
  public readonly us = inject(UserInfoStore);
  public readonly ups = inject(UserPreferenceStore);
  public readonly dialogService = inject(SdoCommonDialogService);
  protected columnsToDisplay: Array<string> = [
    'name',
    'email',
    'role',
    'edit',
    'remove',
  ];
  protected tableDataSource: Signal<MatTableDataSource<User>>;

  protected getRoleLabels() {
    return ['All', ...getAllRoleLabels()];
  }

  protected toggleRole(value: string) {
    if (value === 'All') {
      this.us.setToggleType(Toggle.All);
      return;
    }

    this.us.setToggleType(getRoleFromLabel(value));
  }

  protected getToggleValue() {
    if (this.us.filter.toggleType() === Toggle.All) {
      return 'All';
    }

    return getRoleLabel(<RoleType>this.us.filter.toggleType());
  }

  constructor() {
    this.us.getUsers();
    this.tableDataSource = computed(() => {
      const users = this.us.filteredUsers();
      return new MatTableDataSource<User>(users);
    });
  }

  public onSearchChange = (searchString: string) =>
    this.us.setSearchString(searchString);

  protected addUser(): void {
    this.dialogService
      .openCustomDialog(UserDialogComponent, {
        panelClass: 'medium',
        disableClose: false,
        hasBackdrop: true,
        data: <AddUserDialogSettings>{
          title: 'Add User',
          editMode: false,
        },
      })
      .afterClosed()
      .subscribe((addMemberData: any) => {
        if (!addMemberData) return;

        this.us.addUser({
          email: addMemberData.email,
          givenName: addMemberData.givenName,
          surname: addMemberData.surname,
          displayName: addMemberData.displayName,
          roles: addMemberData.roles,
        });
      });
  }

  protected editUser(user: User): void {
    this.dialogService
      .openCustomDialog(UserDialogComponent, {
        panelClass: 'medium',
        disableClose: false,
        hasBackdrop: true,
        data: <AddUserDialogSettings>{
          title: 'Update User',
          editMode: true,
          initialData: {
            user,
            selectedRoles: user.roles.map((x) => getRoleLabel(x)),
          },
        },
      })
      .afterClosed()
      .subscribe((addMemberData: any) => {
        if (!addMemberData) return;

        this.us.updateUser({
          email: addMemberData.email,
          givenName: addMemberData.givenName,
          surname: addMemberData.surname,
          displayName: addMemberData.displayName,
          roles: addMemberData.roles,
        });
      });
  }

  protected removeUser(user: User): void {
    const config: CommonDialogConfig = {
      title: 'Remove Member',
      text: `Are you sure you want to remove ${user.displayName}?`,
    };
    const confirmationHandler = () => {
      this.us.removeUser(user.email);
    };

    this.dialogService.openConfirmationDialog(config, confirmationHandler);
  }

  public getRoleText(role: RoleType[]): string {
    return role ? role.map((r) => getRoleLabel(r)).join(', ') : '';
  }

  private getVisibleRoles(): string[] {
    const tobeRemoved = getRoleLabel(RoleType.Admin);
    const roles = getAllRoleLabels().filter((ele, ind) => ele !== tobeRemoved);

    return roles;
  }
}
