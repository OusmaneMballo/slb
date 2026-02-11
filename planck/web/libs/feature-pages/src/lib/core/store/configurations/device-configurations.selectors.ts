import { Selector } from "@ngrx/store";

import { DeviceConfigurationsState } from "./models";
import { ModbusBackendModel } from "../../models";

export const getConfigurationList: Selector<
  DeviceConfigurationsState,
  Array<ModbusBackendModel.DeviceConfiguration>
> = (state) => state.list;

export const getLoadingState: Selector<DeviceConfigurationsState, boolean> = (
  state,
) => state.isLoading;
