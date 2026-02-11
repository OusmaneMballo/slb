import { ComponentFixture, TestBed } from '@angular/core/testing';
import {
  MAT_LEGACY_DIALOG_DATA as MAT_DIALOG_DATA,
  MatLegacyDialogRef as MatDialogRef,
} from '@angular/material/legacy-dialog';
import { RequestRoleComponent } from './request-role.component';
import { FieldValidationModule } from '@sdo/web-components/field';
import { HttpClient } from '@angular/common/http';
import { ToastService } from '@sdo/web-components/toast';
import { ActivatedRoute } from '@angular/router';

describe('RequestRoleComponent', () => {
  let component: RequestRoleComponent;
  let fixture: ComponentFixture<RequestRoleComponent>;

  const matDialogRefMock = {
    afterClosed: jest.fn(),
    close: jest.fn(),
  };

  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [RequestRoleComponent, FieldValidationModule.forRoot()],
      providers: [
        {
          provide: MatDialogRef,
          useValue: matDialogRefMock,
        },
        {
          provide: MAT_DIALOG_DATA,
          useValue: { title: '', userRoles: [] },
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
    fixture = TestBed.createComponent(RequestRoleComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
