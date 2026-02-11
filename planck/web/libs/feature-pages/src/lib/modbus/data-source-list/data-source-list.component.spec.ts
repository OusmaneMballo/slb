import { NO_ERRORS_SCHEMA } from "@angular/core";
import { ComponentFixture, TestBed } from "@angular/core/testing";
import { RouterTestingModule } from "@angular/router/testing";
import { BehaviorSubject, of as observableOf } from "rxjs";
import { v4 as uuidv4 } from "uuid";

import { CardState } from "@sdo/web-components/card";
import { SdoCommonDialogService } from "@sdo/web-components/core";

import { DataSourceListComponent } from "./data-source-list.component";
import { CoreService, ModbusBackendModel, ModbusStoreFacade } from "../../core";
import { DeviceState, DataType } from "../../core/models/modbus";

jest.mock("uuid", () => ({
  v4: () => "123e4567-e89b-12d3-a456-42661417400",
}));

describe("DataSourceListComponent", () => {
  let component: DataSourceListComponent;
  let fixture: ComponentFixture<DataSourceListComponent>;
  let isWellActive$: BehaviorSubject<boolean>;
  let dialogServiceMock: SdoCommonDialogService;
  let modbusFacadeMock: any;
  let coreServiceMock: any;
  const device: ModbusBackendModel.Device = {
    name: "Device-1",
    id: "ad3f1642-f2d4-44a2-aa8d-67d42f307aa0",
    ipAddress: "127.0.0.1",
    portNumber: 502,
    state: DeviceState.Publishing,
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
              dataType: DataType.Int16SB,
              address: 1,
              channelName: "Channel_1",
              unit: "degC",
            },
            {
              dataType: DataType.Int16SB,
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
  const allDevicesResponse = {
    devices: [device],
  };
  const start_stopResponse = {
    result: true,
  };
  const deleteResponse = {};
  const devices: Array<ModbusBackendModel.Device> = [device];

  beforeEach(async () => {
    isWellActive$ = new BehaviorSubject(true);
    coreServiceMock = {
      isWellActive$: jest.fn(),
    };
    coreServiceMock.isWellActive$ = isWellActive$;

    modbusFacadeMock = {
      getAllDevices: jest.fn(),
      startAcquisition: jest.fn(),
      stopAcquisition: jest.fn(),
      deleteDevice: jest.fn(),
      getDevices: jest.fn(),
      getSelectedDevice: jest.fn(),
    };

    modbusFacadeMock.getAllDevices.mockImplementation(() => {
      return observableOf(allDevicesResponse);
    });
    modbusFacadeMock.startAcquisition.mockImplementation(() => {
      return observableOf(start_stopResponse);
    });
    modbusFacadeMock.stopAcquisition.mockImplementation(() => {
      return observableOf(start_stopResponse);
    });
    modbusFacadeMock.deleteDevice.mockImplementation(() => {
      return observableOf(deleteResponse);
    });
    modbusFacadeMock.getDevices.mockImplementation(() => {
      return observableOf(devices);
    });

    modbusFacadeMock.getSelectedDevice.mockImplementation(() => {
      return observableOf(device);
    });

    TestBed.configureTestingModule({
      declarations: [DataSourceListComponent],
      imports: [RouterTestingModule],
      providers: [
        {
          provide: CoreService,
          useValue: coreServiceMock,
        },
        {
          provide: ModbusStoreFacade,
          useValue: modbusFacadeMock,
        },
        {
          provide: SdoCommonDialogService,
          useValue: dialogServiceMock,
        },
      ],
      schemas: [NO_ERRORS_SCHEMA],
    }).compileComponents();

    fixture = TestBed.createComponent(DataSourceListComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it("should create", () => {
    expect(component).toBeTruthy();
  });

  it("should initialize list$ with devices from modbusFacadeMock", (done) => {
    const devices: ModbusBackendModel.Device[] = [
      {
        name: "Device-1",
        id: "ad3f1642-f2d4-44a2-aa8d-67d42f307aa0",
        ipAddress: "127.0.0.1",
        portNumber: 502,
        state: DeviceState.Publishing,
        configuration: {
          version: "1",
          equipments: [
            {
              internalId: "123e4567-e89b-12d3-a456-426614174001",
              name: "Equipment-1",
              serverId: "1",
              pollRate: "1000",
              functionCode: ModbusBackendModel.FunctionCode.Holding,
              channels: [
                {
                  dataType: DataType.Int16SB,
                  address: 1,
                  channelName: "Channel_1",
                  unit: "degC",
                },
                {
                  dataType: DataType.Int16SB,
                  address: 2,
                  channelName: "Channel_2",
                  unit: "Pa",
                },
              ],
            },
            {
              internalId: "123e4567-e89b-12d3-a456-426614174002",
              name: "Equipment-2",
              serverId: "2",
              pollRate: "1000",
              functionCode: ModbusBackendModel.FunctionCode.Holding,
              channels: [],
            },
          ],
        },
      },
    ];

    component.ngOnInit();

    component.list$.subscribe((value) => {
      expect(value).toEqual(devices);
      done();
    });
  });

  it("should return the correct tile label based on device state", () => {
    expect(component.getTileLabel(DeviceState.Ready)).toBe("READY");
    expect(component.getTileLabel(DeviceState.Running)).toBe("RECORDING");
    expect(component.getTileLabel(DeviceState.Error)).toBe("STOPPED");
    expect(component.getTileLabel(DeviceState.Publishing)).toBe("PUBLISHING");
  });

  it("should return the correct tile state based on device state", () => {
    expect(component.getTileState(DeviceState.Ready)).toBe(CardState.New);
    expect(component.getTileState(DeviceState.Running)).toBe(CardState.Active);
    expect(component.getTileState(DeviceState.Error)).toBe(CardState.Closed);
    expect(component.getTileState(DeviceState.Publishing)).toBe(
      CardState.Active,
    );
  });
});
