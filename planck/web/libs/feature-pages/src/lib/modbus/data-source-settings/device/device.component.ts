import { Component, Input } from "@angular/core";

import { ModbusBackendModel } from "../../../core";
import { Device, DeviceState } from "../../../core/models/modbus";
import { Helpers } from "../../../shared";

@Component({
  selector: "sdo-device",
  templateUrl: "./device.component.html",
  styleUrls: ["./device.component.scss"],
})
export class DeviceComponent {
  @Input()
  device: Device;

  public getTileLabel(deviceState: DeviceState): string {
    return Helpers.getTileLabel(deviceState);
  }

  public getStateClass(deviceState: DeviceState): string {
    return ModbusBackendModel.DeviceState[deviceState];
  }
}
