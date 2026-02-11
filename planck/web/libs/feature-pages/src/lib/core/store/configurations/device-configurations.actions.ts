import { createAction, props } from "@ngrx/store";

import {
  CreateConfigurationRequest,
  DeviceConfiguration,
} from "../../models/modbus";

const actionGroup = "[Modbus.Configuration]";

export const createDeviceConfiguration = createAction(
  `${actionGroup} CREATE_DEVICE_CONFIGURATION`,
  props<{ request: CreateConfigurationRequest }>(),
);

export const createDeviceConfigurationSuccess = createAction(
  `${actionGroup} CREATE_DEVICE_CONFIGURATION_SUCCESS`,
  props<{ payload: string }>(),
);

export const createDeviceConfigurationFailure = createAction(
  `${actionGroup} CREATE_DEVICE_CONFIGURATION_FAILURE`,
  props<{ error: string }>(),
);

export const getDeviceConfigurations = createAction(
  `${actionGroup} GET_DEVICE_CONFIGURATIONS`,
);

export const getDeviceConfigurationsSuccess = createAction(
  `${actionGroup} GET_DEVICE_CONFIGURATIONS_SUCCESS`,
  props<{ payload: DeviceConfiguration[] }>(),
);

export const getDeviceConfigurationsFailure = createAction(
  `${actionGroup} GET_DEVICE_CONFIGURATIONS_FAILURE`,
  props<{ error: string }>(),
);

export const updateDeviceConfiguration = createAction(
  `${actionGroup} UPDATE_DEVICE_CONFIGURATION`,
  props<{ request: DeviceConfiguration }>(),
);

export const updateDeviceConfigurationSuccess = createAction(
  `${actionGroup} UPDATE_DEVICE_CONFIGURATION_SUCCESS`,
  props<{ payload: DeviceConfiguration }>(),
);

export const updateDeviceConfigurationFailure = createAction(
  `${actionGroup} UPDATE_DEVICE_CONFIGURATION_FAILURE`,
  props<{ error: string }>(),
);

export const deleteDeviceConfiguration = createAction(
  `${actionGroup} DELETE_DEVICE_CONFIGURATION`,
  props<{ deviceConfig: DeviceConfiguration }>(),
);

export const deleteDeviceConfigurationSuccess = createAction(
  `${actionGroup} DELETE_DEVICE_CONFIGURATION_SUCCESS`,
  props<{ id: string }>(),
);

export const deleteDeviceConfigurationFailure = createAction(
  `${actionGroup} DELETE_DEVICE_CONFIGURATION_FAILURE`,
  props<{ error: string }>(),
);
