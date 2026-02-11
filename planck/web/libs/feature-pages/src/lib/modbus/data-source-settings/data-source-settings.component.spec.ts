import { CUSTOM_ELEMENTS_SCHEMA, NO_ERRORS_SCHEMA } from "@angular/core";
import { ComponentFixture, TestBed } from "@angular/core/testing";
import { MatButtonToggleModule } from "@angular/material/button-toggle";
import { ActivatedRoute, Params } from "@angular/router";
import { BehaviorSubject, of } from "rxjs";
import { v4 as uuidv4 } from "uuid";

import { SdoCommonDialogService } from "@sdo/web-components/core";

import { DataSourceSettingsComponent } from "./data-source-settings.component";
import {
  ModbusStoreFacade,
  ModbusBackendModel,
  DeviceConfigurationsStoreFacade,
  DevicesCheckerService,
} from "../../core";
import { DeviceConfiguration } from "../../core/models/modbus";

jest.mock("uuid", () => ({
  v4: () => "123e4567-e89b-12d3-a456-42661417400",
}));

describe("DataSourceSettingsComponent", () => {
  let component: DataSourceSettingsComponent;
  let fixture: ComponentFixture<DataSourceSettingsComponent>;
  let activatedRouteMock: any;
  let modbusFacadeMock: any;
  let deviceConfigurationsFacadeMock: any;
  let devicesCheckerServiceMock: any;

  const equipment: ModbusBackendModel.ModbusEquipment = {
    internalId: `${uuidv4()}0`,
    name: "Equipment-1",
    serverId: "1",
    pollRate: "1000",
    functionCode: ModbusBackendModel.FunctionCode.Holding,
    channels: [
      {
        dataType: ModbusBackendModel.DataType.Int16SB,
        address: 1,
        channelName: "Channel_1",
        unit: "degC",
      },
      {
        dataType: ModbusBackendModel.DataType.Int16SB,
        address: 2,
        channelName: "Channel_2",
        unit: "Pa",
      },
    ],
  };

  const device: ModbusBackendModel.Device = {
    name: "Device-1",
    id: "ad3f1642-f2d4-44a2-aa8d-67d42f307aa0",
    ipAddress: "127.0.0.1",
    portNumber: 502,
    state: ModbusBackendModel.DeviceState.Publishing,
    configuration: {
      version: "1",
      equipments: [
        {
          internalId: `${uuidv4()}1`,
          name: "Equipment-1",
          serverId: "1",
          pollRate: "1000",
          functionCode: ModbusBackendModel.FunctionCode.Holding,
          channels: [
            {
              dataType: ModbusBackendModel.DataType.Int16SB,
              address: 1,
              channelName: "Channel_1",
              unit: "degC",
            },
            {
              dataType: ModbusBackendModel.DataType.Int16SB,
              address: 2,
              channelName: "Channel_2",
              unit: "Pa",
            },
          ],
        },
        {
          internalId: `${uuidv4()}2`,
          name: "Equipment-2",
          serverId: "2",
          pollRate: "1000",
          functionCode: ModbusBackendModel.FunctionCode.Holding,
          channels: [],
        },
      ],
    },
  };

  const deviceConfiguration: DeviceConfiguration = {
    id: "1",
    title: "title1",
    userName: "testuser1",
    configuration: "configuration",
    createdAt: new Date(),
  };

  const allDevicesResponse = {
    devices: [device],
  };
  const start_stopResponse = {
    result: true,
  };
  const deleteResponse = {};
  const devices: Array<ModbusBackendModel.Device> = [device];
  const configurationsList: Array<ModbusBackendModel.DeviceConfiguration> = [
    deviceConfiguration,
  ];

  beforeEach(() => {
    modbusFacadeMock = {
      getAllDevices: jest.fn(),
      startAcquisition: jest.fn(),
      stopAcquisition: jest.fn(),
      deleteDevice: jest.fn(),
      getDevices: jest.fn(),
      getSelectedDevice: jest.fn(),
      getSelectedEquipment: jest.fn(),
      getIsStartingState: jest.fn(),
      getIsStoppingState: jest.fn(),
      getBusyChannels: jest.fn(),
    };
    deviceConfigurationsFacadeMock = {
      getConfigurationList: jest.fn(),
    };
    modbusFacadeMock.getAllDevices.mockImplementation(() => {
      return of(allDevicesResponse);
    });
    modbusFacadeMock.startAcquisition.mockImplementation(() => {
      return of(start_stopResponse);
    });
    modbusFacadeMock.stopAcquisition.mockImplementation(() => {
      return of(start_stopResponse);
    });
    modbusFacadeMock.deleteDevice.mockImplementation(() => {
      return of(deleteResponse);
    });
    modbusFacadeMock.getDevices.mockImplementation(() => {
      return of(devices);
    });
    modbusFacadeMock.getSelectedEquipment.mockImplementation(() => {
      return of(equipment);
    });
    modbusFacadeMock.getIsStartingState.mockImplementation(() => {
      return of(true);
    });
    modbusFacadeMock.getIsStoppingState.mockImplementation(() => {
      return of(true);
    });
    modbusFacadeMock.getSelectedDevice.mockImplementation(() => {
      return of(device);
    });
    modbusFacadeMock.getBusyChannels.mockImplementation(() => {
      return of(undefined);
    });

    deviceConfigurationsFacadeMock.getConfigurationList.mockImplementation(
      () => {
        return of(configurationsList);
      },
    );

    const params$: BehaviorSubject<Params> = new BehaviorSubject({
      id: "ad3f1642-f2d4-44a2-aa8d-67d42f307aa0",
    });

    activatedRouteMock = { params: jest.fn() };
    activatedRouteMock.params = params$;

    TestBed.configureTestingModule({
      imports: [MatButtonToggleModule],
      declarations: [DataSourceSettingsComponent],
      providers: [
        {
          provide: ActivatedRoute,
          useValue: activatedRouteMock,
        },
        {
          provide: ModbusStoreFacade,
          useValue: modbusFacadeMock,
        },
        {
          provide: DeviceConfigurationsStoreFacade,
          useValue: deviceConfigurationsFacadeMock,
        },
        {
          provide: SdoCommonDialogService,
          useValue: {
            openCustomDialog: () => undefined,
          },
        },
        {
          provide: DevicesCheckerService,
          useValue: devicesCheckerServiceMock,
        },
      ],
      schemas: [CUSTOM_ELEMENTS_SCHEMA, NO_ERRORS_SCHEMA],
    });
    fixture = TestBed.createComponent(DataSourceSettingsComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it("should create", () => {
    expect(component).toBeTruthy();
  });
});
