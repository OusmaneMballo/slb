import { ComponentFixture, TestBed } from '@angular/core/testing';
import { HttpClient } from '@angular/common/http';
import { ActivatedRoute } from '@angular/router';
import { ToastModule, ToastService } from '@sdo/web-components/toast';

import { SupportingFilesComponent } from './supporting-files.component';

describe('SupportingFilesComponent', () => {
  let component: SupportingFilesComponent;
  let fixture: ComponentFixture<SupportingFilesComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [SupportingFilesComponent, ToastModule],
      providers: [
        {
          provide: HttpClient,
          useValue: {},
        },
        {
          provide: ActivatedRoute,
          useValue: {},
        },
        ToastService,
      ],
    }).compileComponents();

    fixture = TestBed.createComponent(SupportingFilesComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
