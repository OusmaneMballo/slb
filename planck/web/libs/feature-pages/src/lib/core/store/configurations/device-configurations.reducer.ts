import { Action, ActionReducer, createReducer, on } from "@ngrx/store";

import * as ConfigurationActions from "./device-configurations.actions";
import { DeviceConfigurationsState } from "./models/device-configurations-state.model";

export const INITIAL_STATE: DeviceConfigurationsState = {
  list: [],
  isLoading: false,
  error: undefined,
};

const mappingConfigurationReducer: ActionReducer<DeviceConfigurationsState> =
  createReducer(
    INITIAL_STATE,
    on(ConfigurationActions.createDeviceConfiguration, (state) => ({
      ...state,
      isLoading: true,
    })),
    on(ConfigurationActions.createDeviceConfigurationSuccess, (state) => ({
      ...state,
      isLoading: false,
    })),
    on(
      ConfigurationActions.createDeviceConfigurationFailure,
      (state, { error }) => ({
        ...state,
        isLoading: false,
        error,
      }),
    ),

    on(ConfigurationActions.getDeviceConfigurations, (state) => ({
      ...state,
      isLoading: true,
    })),
    on(
      ConfigurationActions.getDeviceConfigurationsSuccess,
      (state, { payload }) => ({
        ...state,
        list: payload,
        isLoading: false,
      }),
    ),
    on(
      ConfigurationActions.getDeviceConfigurationsFailure,
      (state, { error }) => ({
        ...state,
        list: [],
        isLoading: false,
        error,
      }),
    ),

    on(ConfigurationActions.updateDeviceConfiguration, (state) => ({
      ...state,
      isLoading: true,
    })),
    on(ConfigurationActions.updateDeviceConfigurationSuccess, (state) => ({
      ...state,
      isLoading: false,
    })),
    on(
      ConfigurationActions.updateDeviceConfigurationFailure,
      (state, { error }) => ({
        ...state,
        isLoading: false,
        error,
      }),
    ),

    on(ConfigurationActions.deleteDeviceConfiguration, (state) => ({
      ...state,
      isLoading: true,
    })),
    on(ConfigurationActions.deleteDeviceConfigurationSuccess, (state) => ({
      ...state,
      isLoading: false,
    })),
    on(
      ConfigurationActions.deleteDeviceConfigurationFailure,
      (state, { error }) => ({
        ...state,
        isLoading: false,
        error,
      }),
    ),
  );

export function reducer(
  state: DeviceConfigurationsState,
  action: Action,
): DeviceConfigurationsState {
  return mappingConfigurationReducer(state, action);
}
