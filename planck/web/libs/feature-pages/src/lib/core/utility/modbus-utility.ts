import { Injectable } from "@angular/core";

import { DeviceState } from "../models/modbus";

@Injectable()
export class ModbusUtility {
  public borderStyle = "border: 1px solid #009fc2;";

  public getStateLabel(state: number): string {
    if (state === 0) return DeviceState[DeviceState.Ready];
    if (state === 1) return DeviceState[DeviceState.Running];
    if (state === 2) return DeviceState[DeviceState.Error];

    return "";
  }
}
