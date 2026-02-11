import { ComponentFixture, TestBed } from '@angular/core/testing';
import { HttpClientModule } from '@angular/common/http';
import { ActivatedRoute } from '@angular/router';

import { ToastService } from '@sdo/web-components/toast';
import {
  CommonDialogModule,
  SdoCommonDialogService,
} from '@sdo/web-components/core';

import { ReleaseComponent } from './release.component';
import { NoopAnimationsModule } from '@angular/platform-browser/animations';

describe('ReleaseComponent', () => {
  let component: ReleaseComponent;
  let fixture: ComponentFixture<ReleaseComponent>;

  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [
        CommonDialogModule,
        HttpClientModule,
        ReleaseComponent,
        NoopAnimationsModule,
      ],
      providers: [
        ToastService,
        {
          provide: SdoCommonDialogService,
          useValue: {},
        },
        {
          provide: ActivatedRoute,
          useValue: {},
        },
      ],
    });
    fixture = TestBed.createComponent(ReleaseComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
