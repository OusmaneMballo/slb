import { ComponentFixture, TestBed } from '@angular/core/testing';
import { ActivatedRoute, RouterModule } from '@angular/router';

import { IconModule } from '@sdo/web-components/icon';

import { RolesComponent } from './roles.component';
import { ToastService } from '@sdo/web-components/toast';
import { HttpClient } from '@angular/common/http';
import { SdoCommonDialogService } from '@sdo/web-components/core';

describe('RolesComponent', () => {
  let component: RolesComponent;
  let fixture: ComponentFixture<RolesComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [RolesComponent, RouterModule, IconModule],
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

    fixture = TestBed.createComponent(RolesComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
