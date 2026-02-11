import { ComponentFixture, TestBed } from '@angular/core/testing';
import { ReleaseInfoComponent } from './release-info.component';
import {
  BuildsStore,
  SingleBuildStore,
  UserInfoStore,
} from 'src/app/core/signal-stores';
import { BehaviorSubject } from 'rxjs';
import { ActivatedRoute, ParamMap, convertToParamMap } from '@angular/router';
import { SdoCommonDialogService } from '@sdo/web-components/core';
import { BuildPullingService } from 'src/app/core/services';
import { Build, RoleType } from 'src/app/core/models';
import { FieldValidationModule } from '@sdo/web-components/field';
import { BrowserAnimationsModule } from '@angular/platform-browser/animations';

describe('ReleaseInfoComponent', () => {
  let component: ReleaseInfoComponent;
  let fixture: ComponentFixture<ReleaseInfoComponent>;

  let sbsMock: any;
  let bsMock: any;
  let uisMock: any;
  let buildPullingServiceMock: any;
  let dialogServiceMock: SdoCommonDialogService;

  const buildObj: Build = {
    pluginId: 'example-plugin',
    name: 'ExamplePlugin',
    version: '1.0.0',
    shortDescription: 'A sample plugin for demonstration purposes.',
    fullDescription:
      'This is a longer description of what the ExamplePlugin does and how it can be used.',
    icon: 'https://example.com/icon.png',
    deploymentTargets: ['exampleTarget:1.0.0'],
    tags: ['sample', 'demo', 'plugin'],
    buildId: '123456',
    buildNumber: '1.0.0.0',
    sourceBranch: 'main',
    sourceVersion: 'abcdef1234567890',
    sourceVersionMessage: 'Initial commit',
    manifest: '{}',
    commitUrl: 'https://example.com/repo/commit/abcdef1234567890',
    buildUrl: 'https://example.com/builds/123456',
    packageUrl: 'https://example.com/packages/example-plugin-1.0.0.pkg',
    approvals: null,
    buildType: 'Release',
    releaseStatus: 'Pending',
    createdDate: '2023-01-01T00:00:00.000Z',
    createdBy: {
      id: 'user@example.com',
      displayName: 'Example User',
      surname: 'User',
      givenName: 'Example',
      email: 'user@example.com',
      roles: [RoleType.Contributors],
    },
    promotedToReleaseBy: null,
    promotedToReleaseDate: null,
    submittedForReviewBy: null,
    submittedForReviewDate: null,
    submittedToStoreBy: null,
    submittedToStoreDate: null,
    modifiedDate: '2023-01-01T00:00:00.000Z',
    modifiedBy: {
      id: 'user@example.com',
      displayName: 'Example User',
      surname: 'User',
      givenName: 'Example',
      email: 'user@example.com',
      roles: [RoleType.Contributors],
    },
    id: 'uuid-1234-5678-9012',
    isArchived: false,
    isHidden: false,
  };
  const paramMap$: BehaviorSubject<ParamMap> = new BehaviorSubject(
    convertToParamMap({
      buildId: 'ad3f1642-f2d4-44a2-aa8d-67d42f307aa0',
    }),
  );

  // Mock ActivatedRoute with a paramMap observable
  const activatedRouteMock = {
    paramMap: paramMap$.asObservable(),
  };
  beforeEach(() => {
    sbsMock = {
      isWorking: jest.fn(),
      releaseStatusNew: jest.fn(),
      releaseStatusPendingRelease: jest.fn(),
      releaseStatusAvailableInStore: jest.fn(),
      build: jest.fn(),
      getBuildById: jest.fn(),
      update: jest.fn(),
      submitBuildForReview: jest.fn(),
      submitBuildForStore: jest.fn(),
      revokeApproval: jest.fn(),
      addApproval: jest.fn(),
      auditLogs: jest.fn(),
    };

    sbsMock.build = jest.fn().mockReturnValue(buildObj);
    bsMock = {
      updateManyBuildsToArchive: jest.fn(),
      loadReleaseBuilds: jest.fn(),
    };
    uisMock = {
      user: jest.fn(),
      isContributor: jest.fn(),
      isQA: jest.fn(),
      isDeploymentEngineer: jest.fn(),
    };
    buildPullingServiceMock = {
      start: jest.fn(),
      stop: jest.fn(),
    };

    TestBed.configureTestingModule({
      imports: [
        ReleaseInfoComponent,
        FieldValidationModule.forRoot(),
        BrowserAnimationsModule,
      ],
      providers: [
        {
          provide: SingleBuildStore,
          useValue: sbsMock,
        },
        {
          provide: BuildsStore,
          useValue: bsMock,
        },
        {
          provide: UserInfoStore,
          useValue: uisMock,
        },
        {
          provide: BuildPullingService,
          useValue: buildPullingServiceMock,
        },
        {
          provide: ActivatedRoute,
          useValue: activatedRouteMock,
        },
        {
          provide: SdoCommonDialogService,
          useValue: dialogServiceMock,
        },
      ],
    });

    fixture = TestBed.createComponent(ReleaseInfoComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
