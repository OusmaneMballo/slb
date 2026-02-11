import { ComponentFixture, TestBed } from '@angular/core/testing';

import {
  MAT_LEGACY_DIALOG_DATA as MAT_DIALOG_DATA,
  MatLegacyDialogRef as MatDialogRef,
} from '@angular/material/legacy-dialog';

import { CommentsDialogComponent } from './comments-dialog.component';

describe('CommentsComponent', () => {
  let component: CommentsDialogComponent;
  let fixture: ComponentFixture<CommentsDialogComponent>;

  const matDialogRefMock = {
    afterClosed: jest.fn(),
    close: jest.fn(),
  };

  const commentDialogSettingsMock = {
    title: 'tests',
    submitButtonColor: 'red',
    submitButtonName: 'button',
  };

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CommentsDialogComponent],
      providers: [
        {
          provide: MatDialogRef,
          useValue: matDialogRefMock,
        },
        {
          provide: MAT_DIALOG_DATA,
          useValue: commentDialogSettingsMock,
        },
      ],
    }).compileComponents();

    fixture = TestBed.createComponent(CommentsDialogComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
