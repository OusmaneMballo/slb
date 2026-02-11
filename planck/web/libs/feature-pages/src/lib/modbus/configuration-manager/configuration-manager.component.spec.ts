import { CommonModule } from "@angular/common";
import { HttpClientTestingModule } from "@angular/common/http/testing";
import { ComponentFixture, TestBed, waitForAsync } from "@angular/core/testing";
import { NoopAnimationsModule } from "@angular/platform-browser/animations";
import { ActivatedRoute, Router } from "@angular/router";
import { of } from "rxjs";

import { SdoCommonDialogService } from "@sdo/web-components/core";
import {
  JsonImportExportModule,
  JsonImportExportService,
} from "@sdo/web-components/json-import-export";
import { ToastService } from "@sdo/web-components/toast";

import { ConfigurationImportComponent } from "./configuration-import/configuration-import.component";
import { ConfigurationManagerComponent } from "./configuration-manager.component";
import { DeviceConfigurationsStoreFacade } from "../../core";
import { SharedModule } from "../../shared";

describe("ConfigurationManagerComponent", () => {
  let component: ConfigurationManagerComponent;
  let fixture: ComponentFixture<ConfigurationManagerComponent>;
  let routerMock: Partial<Router>;
  let activatedRouteMock: Partial<ActivatedRoute>;
  let dialogServiceMock: Partial<SdoCommonDialogService>;
  let deviceConfigurationsStoreFacadeMock: Partial<DeviceConfigurationsStoreFacade>;
  let jsonImportExportServiceMock: Partial<JsonImportExportService>;

  beforeEach(waitForAsync(() => {
    routerMock = {
      navigate: jest.fn(),
    };
    activatedRouteMock = {};
    dialogServiceMock = {
      openConfirmationDialog: jest.fn(),
    };
    deviceConfigurationsStoreFacadeMock = {
      getConfigurationList: jest.fn().mockReturnValue(of([])),
      deleteDeviceConfiguration: jest.fn(),
      createDeviceConfiguration: jest.fn(),
    };
    jsonImportExportServiceMock = {
      export: jest.fn(),
    };

    TestBed.configureTestingModule({
      declarations: [
        ConfigurationManagerComponent,
        ConfigurationImportComponent,
      ],
      providers: [
        { provide: Router, useValue: routerMock },
        { provide: ActivatedRoute, useValue: activatedRouteMock },
        { provide: SdoCommonDialogService, useValue: dialogServiceMock },
        {
          provide: DeviceConfigurationsStoreFacade,
          useValue: deviceConfigurationsStoreFacadeMock,
        },
        {
          provide: JsonImportExportService,
          useValue: jsonImportExportServiceMock,
        },
        {
          provide: ToastService,
          useValue: {},
        },
      ],
      imports: [
        SharedModule,
        CommonModule,
        JsonImportExportModule,
        HttpClientTestingModule,
        NoopAnimationsModule,
      ],
    }).compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(ConfigurationManagerComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it("should create", () => {
    expect(component).toBeTruthy();
  });

  it("should open confirmation dialog on import file", () => {
    const configuration = { title: "Test Configuration" };
    const dialogSpy = jest.spyOn(dialogServiceMock, "openConfirmationDialog");

    component.onImport(configuration);

    expect(dialogSpy).toHaveBeenCalled();
  });
});
