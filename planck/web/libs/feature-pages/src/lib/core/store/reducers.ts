import {
  ActionReducerMap,
  createFeatureSelector,
  createSelector,
} from "@ngrx/store";

import {
  DeviceConfigurationsModels,
  reducer as deviceConfigurationsReducer,
} from "./configurations";
import {
  ModbusAcquisitionModels,
  reducer as modbusAcquisitionReducer,
} from "./modbus";

/**
 * This is the name of the module to be used as the root property of this modules state tree.
 * Important: this should match the name of the feature module name.
 * This keeps the module's state organized under a single property so that data shared
 * between modules can be located easily.
 *
 * ex. mwd, drilling, planning
 */
export const moduleStateName = "modbus-plugin";

/**
 * This interface defines the state property (reducer mappings) for the module.
 */
export interface ModbusState {
  acquisition: ModbusAcquisitionModels.ModbusAcquisitionState;
  configurations: DeviceConfigurationsModels.DeviceConfigurationsState;
}

/**
 * This interface defines the properties that are on the root state object. This interface isn't used here,
 * but is provided as an example.
 * You would want to use an interface like this if you need to create selectors
 * that select properties across separate state trees.
 * An example would be a selector that combines information from the example module and the framework module.
 * Since we aren't going to reexport the entire selector set here, this interface can be excluded.
 */
export interface State {
  modbus: ModbusState;
}

/**
 * Defines the reducer mapping for the module.  The reducers will be mapped to the {moduleStateName} name above.
 */
export const reducers: ActionReducerMap<ModbusState> = {
  acquisition: modbusAcquisitionReducer,
  configurations: deviceConfigurationsReducer,
};

/* Top level Selectors */

/*
 *Most ngrx examples aggregate all selectors in this file.  Since the selectors defined in the store folder don't know exactly where
 *they are in the state tree, the selectors are combined here with a root selector and reexported. this file becomes the entry point
 *to the store, and has to be modified whenever new selectors are added changed and removed.  Even in simple projects this file grows
 *to 400 - 500 lines and looks very hard to maintain.
 *
 *Instead of reexporting all the selectors, only the root selector and selectors into the sub-state trees are exported.  Then the
 *selectors are combined using the createSelector function in the facade services.  So the only time this file needs to be modified
 *is when a new branch of the state tree is added.  In this example it is the counter state.
 */

/**
 * This function takes the root state and selects the `datascribe` property of the state tree.  This is the root selector for the module.
 * You can also create an interface that represents this type instead of using Object. example below.
 *
 * type {MemoizedSelector<Object, ExamplesState>}
 */
export const getModbusState: (root: Object) => ModbusState =
  createFeatureSelector<ModbusState>(moduleStateName);

export const getAcquisitionState: (
  root: State,
) => ModbusAcquisitionModels.ModbusAcquisitionState = createSelector(
  getModbusState,
  (state: ModbusState) => state.acquisition,
);

export const getDeviceConfigurationsState: (
  root: State,
) => DeviceConfigurationsModels.DeviceConfigurationsState = createSelector(
  getModbusState,
  (state: ModbusState) => state.configurations,
);
