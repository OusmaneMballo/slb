import { Component, ViewChild } from "@angular/core";
import { MatLegacyDialogRef as MatDialogRef } from "@angular/material/legacy-dialog";

import { ButtonType } from "@sdo/web-components/button";
import { SdoThemePalette } from "@sdo/web-components/core";
import { FormComponent } from "@sdo/web-components/field";

@Component({
  selector: "sdo-add-source-dialog",
  templateUrl: "./add-source-dialog.component.html",
  styleUrls: ["./add-source-dialog.component.scss"],
})
export class AddSourceComponent {
  @ViewChild(FormComponent) public formComponent: FormComponent;

  protected readonly ButtonType = ButtonType;
  protected readonly SdoThemePalette = SdoThemePalette;

  public formModel = {
    displayName: undefined,
    ipAddress: undefined,
    port: 502,
  };
  public ipAddressRegex =
    "(([0-9]|[1-9][0-9]|1[0-9][0-9]|2[0-4][0-9]|25[0-5])\\.){3}([0-9]|[1-9][0-9]|1[0-9][0-9]|2[0-4][0-9]|25[0-5])";

  constructor(public dialogRef: MatDialogRef<AddSourceComponent>) {}

  public addParameters(): void {
    this.dialogRef.close({
      data: {
        DisplayName: this.formComponent.getFieldByName("displayName").value,
        IpAddress: this.formComponent.getFieldByName("ipAddress").value,
        Port: this.formComponent.getFieldByName("port").value,
      },
    });
  }

  public cancel(): void {
    this.dialogRef.close();
  }
}
