import { TestBed } from "@angular/core/testing";
import { v4 as uuidv4 } from "uuid";

import { addEmptyEquipment, removeEquipment } from "./configuration.helper";
import { ModbusBackendModel } from "../../core";

jest.mock("uuid", () => ({
  v4: () => "123e4567-e89b-12d3-a456-42661417400",
}));

describe("ConfiguratorEditorService", () => {
  const device: ModbusBackendModel.Device = {
    name: "toto",
    id: "1",
    ipAddress: "",
    portNumber: 502,
    state: ModbusBackendModel.DeviceState.Ready,
    configuration: null,
  };

  beforeEach(() => {
    TestBed.configureTestingModule({}).compileComponents();
  });

  beforeEach(() => {
    TestBed.configureTestingModule({}).compileComponents();
  });

  describe("AddEmptyEquipment", () => {
    it("create section if first time", () => {
      const tstObj = { ...device };
      const { updatedDevice } = addEmptyEquipment(tstObj);

      expect(updatedDevice.configuration.equipments).toBeDefined();
    });

    it("empty equipment is correct", () => {
      const toto = { ...device };
      const { updatedDevice } = addEmptyEquipment(toto);

      expect(updatedDevice.configuration.equipments.length).toEqual(1);
      expect(updatedDevice.configuration.equipments[0].name).toEqual("");
      expect(updatedDevice.configuration.equipments[0].channels.length).toEqual(
        0,
      );

      expect(updatedDevice.configuration.equipments[0].serverId).toEqual("");
      expect(updatedDevice.configuration.equipments[0].functionCode).toEqual(
        ModbusBackendModel.FunctionCode.Holding,
      );

      expect(updatedDevice.configuration.equipments[0].pollRate).toEqual(
        "1000",
      );
    });

    it("can add 2 equipments", () => {
      const tstObj = { ...device };

      const { updatedDevice: device1 } = addEmptyEquipment(tstObj);

      expect(device1.configuration.equipments.length).toEqual(1);
      expect(device1.configuration.equipments[0].name).toEqual("");

      const { updatedDevice: device2 } = addEmptyEquipment(device1);

      expect(device2.configuration.equipments.length).toEqual(2);
      expect(device2.configuration.equipments[1].name).toEqual("");
    });
  });

  describe("removeEquipment", () => {
    it("do nothing if bad parameters", () => {
      expect(() => removeEquipment(null, null)).not.toThrow();
    });

    it("do nothing if equipment not found", () => {
      const tstObj = {
        ...device,
        configuration: {
          version: "1",
          equipments: [
            {
              internalId: `${uuidv4()}0`,
              name: "Equipment-0",
              serverId: "0",
              pollRate: "0",
              functionCode: ModbusBackendModel.FunctionCode.Holding,
              channels: [],
            },
          ],
        },
      };

      // Create a deep copy of tstObj
      const originalTstObj = JSON.parse(JSON.stringify(tstObj));

      const newObj = removeEquipment(tstObj, "toto");

      expect(newObj).toEqual(originalTstObj);
    });

    it("can remove with 1 equipment", () => {
      const equipmentId = `${uuidv4()}0`;
      const tstObj = {
        ...device,
        configuration: {
          version: "1",
          equipments: [
            {
              internalId: equipmentId,
              name: "Equipment-0",
              serverId: "0",
              pollRate: "0",
              functionCode: ModbusBackendModel.FunctionCode.Holding,
              channels: [],
            },
          ],
        },
      };

      const newObj = removeEquipment(tstObj, equipmentId);

      expect(newObj.configuration.equipments.length).toEqual(0);
    });

    it("remove with 3 equipments", () => {
      const equipmentIds = [`${uuidv4()}0`, `${uuidv4()}1`, `${uuidv4()}2`];

      const tstObj = {
        ...device,
        configuration: {
          version: "1",
          equipments: [
            {
              internalId: equipmentIds[0],
              name: "Equipment-0",
              serverId: "1",
              pollRate: "0",
              functionCode: ModbusBackendModel.FunctionCode.Holding,
              channels: [],
            },
            {
              internalId: equipmentIds[1],
              name: "Equipment-1",
              serverId: "2",
              pollRate: "0",
              functionCode: ModbusBackendModel.FunctionCode.Holding,
              channels: [],
            },
            {
              internalId: equipmentIds[2],
              name: "Equipment-2",
              serverId: "3",
              pollRate: "0",
              functionCode: ModbusBackendModel.FunctionCode.Holding,
              channels: [],
            },
          ],
        },
      };

      const newObj = removeEquipment(tstObj, equipmentIds[1]);

      expect(newObj.configuration.equipments.length).toEqual(2);
      expect(
        newObj.configuration.equipments.find((x) => x.name === "Equipment-1"),
      ).toBeUndefined();

      expect(
        newObj.configuration.equipments.find((x) => x.name === "Equipment-0"),
      ).toBeDefined();

      expect(
        newObj.configuration.equipments.find((x) => x.name === "Equipment-2"),
      ).toBeDefined();
    });
  });
});
