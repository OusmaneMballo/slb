import { CardState } from "@sdo/web-components/card";

import { DeviceState } from "../../core/models/modbus";

export function getTileLabel(deviceState: DeviceState): string {
  switch (deviceState) {
    case DeviceState.Draft:
      return "DRAFT";
    case DeviceState.Ready:
      return "READY";
    case DeviceState.Running:
      return "RECORDING";
    case DeviceState.Error:
      return "STOPPED";
    case DeviceState.Publishing:
      return "PUBLISHING";
    default:
      return "STOPPED";
  }
}

export function getTileState(deviceState: DeviceState): CardState {
  switch (deviceState) {
    case DeviceState.Draft:
      return CardState.Disabled;
    case DeviceState.Ready:
      return CardState.New;
    case DeviceState.Running:
      return CardState.Active;
    case DeviceState.Error:
      return CardState.Closed;
    case DeviceState.Publishing:
      return CardState.Active;
    default:
      return CardState.Disabled;
  }
}
