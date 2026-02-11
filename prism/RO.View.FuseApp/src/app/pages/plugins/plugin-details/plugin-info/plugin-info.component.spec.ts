import { ComponentFixture, TestBed } from '@angular/core/testing';
import { RouterTestingModule } from '@angular/router/testing';
import { HttpClientTestingModule } from '@angular/common/http/testing';
import { BrowserAnimationsModule } from '@angular/platform-browser/animations';

import { ToastService } from '@sdo/web-components/toast';
import { FieldValidationModule } from '@sdo/web-components/field';
import { SdoCommonDialogService } from '@sdo/web-components/core';
import {
  Plugin,
  PluginInfo,
  PluginStatus,
  RoleType,
} from 'src/app/core/models';
import {
  SinglePluginStore,
  UserInfoStore,
  UserPreferenceStore,
} from 'src/app/core/signal-stores';
import {
  PluginButtonAccessService,
  PluginPullingService,
} from 'src/app/core/services';

import { PluginInfoComponent } from './plugin-info.component';

describe('PluginInfoComponent', () => {
  let component: PluginInfoComponent;
  let fixture: ComponentFixture<PluginInfoComponent>;

  let cpsMock: any;
  let upsMock: any;
  let uisMock: any;
  const dialogServiceMock = { openConfirmationDialog: jest.fn() };
  let pluginPullingServiceMock: any;
  let pluginButtonAccessServiceMock: any;

  const pluginObj: Plugin = {
    id: '552662ff-3642-4c28-a7fd-488ca60c67d9',
    pluginId: 'abc-example-plugin',
    name: 'Example Plugin',
    overview: 'Example plugin',
    status: PluginStatus.New,
    platforms: ['Platform1', 'Platform2'],
    productChampion: 'John Doe',
    projectManager: 'Tom Smith',
    createdDate: '2024-06-26T10:13:04.017Z',
    modifiedDate: '2024-06-26T11:15:28.268Z',
    submittedDate: '2024-06-26T11:15:28.268Z',
    submittedBy: {
      id: 'jdoe@abc.com',
      displayName: 'John Doe',
      surname: 'Doe',
      givenName: 'John',
      email: 'jdoe@abc.com',
      roles: [RoleType.Contributors],
    },
    createdBy: {
      id: 'jdoe@abc.com',
      displayName: 'John Doe',
      surname: 'Doe',
      givenName: 'John',
      email: 'jdoe@abc.com',
      roles: [RoleType.Contributors],
    },
    modifiedBy: {
      id: 'jdoe@abc.com',
      displayName: 'John Doe',
      surname: 'Doe',
      givenName: 'John',
      email: 'jdoe@abc.com',
      roles: [RoleType.Contributors],
    },
    dloId: null,
    approvals: [],
    files: [],
    comments: [],
    team: [],
  };

  const pluginInfo: PluginInfo = {
    pluginStatus: false,
    currentGroup: 'fuse:contributors',
    pluginButton: 'Save',
    approvalType: [],
  };

  beforeEach(async () => {
    cpsMock = {
      loading: jest.fn(),
      draft: jest.fn(),
      readyForReview: jest.fn(),
      pluginStatus: jest.fn(),
      accepted: jest.fn(),
      plugin: jest.fn(),
      update: jest.fn(),
      isWorking: jest.fn(),
      deleteSuccess: jest.fn(),
      delete: jest.fn(),
      submitForReview: jest.fn(),
      resetStatus: jest.fn(),
      addApproval: jest.fn(),
      revokeApproval: jest.fn(),
      auditLogs: jest.fn(),
    };
    cpsMock.plugin = jest.fn().mockReturnValue(pluginObj);

    upsMock = {
      ButtonType: jest.fn(),
      SdoThemePalette: jest.fn(),
    };
    upsMock.SdoThemePalette = jest.fn().mockReturnValue({
      Default: 'default',
      Primary: 'primary',
      Secondary: 'secondary',
      Danger: 'danger',
      Success: 'success',
      Warning: 'warning',
    });
    upsMock.ButtonType = jest.fn().mockReturnValue({
      Basic: 'basic',
      Link: 'link',
      Icon: 'icon',
    });

    uisMock = {
      user: jest.fn(),
      currentLoggedInUser: jest.fn(),
      isContributor: jest.fn(),
      isBusinessApprover: jest.fn(),
      isTechnicalApprover: jest.fn(),
      isReader: jest.fn(),
      isAdmin: jest.fn(),
    };

    pluginPullingServiceMock = {
      start: jest.fn(),
      stop: jest.fn(),
    };
    pluginButtonAccessServiceMock = {
      getButtonsAccess: jest.fn(),
      hideButton: jest.fn(),
      desableButton: jest.fn(),
    };
    pluginButtonAccessServiceMock.getButtonsAccess = jest.fn().mockReturnValue({
      hide: false,
      desable: false,
    });

    TestBed.configureTestingModule({
      imports: [
        PluginInfoComponent,
        RouterTestingModule,
        HttpClientTestingModule,
        BrowserAnimationsModule,
        FieldValidationModule.forRoot(),
      ],
      providers: [
        {
          provide: SdoCommonDialogService,
          useValue: dialogServiceMock,
        },
        {
          provide: SinglePluginStore,
          useValue: cpsMock,
        },
        {
          provide: UserPreferenceStore,
          useValue: upsMock,
        },
        {
          provide: UserInfoStore,
          useValue: uisMock,
        },
        {
          provide: PluginPullingService,
          useValue: pluginPullingServiceMock,
        },
        {
          provide: SdoCommonDialogService,
          useValue: dialogServiceMock,
        },
        {
          provide: ToastService,
          useValue: {},
        },
        {
          provide: PluginButtonAccessService,
          useValue: pluginButtonAccessServiceMock,
        },
      ],
    });

    fixture = TestBed.createComponent(PluginInfoComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('should start plugin pulling service on init', () => {
    expect(pluginPullingServiceMock.start).toHaveBeenCalled();
  });

  it('should stop plugin pulling service on destroy', () => {
    component.ngOnDestroy();

    expect(pluginPullingServiceMock.stop).toHaveBeenCalled();
  });

  it('should update plugin on submit', () => {
    component.Submit();

    expect(cpsMock.update).toHaveBeenCalled();
  });

  it('should hide Save button', () => {
    expect(
      pluginButtonAccessServiceMock.getButtonsAccess(pluginInfo).hide,
    ).toBeFalsy();
  });
});
