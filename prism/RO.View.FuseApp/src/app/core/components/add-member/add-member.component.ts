import { ScrollingModule } from '@angular/cdk/scrolling';
import { CommonModule } from '@angular/common';
import { Component, Inject, inject } from '@angular/core';
import { FormControl, FormsModule, ReactiveFormsModule } from '@angular/forms';
import { MatAutocompleteModule } from '@angular/material/autocomplete';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import {
  MAT_LEGACY_DIALOG_DATA as MAT_DIALOG_DATA,
  MatLegacyDialogModule as MatDialogModule,
  MatLegacyDialogRef as MatDialogRef,
} from '@angular/material/legacy-dialog';

import { ButtonModule } from '@sdo/web-components/button';
import { FieldModule, FieldValidationModule } from '@sdo/web-components/field';

import { DialogModule } from '@sdo/web-components/dialog';
import { TeamMember } from '../../models';
import { AddUserDialogSettings } from '../../models/add-user-dialog.model';
import { UserInfoStore } from '../../signal-stores';

@Component({
  selector: 'sdo-add-member',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    ReactiveFormsModule,
    MatFormFieldModule,
    MatInputModule,
    MatAutocompleteModule,
    ScrollingModule,
    FieldModule,
    ButtonModule,
    MatDialogModule,
    DialogModule,
    FieldModule,
    FieldValidationModule,
  ],
  templateUrl: './add-member.component.html',
  styleUrls: ['./add-member.component.scss'],
})
export class AddMemberComponent {
  public readonly fuseUsersStore = inject(UserInfoStore);
  public control = new FormControl();
  public data: AddUserDialogSettings;
  public selectedUser: TeamMember;

  constructor(
    private dialogRef: MatDialogRef<AddMemberComponent>,
    @Inject(MAT_DIALOG_DATA) data: AddUserDialogSettings,
  ) {
    this.data = data;
    this.fuseUsersStore.getUsers();
  }

  protected selectUser(user: any) {
    this.selectedUser = {
      ...this.selectedUser,
      email: user.email,
      displayName: user.displayName,
      givenName: user.givenName,
      surname: user.surname,
      roles: user.roles,
    };
  }

  protected onSubmit() {
    if (this.selectedUser !== null) {
      this.dialogRef.close(this.selectedUser);
    }
  }

  protected onCancel() {
    this.dialogRef.close();
  }
}
