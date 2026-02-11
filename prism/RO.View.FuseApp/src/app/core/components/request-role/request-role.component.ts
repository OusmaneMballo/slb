import { Component, Inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { DialogModule } from '@sdo/web-components/dialog';
import { FieldModule, FieldValidationModule } from '@sdo/web-components/field';
import { ButtonModule } from '@sdo/web-components/button';
import { RoleType } from '../../models';
import {
  MAT_LEGACY_DIALOG_DATA as MAT_DIALOG_DATA,
  MatLegacyDialogModule as MatDialogModule,
  MatLegacyDialogRef as MatDialogRef,
} from '@angular/material/legacy-dialog';
import { getAllRoleLabels, getRoleLabel } from 'src/app/utils';

@Component({
  selector: 'sdo-request-role',
  standalone: true,
  imports: [
    CommonModule,
    MatDialogModule,
    DialogModule,
    FieldValidationModule,
    FieldModule,
    ButtonModule,
  ],
  templateUrl: './request-role.component.html',
  styleUrls: ['./request-role.component.scss'],
})
export class RequestRoleComponent {
  public data: string[];
  public selectedRoles: string[] | RoleType[] = [];

  constructor(
    private dialogRef: MatDialogRef<RequestRoleComponent>,
    @Inject(MAT_DIALOG_DATA) data: any,
  ) {}

  protected onSubmit() {
    if (this.selectedRoles.length > 0) this.dialogRef.close(this.selectedRoles);
  }

  protected onCancel() {
    this.dialogRef.close();
  }

  protected getVisibleRoles(): string[] {
    const roles = getAllRoleLabels().filter(
      (r) =>
        r !== getRoleLabel(RoleType.Admin) &&
        r !== getRoleLabel(RoleType.Reader),
    );
    return roles;
  }

  protected onRoleSelected(roles: string[] | RoleType[]) {
    this.selectedRoles = roles;
  }
}
