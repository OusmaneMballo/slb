import { NgModule } from "@angular/core";

import { DeviceConfigurationsStoreFacade } from "./configurations/device-configurations.facade";
import { ModbusStoreFacade } from "./modbus/modbus.facade";
import { ServiceModule } from "../services";

@NgModule({
  imports: [ServiceModule],
  providers: [ModbusStoreFacade, DeviceConfigurationsStoreFacade],
})
export class CoreStoreFacadesModule {}
