import { waitForAsync, ComponentFixture, TestBed } from '@angular/core/testing';

import { UserAssistanceContentComponent } from './user-assistance-content.component';
import { AsyncLoaderModule } from '@sdo/web-components/async-loader';
import { IconModule } from '@sdo/web-components/icon';
import { DashboardDrawerModule } from '@sdo/web-components/layout';

describe('Dashboard.HeaderToolbar.HeaderToolbarItems.UserAssistance.UserAssistanceContent.UserAssistanceContentComponent', () => {
  let fixture: ComponentFixture<UserAssistanceContentComponent>;
  let instance: UserAssistanceContentComponent;

  beforeEach(waitForAsync(() => {
    TestBed.configureTestingModule({
      imports: [
        UserAssistanceContentComponent,
        DashboardDrawerModule,
        IconModule,
        AsyncLoaderModule,
      ],
    }).compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(UserAssistanceContentComponent);
    instance = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create component', () => {
    expect(instance).toBeTruthy();
  });
});
