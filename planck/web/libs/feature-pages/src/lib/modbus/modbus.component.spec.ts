import { NO_ERRORS_SCHEMA } from "@angular/core";
import { ComponentFixture, TestBed, waitForAsync } from "@angular/core/testing";
import { BehaviorSubject, of as observableOf } from "rxjs";

import { SdoCommonDialogService } from "@sdo/web-components/core";

import { ModbusComponent } from "./modbus.component";
import { CoreService, ModbusStoreFacade } from "../core";
import { DataType, DeviceState, FunctionCode } from "../core/models/modbus";
import { assertDeepEqual, TestScheduler } from "../spec-utils";

describe("Modbus.Component", () => {
  let fixture: ComponentFixture<ModbusComponent>;
  let instance: ModbusComponent;
  let testScheduler: TestScheduler;
  let isWellActive$: BehaviorSubject<boolean>;
  let coreServiceMock: any;
  let modbusFacadeMock: any;
  let dialogServiceMock: SdoCommonDialogService;

  const createDeviceResponse = {
    Device: {
      Id: "1",
      IpAddress: "127.0.0.1",
      PortNumber: 502,
      state: 0,
    },
  };
  const devices = [
    {
      name: "Device-1",
      id: "ad3f1642-f2d4-44a2-aa8d-67d42f307aa0",
      ipAddress: "127.0.0.1",
      portNumber: 502,
      state: DeviceState.Publishing,
      configuration: {
        equipments: [
          {
            name: "Equipment-1",
            serverId: "1",
            pollRate: "1000",
            functionCode: FunctionCode.Holding,
            channels: [
              {
                dataType: DataType.Int16SB,
                address: "1",
                channelName: "Channel_1",
                unit: "degC",
              },
              {
                dataType: DataType.Int16SB,
                address: "2",
                channelName: "Channel_2",
                unit: "Pa",
              },
            ],
          },
          {
            name: "Equipment-2",
            serverId: "2",
            pollRate: "1000",
            functionCode: FunctionCode.Holding,
            channels: [],
          },
        ],
      },
    },
  ];

  beforeEach(waitForAsync(() => {
    isWellActive$ = new BehaviorSubject(true);
    coreServiceMock = {
      isWellActive$: jest.fn(),
    };

    coreServiceMock.isWellActive$ = isWellActive$;
    modbusFacadeMock = {
      createDevice: jest.fn(),
      getAllDevices: jest.fn(),
    };

    modbusFacadeMock.createDevice.mockImplementation(() => {
      return observableOf(createDeviceResponse);
    });
    modbusFacadeMock.getAllDevices.mockImplementation(() => {
      return observableOf([]);
    });

    TestBed.configureTestingModule({
      declarations: [ModbusComponent],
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
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(ModbusComponent);
    instance = fixture.componentInstance;
    testScheduler = new TestScheduler(assertDeepEqual);

    fixture.detectChanges();
  });

  it("should be created", () => {
    expect(instance).toBeTruthy();
  });

  describe("isWellActive$", () => {
    it("should be observable of true if well is active", () => {
      testScheduler.run((helpers) => {
        isWellActive$.next(true);

        helpers.expectObservable(instance.isWellActive$).toBe("a", { a: true });
      });
    });

    it("should be observable of false if well is not active", () => {
      testScheduler.run((helpers) => {
        isWellActive$.next(false);

        helpers
          .expectObservable(instance.isWellActive$)
          .toBe("a", { a: false });
      });
    });
  });

  it("should create device", () => {
    setTimeout(() => {
      expect(modbusFacadeMock.createDevice).toBeCalled();
      expect(modbusFacadeMock.createDevice).toBeTruthy();
    }, 1000);
  });
});
