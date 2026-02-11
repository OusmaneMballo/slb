import { HttpClient } from '@angular/common/http';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { NoopAnimationsModule } from '@angular/platform-browser/animations';
import { ActivatedRoute, RouterModule } from '@angular/router';
import {
  CommonDialogModule,
  SdoCommonDialogService,
} from '@sdo/web-components/core';
import { ToastService } from '@sdo/web-components/toast';

import { PlatformReleasesComponent } from './platform-releases.component';

describe('PlatformReleasesComponent', () => {
  let component: PlatformReleasesComponent;
  let fixture: ComponentFixture<PlatformReleasesComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [
        CommonDialogModule,
        PlatformReleasesComponent,
        NoopAnimationsModule,
        RouterModule,
      ],
      providers: [
        ToastService,
        {
          provide: HttpClient,
          useValue: {},
        },
        {
          provide: ActivatedRoute,
          useValue: {},
        },
        {
          provide: SdoCommonDialogService,
          useValue: {},
        },
      ],
    }).compileComponents();

    fixture = TestBed.createComponent(PlatformReleasesComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
