import { Type } from "@angular/core";

import { DeviceConfigurationEffects } from "./device-configurations.effects";
import { ModbusAcquisitionEffects } from "./modbus-acquisition.effects";

/**
 * This is a helper file that aggregates the modules effects for import into the Effects module.
 */
export const effects: Array<Type<unknown>> = [
  ModbusAcquisitionEffects,
  DeviceConfigurationEffects,
];
