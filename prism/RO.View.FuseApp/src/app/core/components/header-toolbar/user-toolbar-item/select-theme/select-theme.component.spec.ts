import { waitForAsync, ComponentFixture, TestBed } from '@angular/core/testing';
import { HttpClient } from '@angular/common/http';
import { MatRadioModule } from '@angular/material/radio';
import { By } from '@angular/platform-browser';

import { of } from 'rxjs';

import { ThemeService } from '@sdo/web-components/core';

import { UserPreferenceService } from 'src/app/core/services/index';
import { UserPreferenceStore } from 'src/app/core/signal-stores/index';

import { SelectThemeComponent } from './select-theme.component';

describe('SelectThemeComponent', () => {
  let fixture: ComponentFixture<SelectThemeComponent>;
  let component: SelectThemeComponent;

  const userSettingsStoreServiceMock: any = {
    theme: of({}),
    setTheme: jest.fn(),
    setPreference: jest.fn(),
  };

  beforeEach(waitForAsync(() => {
    TestBed.configureTestingModule({
      imports: [MatRadioModule, SelectThemeComponent],
      providers: [
        {
          provide: UserPreferenceService,
          useValue: userSettingsStoreServiceMock,
        },
        {
          provide: ThemeService,
          useValue: {},
        },
        {
          provide: HttpClient,
          useValue: {},
        },
      ],
    }).compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(SelectThemeComponent);
    TestBed.inject(UserPreferenceStore);
    fixture.detectChanges();
    component = fixture.componentInstance;
  });

  it('should create settings', () => {
    expect(component).toBeTruthy();
  });

  xit('should switch theme', async () => {
    const lightButton = fixture.debugElement.query(
      By.css('sdo-radio-button[value="light"]'),
    ).nativeElement;
    await lightButton.click();
    fixture.detectChanges();

    expect(userSettingsStoreServiceMock.setPreference).toHaveBeenCalled();
  });
});
