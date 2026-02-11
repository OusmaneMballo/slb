import { TestBed } from "@angular/core/testing";
import { Store } from "@ngrx/store";
import { BehaviorSubject } from "rxjs";

import { ModbusStoreFacade } from "./modbus.facade";
import { ModbusBackendModel } from "../../models";
import { DevicesCheckerService } from "../../services";
import { ModbusAcquisitionActions } from "../../store";

describe("Modbus.Core.StoreFacades.ModbusStoreFacade", () => {
  let service: ModbusStoreFacade;
  let devicesCheckerServiceMock: any;

  const store = {
    dispatch: jest.fn(),
    select: jest.fn(),
  };

  const selectSubject: BehaviorSubject<any> = new BehaviorSubject(undefined);

  beforeEach(() => {
    devicesCheckerServiceMock = {
      checkDeviceConfiguration: jest.fn(),
    };
  });

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        ModbusStoreFacade,
        {
          provide: Store,
          useValue: store,
        },
        {
          provide: DevicesCheckerService,
          useValue: devicesCheckerServiceMock,
        },
      ],
    });
    store.dispatch.mockReturnValueOnce(undefined);
    store.select.mockReturnValueOnce(selectSubject);
    service = TestBed.inject(ModbusStoreFacade);
  });

  it("should dispatch getDevices action", () => {
    service.getAllDevices();

    expect(store.dispatch).toHaveBeenCalledWith(
      ModbusAcquisitionActions.getDevices(),
    );
  });

  it("should dispatch createDevice action", () => {
    const request: ModbusBackendModel.CreateDeviceRequest = {
      name: "My Device",
      tcpIpAddress: "127.0.0.1",
      port: 502,
    };
    service.createDevice(request);

    expect(store.dispatch).toHaveBeenCalledWith(
      ModbusAcquisitionActions.createDevice({ data: request }),
    );
  });

  it("should dispatch startAcquisition action", () => {
    const deviceId = "1234";
    service.startAcquisition(deviceId);

    const startRequest: ModbusBackendModel.StartRequest = {
      DeviceId: deviceId,
    };

    expect(store.dispatch).toHaveBeenCalledWith(
      ModbusAcquisitionActions.startAcquisition({ data: startRequest }),
    );
  });

  it("should dispatch stopAcquisition action", () => {
    const deviceId = "1234";
    service.stopAcquisition(deviceId);

    const stopRequest: ModbusBackendModel.StopRequest = {
      DeviceId: deviceId,
    };

    expect(store.dispatch).toHaveBeenCalledWith(
      ModbusAcquisitionActions.stopAcquisition({ data: stopRequest }),
    );
  });
});
