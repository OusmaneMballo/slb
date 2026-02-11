import { TestBed } from '@angular/core/testing';
import { HttpClient } from '@angular/common/http';
import { ActivatedRoute } from '@angular/router';

import { of } from 'rxjs';

import { Build } from '../../models';
import { BuildService, NotificationService } from '../../services';
import { SingleBuildStore } from './single-build.store';

describe('SingleBuildStore', () => {
  let buildServiceMock: any;
  let notificationServiceMock: any;
  const buildMock: Build = {
    id: '123',
    pluginId: 'slb-acquisition-modbus',
    name: '',
    version: '',
    shortDescription: '',
    fullDescription: '',
    icon: '',
    tags: [],
    buildId: '',
    buildNumber: '',
    sourceBranch: '',
    sourceVersion: '',
    manifest: '',
    buildUrl: '',
    packageUrl: '',
    buildType: '',
    releaseStatus: '',
    createdDate: undefined,
    createdBy: undefined,
    modifiedBy: undefined,
    modifiedDate: undefined,
    sourceVersionMessage: undefined,
    commitUrl: undefined,
    approvals: [],
    promotedToReleaseBy: undefined,
    promotedToReleaseDate: undefined,
    submittedForReviewBy: undefined,
    submittedForReviewDate: undefined,
    submittedToStoreBy: undefined,
    submittedToStoreDate: undefined,
    isArchived: false,
    isHidden: false,
  };

  beforeEach(() => {
    buildServiceMock = {
      getBuildById: jest.fn(),
    };

    notificationServiceMock = {};
  });

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      providers: [
        {
          provide: BuildService,
          useValue: buildServiceMock,
        },
        {
          provide: NotificationService,
          useValue: notificationServiceMock,
        },
        {
          provide: HttpClient,
          useValue: {},
        },
        {
          provide: ActivatedRoute,
          useValue: {},
        },
      ],
    });
  });

  it('BuildService find the plugin', () => {
    buildServiceMock.getBuildById.mockImplementation(() => {
      return of(buildMock);
    });

    const myStore = TestBed.inject(SingleBuildStore);
    myStore.getBuildById('123');

    expect(buildServiceMock.getBuildById).toHaveBeenCalled();
    const build = myStore.build();

    expect(build.id).toBe('123');
  });

  it('BuildService did not find the plugin', () => {
    buildServiceMock.getBuildById.mockImplementation(() => {
      return of(undefined);
    });

    const myStore = TestBed.inject(SingleBuildStore);
    myStore.getBuildById('123');

    expect(myStore.build()).toBeUndefined();
  });
});
