import { ComponentFixture, TestBed } from '@angular/core/testing';
import { HttpClient } from '@angular/common/http';
import { ActivatedRoute, RouterModule } from '@angular/router';
import { NoopAnimationsModule } from '@angular/platform-browser/animations';
import {
  CommonDialogModule,
  SdoCommonDialogService,
} from '@sdo/web-components/core';
import { ToastService } from '@sdo/web-components/toast';

import { BuildsComponent } from './builds.component';

describe('BuildsComponent', () => {
  let component: BuildsComponent;
  let fixture: ComponentFixture<BuildsComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [
        CommonDialogModule,
        BuildsComponent,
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

    fixture = TestBed.createComponent(BuildsComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
