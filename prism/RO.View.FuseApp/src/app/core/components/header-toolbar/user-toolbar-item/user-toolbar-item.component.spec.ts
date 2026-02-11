import { ComponentFixture, TestBed } from '@angular/core/testing';

import { UserToolbarItemComponent } from './user-toolbar-item.component';
import { IconModule } from '@sdo/web-components/icon';
import { DashboardHeaderToolbarModule } from '@sdo/web-components/layout';
import { AvatarComponent } from '../../avatar/avatar.component';

describe('UserToolbarItemComponent', () => {
  let component: UserToolbarItemComponent;
  let fixture: ComponentFixture<UserToolbarItemComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [
        AvatarComponent,
        UserToolbarItemComponent,
        DashboardHeaderToolbarModule,
        IconModule,
      ],
    }).compileComponents();

    fixture = TestBed.createComponent(UserToolbarItemComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
