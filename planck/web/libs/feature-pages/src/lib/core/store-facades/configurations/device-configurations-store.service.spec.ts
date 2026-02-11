import { TestBed } from "@angular/core/testing";
import { Store } from "@ngrx/store";
import { BehaviorSubject } from "rxjs";

import { DeviceConfigurationsStoreFacade } from "./device-configurations.facade";
import { DeviceConfigurationsActions } from "../../store/index";

describe("Modbus.Core.StoreFacades.MappingConfigurationStoreService", () => {
  let service: DeviceConfigurationsStoreFacade;
  const store = {
    dispatch: jest.fn(),
    select: jest.fn(),
  };
  const selectSubject: BehaviorSubject<any> = new BehaviorSubject(undefined);

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        DeviceConfigurationsStoreFacade,
        {
          provide: Store,
          useValue: store,
        },
      ],
    });
    store.dispatch.mockReturnValueOnce(undefined);
    store.select.mockReturnValueOnce(selectSubject);
    service = TestBed.inject(DeviceConfigurationsStoreFacade);
  });

  it("should dispatch getDeviceConfigurations", () => {
    service.getConfigurationList();

    expect(store.dispatch).toHaveBeenCalledWith(
      DeviceConfigurationsActions.getDeviceConfigurations(),
    );
  });

  it("should dispatch createDeviceConfiguration", () => {
    const config = {
      id: "123",
      userName: "user1",
      title: "Test configuration",
      createdAt: new Date(),
      configuration: "Test configuration",
    };

    service.createDeviceConfiguration(config);

    expect(store.dispatch).toHaveBeenCalledWith(
      DeviceConfigurationsActions.createDeviceConfiguration({
        request: config,
      }),
    );
  });

  it("should dispatch updateDeviceConfiguration", () => {
    const config = {
      id: "123",
      userName: "user1",
      title: "Test configuration",
      createdAt: new Date(),
      configuration: "Test configuration",
    };
    service.updateDeviceConfiguration(config);

    expect(store.dispatch).toHaveBeenCalledWith(
      DeviceConfigurationsActions.updateDeviceConfiguration({
        request: config,
      }),
    );
  });

  it("should dispatch deleteDeviceConfiguration on deleteDeviceConfiguration call", () => {
    const config = {
      id: "123",
      userName: "user1",
      title: "Test configuration",
      createdAt: new Date(),
      configuration: "Test configuration",
    };
    service.deleteDeviceConfiguration(config);

    expect(store.dispatch).toHaveBeenCalledWith(
      DeviceConfigurationsActions.deleteDeviceConfiguration({
        deviceConfig: config,
      }),
    );
  });
});
