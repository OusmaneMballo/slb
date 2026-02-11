import { Component, Inject, OnInit, ViewChild } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormControl, FormsModule, ReactiveFormsModule } from '@angular/forms';
import { MatAutocompleteModule } from '@angular/material/autocomplete';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import {
  MAT_LEGACY_DIALOG_DATA as MAT_DIALOG_DATA,
  MatLegacyDialogModule as MatDialogModule,
  MatLegacyDialogRef as MatDialogRef,
} from '@angular/material/legacy-dialog';

import { ScrollingModule } from '@angular/cdk/scrolling';

import { ButtonModule } from '@sdo/web-components/button';
import {
  FieldModule,
  FieldState,
  FieldValidationModule,
  FormComponent,
} from '@sdo/web-components/field';
import { DialogModule } from '@sdo/web-components/dialog';

import { Observable } from 'rxjs';

import { getRoleFromLabel, getRoleLabel } from 'src/app/utils';
import {
  User,
  RoleType,
  TeamMember,
  AddUserDialogSettings,
} from '../../models';
import { userDialogFormDefinition } from './user-dialog-form';

interface FormData {
  email: string;
  givenName: string;
  roles: string[];
  surname: string;
}

@Component({
  selector: 'sdo-user-dialog',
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
  templateUrl: './user-dialog.component.html',
  styleUrls: ['./user-dialog.component.scss'],
})
export class UserDialogComponent implements OnInit {
  public control = new FormControl();
  public isAddMode: boolean = false;
  public data: AddUserDialogSettings;
  public user: FormData;

  protected isValid$: Observable<boolean>;

  private currentUser: TeamMember;

  @ViewChild('form', { static: true })
  protected formComponent: FormComponent<FormData>;

  constructor(
    private dialogRef: MatDialogRef<UserDialogComponent>,
    @Inject(MAT_DIALOG_DATA) data: AddUserDialogSettings,
  ) {
    this.data = data;
    this.currentUser = undefined;
    this.user = {
      email: '',
      givenName: '',
      surname: '',
      roles: [],
    };
  }

  public ngOnInit(): void {
    if (this.formComponent) {
      this.isValid$ = this.formComponent.isValid$;
      this.formComponent.dynamicFieldDescriptors = userDialogFormDefinition;
      this.initComponent(this.data);
    }
  }

  protected initComponent(dataSettings: AddUserDialogSettings) {
    this.data = dataSettings;
    if (dataSettings.editMode) {
      this.initUser(dataSettings.initialData.user);
      this.initEmailAccess(true);
    } else {
      this.isAddMode = true;
      this.initEmailAccess(false);
    }
  }

  protected initEmailAccess(readonly: boolean) {
    this.formComponent.dynamicFieldDescriptors.forEach((field) => {
      if (field.name === 'email') {
        field.state = readonly ? FieldState.Disabled : FieldState.Active;
      }
    });
  }

  protected initUser(initialUser: User) {
    if (initialUser) {
      this.user = {
        email: initialUser.email,
        givenName: initialUser.givenName,
        surname: initialUser.surname,
        roles: initialUser.roles.map((role) => getRoleLabel(role)),
      };
    }
  }

  public onSubmit() {
    const data: FormData = this.formComponent.value;
    const newRoles: RoleType[] = data.roles.map((role) =>
      getRoleFromLabel(role),
    );

    this.currentUser = {
      displayName: `${data.givenName} ${data.surname}`,
      email: data.email,
      givenName: data.givenName,
      surname: data.surname,
      roles: newRoles,
    };

    this.dialogRef.close(this.currentUser);
  }

  protected onCancel() {
    this.dialogRef.close();
  }
}
