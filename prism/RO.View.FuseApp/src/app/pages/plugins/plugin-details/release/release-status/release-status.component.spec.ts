import { ComponentFixture, TestBed } from '@angular/core/testing';

import { SingleBuildStore } from 'src/app/core/signal-stores/index';

import { ReleaseStatusComponent } from './release-status.component';
import { ReleaseStatus } from 'src/app/core/models';

describe('ReleaseStatusComponent', () => {
  let component: ReleaseStatusComponent;
  let fixture: ComponentFixture<ReleaseStatusComponent>;

  let sbsMock: any;

  beforeEach(() => {
    sbsMock = {
      build: jest.fn(),
      isWorking: jest.fn(),
    };
    sbsMock.build = jest.fn().mockReturnValue({
      releaseStatus: ReleaseStatus.New,
      approvals: [],
    });
  });

  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [ReleaseStatusComponent],
      providers: [
        {
          provide: SingleBuildStore,
          useValue: sbsMock,
        },
      ],
    });
    fixture = TestBed.createComponent(ReleaseStatusComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
