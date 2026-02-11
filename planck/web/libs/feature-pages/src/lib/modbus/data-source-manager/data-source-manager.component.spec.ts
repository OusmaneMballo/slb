import { CUSTOM_ELEMENTS_SCHEMA } from "@angular/core";
import { ComponentFixture, TestBed } from "@angular/core/testing";
import { MatButtonToggleModule } from "@angular/material/button-toggle";
import { MatDialog } from "@angular/material/dialog";
import { MatLegacyDialogModule } from "@angular/material/legacy-dialog";
import { ActivatedRoute, Router } from "@angular/router";
import { RouterTestingModule } from "@angular/router/testing";
import { Store } from "@ngrx/store";
import { of } from "rxjs";

import { SdoCommonDialogService } from "@sdo/web-components/core";
import {
  JsonImportExportModule,
  JsonImportExportService,
} from "@sdo/web-components/json-import-export";

import { DataSourceManagerComponent } from "./data-source-manager.component";
import {
  DeviceConfigurationsStoreFacade,
  ModbusBackendModel,
  ModbusStoreFacade,
  DevicesCheckerService,
} from "../../core";

describe("DataSourceManagerComponent", () => {
  let component: DataSourceManagerComponent;
  let fixture: ComponentFixture<DataSourceManagerComponent>;
  let modbusFacade: ModbusStoreFacade;
  let dialogService: SdoCommonDialogService;
  let router: Router;
  let activatedRoute: ActivatedRoute;
  let deviceConfigurationsStoreFacadeMock: Partial<DeviceConfigurationsStoreFacade>;
  let jsonImportExportServiceMock: Partial<JsonImportExportService>;
  let devicesCheckerServiceMock: any;
  let matDialogMock: any;
  let store: any;
  let activatedRouteMock: Partial<ActivatedRoute>;

  beforeEach(() => {
    matDialogMock = {
      open: jest.fn(),
    };

    store = {
      dispatch: jest.fn(),
      select: jest.fn(),
    };

    activatedRouteMock = {};
    deviceConfigurationsStoreFacadeMock = {
      getConfigurationList: jest.fn().mockReturnValue(of([])),
      deleteDeviceConfiguration: jest.fn(),
      createDeviceConfiguration: jest.fn(),
    };

    jsonImportExportServiceMock = {
      export: jest.fn(),
    };

    devicesCheckerServiceMock = {
      checkDeviceConfiguration: jest.fn(),
    };
  });

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [
        RouterTestingModule,
        MatLegacyDialogModule,
        JsonImportExportModule,
        MatButtonToggleModule,
      ],
      declarations: [DataSourceManagerComponent],
      providers: [
        ModbusStoreFacade,
        SdoCommonDialogService,
        {
          provide: ActivatedRoute,
          useValue: { snapshot: { data: {} } },
        },
        {
          provide: Store,
          useValue: store,
        },
        {
          provide: ActivatedRoute,
          useValue: activatedRouteMock,
        },
        {
          provide: MatDialog,
          useValue: matDialogMock,
        },
        {
          provide: DeviceConfigurationsStoreFacade,
          useValue: deviceConfigurationsStoreFacadeMock,
        },
        {
          provide: JsonImportExportService,
          useValue: jsonImportExportServiceMock,
        },
        {
          provide: DevicesCheckerService,
          useValue: devicesCheckerServiceMock,
        },
      ],
      schemas: [CUSTOM_ELEMENTS_SCHEMA],
    }).compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(DataSourceManagerComponent);
    component = fixture.componentInstance;
    modbusFacade = TestBed.inject(ModbusStoreFacade);
    dialogService = TestBed.inject(SdoCommonDialogService);
    router = TestBed.inject(Router);
    activatedRoute = TestBed.inject(ActivatedRoute);
  });

  it("should create", () => {
    expect(component).toBeTruthy();
  });

  it("should remove selected configurations", () => {
    const config1: ModbusBackendModel.DeviceConfiguration = {
      id: "1",
      title: "Config 1",
      userName: "john.doe",
      createdAt: new Date(),
      configuration: "",
    };
    const config2: ModbusBackendModel.DeviceConfiguration = {
      id: "2",
      title: "Config 2",
      userName: "john.doe",
      createdAt: new Date(),
      configuration: "",
    };
    component.selectedConfigurations = [config1, config2];

    component.removeSelectedConfigurations();

    expect(
      deviceConfigurationsStoreFacadeMock.deleteDeviceConfiguration,
    ).toHaveBeenCalledWith(config1);

    expect(
      deviceConfigurationsStoreFacadeMock.deleteDeviceConfiguration,
    ).toHaveBeenCalledWith(config2);
  });
});
