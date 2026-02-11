import { ComponentFixture, TestBed } from '@angular/core/testing';
import { HttpClient } from '@angular/common/http';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';

import { DashboardDrawerModule } from '@sdo/web-components/layout';

import { AvatarComponent } from 'src/app/core/components/avatar/avatar.component';
import { UserInfoStore } from 'src/app/core/signal-stores/index';

import { SelectThemeComponent } from '../select-theme/select-theme.component';

import { UserInfoComponent } from './user-info.component';

describe('UserInfoComponent', () => {
  let component: UserInfoComponent;
  let fixture: ComponentFixture<UserInfoComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [
        UserInfoComponent,
        DashboardDrawerModule,
        MatButtonModule,
        MatIconModule,
        AvatarComponent,
        SelectThemeComponent,
      ],
      providers: [
        UserInfoStore,
        {
          provide: HttpClient,
          useValue: {},
        },
      ],
    }).compileComponents();

    fixture = TestBed.createComponent(UserInfoComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();

    TestBed.inject(UserInfoStore);
  });

  xit('should create', () => {
    expect(component).toBeTruthy();
  });
});
