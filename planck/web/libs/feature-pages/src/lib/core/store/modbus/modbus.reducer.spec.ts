import * as ModbusActions from "./modbus.actions";
import { initialState, reducer } from "./modbus.reducer";
import { ModbusBackendModel } from "../../models";

describe("Modbus.Core.Store.Reducers", () => {
  it("should return initial state when state is undefined", () => {
    expect(reducer(undefined, <any>{})).toBe(initialState);
  });

  describe("updateCurrentSelection", () => {
    it("currentEdition should be null if null", () => {
      const result = reducer(
        initialState,
        ModbusActions.updateCurrentSelection(null),
      );

      expect(result.selectedDevice).toEqual({});
    });

    it("currentEdition should take latest update", () => {
      const ref: ModbusBackendModel.Device = {
        id: "1",
        name: "toto",
        ipAddress: "",
        portNumber: 502,
        state: ModbusBackendModel.DeviceState.Ready,
        configuration: null,
      };

      const result = reducer(
        initialState,
        ModbusActions.updateCurrentSelection({ data: ref }),
      );

      expect(result.selectedDevice).toEqual(ref);
    });
  });
});
