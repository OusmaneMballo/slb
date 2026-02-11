import { Action } from "@ngrx/store";

import * as Actions from "./device-configurations.actions";
import { reducer } from "./device-configurations.reducer";
import { DeviceConfigurationsState } from "./models";

describe("Datascribe.Core.Store.MappingConfiguration.MappingConfigurationReducer", () => {
  const refState: DeviceConfigurationsState = {
    list: [
      {
        id: "1",
        userName: "user1",
        title: "test mapping config",
        configuration: "configuration1",
        createdAt: new Date(),
      },
    ],
    isLoading: false,
  };

  describe("createMappingConfiguration:", () => {
    it("should create mapping configuration", () => {
      const payload = {
        id: "2",
        userName: "user1",
        title: "test mapping config 2",
        configuration: "",
        createdAt: new Date(),
      };
      const action: Action = Actions.createDeviceConfiguration({
        request: payload,
      });
      const expected: DeviceConfigurationsState = {
        ...refState,
        isLoading: true,
      };

      expect(reducer(refState, action)).toEqual(expected);
    });

    it("should change error message on failure", () => {
      const payload = "a big error occured";
      const action: Action = Actions.createDeviceConfigurationFailure({
        error: payload,
      });
      const expected: DeviceConfigurationsState = {
        ...refState,
        isLoading: false,
        error: payload,
      };

      expect(reducer(refState, action)).toEqual(expected);
    });
  });

  describe("getDeviceConfigurations:", () => {
    it("should call get mapping configuration", () => {
      const action: Action = Actions.getDeviceConfigurations();

      const expected: DeviceConfigurationsState = {
        ...refState,
        isLoading: true,
      };

      expect(reducer(refState, action)).toEqual(expected);
    });

    it("should change error message on failure", () => {
      const payload = "a big error occured";
      const action: Action = Actions.getDeviceConfigurationsFailure({
        error: payload,
      });
      const expected: DeviceConfigurationsState = {
        ...refState,
        list: [],
        error: payload,
      };

      expect(reducer(refState, action)).toEqual(expected);
    });
  });
});
