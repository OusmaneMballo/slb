import { ComponentFixture, TestBed } from '@angular/core/testing';

import { UserDialogComponent } from './user-dialog.component';
import { AddUserDialogSettings } from '../../models/add-user-dialog.model';
import {
  MAT_LEGACY_DIALOG_DATA as MAT_DIALOG_DATA,
  MatLegacyDialogRef as MatDialogRef,
} from '@angular/material/legacy-dialog';
import { HttpClient } from '@angular/common/http';
import { ActivatedRoute } from '@angular/router';
import { ToastService } from '@sdo/web-components/toast';
import { FieldValidationModule } from '@sdo/web-components/field';

describe('UserDialogComponent', () => {
  let component: UserDialogComponent;
  let fixture: ComponentFixture<UserDialogComponent>;

  const addRoleDialogSettingsMock: AddUserDialogSettings = {
    title: 'tests',
    submitButtonColor: 'red',
    submitButtonName: 'button',
    editMode: false,
    fieldDescriptors: [],
  };

  const matDialogRefMock = {
    afterClosed: jest.fn(),
    close: jest.fn(),
  };

  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [UserDialogComponent, FieldValidationModule.forRoot()],
      providers: [
        {
          provide: MatDialogRef,
          useValue: matDialogRefMock,
        },
        {
          provide: MAT_DIALOG_DATA,
          useValue: addRoleDialogSettingsMock,
        },
        {
          provide: HttpClient,
          useValue: {},
        },
        ToastService,
        {
          provide: HttpClient,
          useValue: {},
        },
        {
          provide: ActivatedRoute,
          useValue: {},
        },
      ],
    });
    fixture = TestBed.createComponent(UserDialogComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
