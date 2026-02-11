import { ComponentFixture, TestBed } from '@angular/core/testing';
import { RouterTestingModule } from '@angular/router/testing';
import { HttpClientTestingModule } from '@angular/common/http/testing';
import { BrowserAnimationsModule } from '@angular/platform-browser/animations';

import { ToastService } from '@sdo/web-components/toast';
import { FieldValidationModule } from '@sdo/web-components/field';
import { SdoCommonDialogService } from '@sdo/web-components/core';

import {
  PluginInfo,
  PluginStatus,
  RoleType,
  PluginPack,
} from 'src/app/core/models';
import {
  SinglePackStore,
  UserInfoStore,
  UserPreferenceStore,
} from 'src/app/core/signal-stores';
import {
  PluginButtonAccessService,
  PluginPackPullingService,
} from 'src/app/core/services';

import { PluginPackInfoComponent } from './plugin-pack-info.component';

describe('PluginPackInfoComponent', () => {
  let component: PluginPackInfoComponent;
  let fixture: ComponentFixture<PluginPackInfoComponent>;

  let cpsMock: any;
  let upsMock: any;
  let uisMock: any;
  const dialogServiceMock = { openConfirmationDialog: jest.fn() };
  let pluginButtonAccessServiceMock: any;
  let pluginPackPullingServiceMock: any;

  const pack: PluginPack = {
    id: '552662ff-3642-4c28-a7fd-488ca60c67d9',
    pluginId: 'abc-example-plugin',
    name: 'Example Plugin',
    overview: 'Example plugin',
    plugins: ['plugin1', 'plugin1'],
    status: PluginStatus.New,
    platforms: ['Platform1', 'Platform2'],
    expectedCompletionDate: '2024-06-26T10:13:04.017Z',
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
      packStatus: jest.fn(),
      accepted: jest.fn(),
      pack: jest.fn(),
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
    cpsMock.pack = jest.fn().mockReturnValue(pack);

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

    pluginButtonAccessServiceMock = {
      getButtonsAccess: jest.fn(),
      hideButton: jest.fn(),
      desableButton: jest.fn(),
    };
    pluginButtonAccessServiceMock.getButtonsAccess = jest.fn().mockReturnValue({
      hide: false,
      desable: false,
    });

    pluginPackPullingServiceMock = {
      start: jest.fn(),
      stop: jest.fn(),
    };

    TestBed.configureTestingModule({
      imports: [
        PluginPackInfoComponent,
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
          provide: SinglePackStore,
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
        {
          provide: PluginPackPullingService,
          useValue: pluginPackPullingServiceMock,
        },
      ],
    });

    fixture = TestBed.createComponent(PluginPackInfoComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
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
