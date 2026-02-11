import { NO_ERRORS_SCHEMA } from '@angular/core';
import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { UserAssistanceItemComponent } from './user-assistance-item.component';
import { MatIconModule } from '@angular/material/icon';
import { IconModule } from '@sdo/web-components/icon';
import { DashboardHeaderToolbarModule } from '@sdo/web-components/layout';

describe('Dashboard.HeaderToolbar.HeaderToolbarItems.UserAssistance.UserAssistanceItemComponent', () => {
  let fixture: ComponentFixture<UserAssistanceItemComponent>;
  let instance: UserAssistanceItemComponent;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      imports: [
        UserAssistanceItemComponent,
        MatIconModule,
        DashboardHeaderToolbarModule,
        IconModule,
      ],
      schemas: [NO_ERRORS_SCHEMA],
    }).compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(UserAssistanceItemComponent);
    instance = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create component', () => {
    expect(instance).toBeTruthy();
  });
});
