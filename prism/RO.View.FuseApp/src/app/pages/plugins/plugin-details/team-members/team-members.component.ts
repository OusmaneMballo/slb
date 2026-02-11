import { CdkTableModule } from '@angular/cdk/table';
import { CommonModule } from '@angular/common';
import { Component, computed, inject, Signal } from '@angular/core';
import { MatLegacyDialogModule } from '@angular/material/legacy-dialog';
import {
  MatLegacyTableDataSource as MatTableDataSource,
  MatLegacyTableModule as MatTableModule,
} from '@angular/material/legacy-table';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { ButtonModule } from '@sdo/web-components/button';
import {
  CommonDialogConfig,
  CommonDialogModule,
  SdoCommonDialogService,
} from '@sdo/web-components/core';
import { IconModule } from '@sdo/web-components/icon';
import { ProgressBarModule } from '@sdo/web-components/progress-bar';
import { AddMemberComponent } from 'src/app/core/components/add-member/add-member.component';
import { TeamMember, User } from 'src/app/core/models';
import { AddUserDialogSettings } from 'src/app/core/models/add-user-dialog.model';
import {
  SinglePluginStore,
  UserInfoStore,
  UserPreferenceStore,
} from 'src/app/core/signal-stores';

@Component({
  selector: 'sdo-team-members',
  standalone: true,
  imports: [
    CommonModule,
    IconModule,
    MatProgressSpinnerModule,
    ProgressBarModule,
    ButtonModule,
    MatTableModule,
    CdkTableModule,
    MatLegacyDialogModule,
    CommonDialogModule,
  ],
  templateUrl: './team-members.component.html',
  styleUrls: ['./team-members.component.scss'],
})
export class TeamMembersComponent {
  public readonly ups = inject(UserPreferenceStore);
  public readonly sps = inject(SinglePluginStore);
  public readonly dialogService = inject(SdoCommonDialogService);
  public readonly uis = inject(UserInfoStore);
  protected columnsToDisplay: Array<string> = ['name', 'email', 'remove'];
  protected tableDataSource: Signal<MatTableDataSource<User>>;

  constructor() {
    this.tableDataSource = computed(() => {
      const team = this.sps.plugin()?.team;
      return new MatTableDataSource<User>(team);
    });
  }

  protected addMember(): void {
    this.dialogService
      .openCustomDialog(AddMemberComponent, {
        panelClass: 'medium',
        disableClose: false,
        hasBackdrop: true,
        data: <AddUserDialogSettings>{
          title: 'Add Member',
          editMode: false,
        },
      })
      .afterClosed()
      .subscribe((addMemberData: any) => {
        if (!addMemberData) return;
        this.sps.addTeamMember(addMemberData);
      });
  }

  protected removeMember(member: TeamMember): void {
    const config: CommonDialogConfig = {
      title: 'Remove Member',
      text: `Are you sure you want to remove ${member.displayName}?`,
    };
    const confirmationHandler = () => {
      this.sps.removeTeamMember(member);
    };

    this.dialogService.openConfirmationDialog(config, confirmationHandler);
  }

  protected disableFormButton(): boolean {
    if (this.uis.isAdmin()) {
      return false;
    }

    // ATTENTION: the id in createdBy is an email not a uuid
    return (
      this.uis.isReader() ||
      this.sps.plugin()?.createdBy?.id !== this.uis.currentLoggedInUser()?.email
    );
  }
}
