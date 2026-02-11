import { TestBed } from "@angular/core/testing";
import { BehaviorSubject } from "rxjs";

import { DevicesCheckerService } from "./devices-checker.service";
import { ModbusBackendModel } from "../models";
import { ModbusStoreFacade } from "../store-facades/modbus/modbus.facade";

describe("Modbus.Core.Services.DevicesCheckerService", () => {
  let service: DevicesCheckerService;
  let modbusStoreFacadeMock: any;

  beforeEach(() => {
    const busyChannels$: BehaviorSubject<ModbusBackendModel.BusyChannels[]> =
      new BehaviorSubject(undefined);

    modbusStoreFacadeMock = {
      getBusyChannels: jest.fn(),
    };

    modbusStoreFacadeMock.getBusyChannels.mockReturnValueOnce(busyChannels$);
  });

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        DevicesCheckerService,
        {
          provide: ModbusStoreFacade,
          useValue: modbusStoreFacadeMock,
        },
      ],
    });
    service = TestBed.inject(DevicesCheckerService);
  });

  describe("bad defined device", () => {
    it("checkDeviceConfiguration should return null if null", () => {
      const result = service.checkDeviceConfiguration(undefined);

      expect(result).toBeUndefined();
    });

    it("checkDeviceConfiguration should return null config if null", () => {
      const device: ModbusBackendModel.Device = {
        id: "1",
        name: "test",
        ipAddress: "127.0.0.1",
        portNumber: 502,
        state: ModbusBackendModel.DeviceState.Draft,
        configuration: null,
      };
      const result = service.checkDeviceConfiguration(device);

      expect(result.configuration).toBeUndefined();
    });
  });

  describe("little good device", () => {
    it("Configuration should be ok", () => {
      const device: ModbusBackendModel.Device = {
        id: "1",
        name: "test",
        ipAddress: "127.0.0.1",
        portNumber: 502,
        state: ModbusBackendModel.DeviceState.Draft,
        configuration: {
          version: "1",
          equipments: [
            {
              internalId: "1",
              name: "sensor",
              serverId: "42",
              pollRate: "1000",
              functionCode: ModbusBackendModel.FunctionCode.Holding,
              channels: [
                {
                  dataType: ModbusBackendModel.DataType.Int16SB,
                  address: 100,
                  channelName: "Engine_1.Pressure",
                  unit: "psi",
                },
              ],
            },
          ],
        },
      };
      const result = service.checkDeviceConfiguration(device);

      expect(result.configuration.valid).toBeTruthy();
      expect(result.configuration.equipments[0].valid).toBeTruthy();
      expect(result.configuration.equipments[0].channels[0].valid).toBeTruthy();
    });
  });

  describe("little device not good", () => {
    it("channel should be bad", () => {
      const device: ModbusBackendModel.Device = {
        id: "1",
        name: "test",
        ipAddress: "127.0.0.1",
        portNumber: 502,
        state: ModbusBackendModel.DeviceState.Draft,
        configuration: {
          version: "1",
          equipments: [
            {
              internalId: "1",
              name: "sensor",
              serverId: "42",
              pollRate: "1000",
              functionCode: ModbusBackendModel.FunctionCode.Holding,
              channels: [
                {
                  dataType: ModbusBackendModel.DataType.Int16SB,
                  address: 100,
                  channelName: "",
                  unit: "psi",
                },
              ],
            },
          ],
        },
      };
      const result = service.checkDeviceConfiguration(device);

      expect(result.configuration.valid).toBeFalsy();
      expect(result.configuration.equipments[0].valid).toBeFalsy();
      expect(result.configuration.equipments[0].channels[0].valid).toBeFalsy();
    });
  });

  describe("little device with name collision", () => {
    it("channel should be bad", () => {
      const busyChannels: ModbusBackendModel.BusyChannels[] = [
        {
          deviceName: "test-2",
          channels: ["duplicate-name"],
        },
      ];

      const device: ModbusBackendModel.Device = {
        id: "1",
        name: "test-1",
        ipAddress: "127.0.0.1",
        portNumber: 502,
        state: ModbusBackendModel.DeviceState.Draft,
        configuration: {
          version: "1",
          equipments: [
            {
              internalId: "1",
              name: "sensor",
              serverId: "42",
              pollRate: "1000",
              functionCode: ModbusBackendModel.FunctionCode.Holding,
              channels: [
                {
                  dataType: ModbusBackendModel.DataType.Int16SB,
                  address: 100,
                  channelName: "duplicate-name",
                  unit: "psi",
                },
              ],
            },
          ],
        },
      };
      const result = service.checkDeviceConfiguration(device, busyChannels);

      expect(result.configuration.valid).toBeFalsy();
      expect(result.configuration.equipments[0].valid).toBeFalsy();
      expect(result.configuration.equipments[0].channels[0].valid).toBeFalsy();
      expect(result.configuration.equipments[0].channels[0].channelName).toBe(
        "",
      );
    });
  });
});
