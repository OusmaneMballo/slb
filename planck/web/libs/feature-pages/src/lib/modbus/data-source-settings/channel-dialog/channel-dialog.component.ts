import { Component, Inject, ChangeDetectionStrategy } from "@angular/core";

import { ButtonType } from "@sdo/web-components/button";
import {
  SDO_DIALOG_DATA,
  SdoThemePalette,
  SdoDialogResultSender,
} from "@sdo/web-components/core";

import { ModbusBackendModel } from "../../../core";

interface ChannelDialogModel {
  channel: ModbusBackendModel.ModbusChannel;
  edition: boolean;
}

@Component({
  selector: "sdo-channel-dialog",
  templateUrl: "./channel-dialog.component.html",
  styleUrls: ["./channel-dialog.component.scss"],
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ChannelDialogComponent {
  protected readonly ButtonType = ButtonType;
  protected readonly SdoThemePalette = SdoThemePalette;

  public dialogTitle: string;
  public okButtonText: string;
  public errorMsg: string;

  public formModel: any;

  public formDescription = [
    {
      type: "dropdown",
      name: "dataType",
      label: "Data Type",
      idFieldName: "dataType",
      labelFieldName: "display",
      items: [
        { dataType: ModbusBackendModel.DataType.Coil, display: "Coil" },
        { dataType: ModbusBackendModel.DataType.Int16, display: "Int16" },
        { dataType: ModbusBackendModel.DataType.Int16SB, display: "Int16SB" },
        { dataType: ModbusBackendModel.DataType.UInt16, display: "UInt16" },
        { dataType: ModbusBackendModel.DataType.UInt16SB, display: "UInt16SB" },
        { dataType: ModbusBackendModel.DataType.Int32, display: "Int32" },
        { dataType: ModbusBackendModel.DataType.Int32SW, display: "Int32SW" },
        { dataType: ModbusBackendModel.DataType.Int32SB, display: "Int32SB" },
        { dataType: ModbusBackendModel.DataType.UInt32, display: "UInt32" },
        { dataType: ModbusBackendModel.DataType.UInt32SW, display: "UInt32SW" },
        { dataType: ModbusBackendModel.DataType.UInt32SB, display: "UInt32SB" },
        { dataType: ModbusBackendModel.DataType.Int64, display: "Int64" },
        { dataType: ModbusBackendModel.DataType.UInt64, display: "UInt64" },
        { dataType: ModbusBackendModel.DataType.Float, display: "Float" },
        { dataType: ModbusBackendModel.DataType.FloatSW, display: "FloatSW" },
        { dataType: ModbusBackendModel.DataType.FloatSB, display: "FloatSB" },
        { dataType: ModbusBackendModel.DataType.Double, display: "Double" },
      ],
      validators: ["required"],
    },
    {
      type: "numeric",
      name: "address",
      label: "Address",
      validators: ["required"],
    },
    {
      type: "text",
      name: "channelName",
      label: "Channel Name",
      validators: ["required"],
    },
    { type: "text", name: "unit", label: "Unit", validators: ["required"] },
  ];

  public isFormValid: boolean = true;

  private channel: ModbusBackendModel.ModbusChannel;

  constructor(
    @Inject(SDO_DIALOG_DATA) data: ChannelDialogModel,
    private resultSender: SdoDialogResultSender<ModbusBackendModel.ModbusChannel>,
  ) {
    this.dialogTitle = data.edition ? "Edit Channel" : "Add Channel";
    this.okButtonText = data.edition ? "Save" : "Add";
    this.errorMsg = "";

    this.channel = { ...data.channel };
    this.formModel = {
      channelName: this.channel.channelName,
      address: this.channel.address,
      dataType: {
        dataType: this.channel.dataType,
        display: ModbusBackendModel.DataType[this.channel.dataType],
      },
      unit: this.channel.unit,
    };
  }

  public onValidate(): void {
    this.resultSender.send(this.channel);
  }

  public onValueChange(event: any): void {
    /*
     * TODO add validation logic
     * this.validationFail("Validation failed");
     */
    this.channel = { ...event };
  }

  private validationFail(errorMsg: string): void {
    this.errorMsg = errorMsg;
  }
}
