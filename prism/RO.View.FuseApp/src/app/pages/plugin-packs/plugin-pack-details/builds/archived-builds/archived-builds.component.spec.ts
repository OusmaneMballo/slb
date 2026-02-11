import { ComponentFixture, TestBed } from '@angular/core/testing';
import { HttpClient } from '@angular/common/http';
import { ActivatedRoute } from '@angular/router';
import { NoopAnimationsModule } from '@angular/platform-browser/animations';

import { ToastService } from '@sdo/web-components/toast';
import {
  CommonDialogModule,
  SdoCommonDialogService,
} from '@sdo/web-components/core';

import { ArchivedBuildsComponent } from './archived-builds.component';

describe('ArchivedBuildsComponent', () => {
  let component: ArchivedBuildsComponent;
  let fixture: ComponentFixture<ArchivedBuildsComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [
        ArchivedBuildsComponent,
        CommonDialogModule,
        NoopAnimationsModule,
      ],
      providers: [
        ToastService,
        {
          provide: ActivatedRoute,
          useValue: {},
        },
        {
          provide: HttpClient,
          useValue: {},
        },
        {
          provide: SdoCommonDialogService,
          useValue: {},
        },
      ],
    }).compileComponents();

    fixture = TestBed.createComponent(ArchivedBuildsComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
