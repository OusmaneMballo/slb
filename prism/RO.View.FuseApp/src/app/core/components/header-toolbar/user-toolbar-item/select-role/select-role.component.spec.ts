import { async, ComponentFixture, TestBed } from '@angular/core/testing';
import { HttpClient } from '@angular/common/http';

import { FieldModule } from '@sdo/web-components/field';
import { SelectRoleComponent } from './select-role.component';
import { ToastModule, ToastService } from '@sdo/web-components/toast';

describe('AppShellRig.Layout.HeaderToolbar.HeaderToolbarItems.Settings.SelectLocale.SelectRoleComponent', () => {
  let fixture: ComponentFixture<SelectRoleComponent>;

  let localeSwitch: SelectRoleComponent;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      imports: [SelectRoleComponent, FieldModule, ToastModule],
      providers: [
        {
          provide: HttpClient,
          useValue: {},
        },
        ToastService,
      ],
    }).compileComponents();
  }));

  beforeEach(async () => {
    fixture = TestBed.createComponent(SelectRoleComponent);

    fixture.detectChanges();
    localeSwitch = fixture.componentInstance;
  });

  it('should create settings', () => {
    expect(localeSwitch).toBeTruthy();
  });
});
