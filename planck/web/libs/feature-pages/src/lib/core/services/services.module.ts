import { NgModule } from "@angular/core";

import { CoreService } from "./core.service";
import { DeviceConfigurationsService } from "./device-configurations.service";
import { DevicesCheckerService } from "./devices-checker.service";
import { ModbusService } from "./modbus.service";

@NgModule({
  providers: [
    CoreService,
    DeviceConfigurationsService,
    ModbusService,
    DevicesCheckerService,
  ],
})
export class ServiceModule {}
