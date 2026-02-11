import { ComponentFixture, TestBed } from '@angular/core/testing';

import { HttpClient } from '@angular/common/http';
import {
  MAT_LEGACY_DIALOG_DATA as MAT_DIALOG_DATA,
  MatLegacyDialogRef as MatDialogRef,
} from '@angular/material/legacy-dialog';
import { ActivatedRoute } from '@angular/router';
import { AddUserDialogSettings } from '../../models/add-user-dialog.model';
import { AddMemberComponent } from './add-member.component';
import { ToastService } from '@sdo/web-components/toast';
import { FieldValidationModule } from '@sdo/web-components/field';

describe('AddMemberComponent', () => {
  let component: AddMemberComponent;
  let fixture: ComponentFixture<AddMemberComponent>;

  const matDialogRefMock = {
    afterClosed: jest.fn(),
    close: jest.fn(),
  };

  const addMemberDialogSettingsMock: AddUserDialogSettings = {
    title: 'tests',
    submitButtonColor: 'red',
    submitButtonName: 'button',
    editMode: false,
    fieldDescriptors: [],
  };

  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [AddMemberComponent, FieldValidationModule.forRoot()],
      providers: [
        {
          provide: MatDialogRef,
          useValue: matDialogRefMock,
        },
        {
          provide: MAT_DIALOG_DATA,
          useValue: addMemberDialogSettingsMock,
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
    fixture = TestBed.createComponent(AddMemberComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
