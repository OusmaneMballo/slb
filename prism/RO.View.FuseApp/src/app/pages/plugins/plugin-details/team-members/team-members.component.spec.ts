import { ComponentFixture, TestBed } from '@angular/core/testing';

import { TeamMembersComponent } from './team-members.component';
import { HttpClient } from '@angular/common/http';
import { ActivatedRoute } from '@angular/router';
import { ToastService } from '@sdo/web-components/toast';
import { SdoCommonDialogService } from '@sdo/web-components/core';

describe('TeamMembersComponent', () => {
  let component: TeamMembersComponent;
  let fixture: ComponentFixture<TeamMembersComponent>;

  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [TeamMembersComponent],
      providers: [
        ToastService,
        {
          provide: HttpClient,
          useValue: {},
        },
        {
          provide: ActivatedRoute,
          useValue: {},
        },
        {
          provide: SdoCommonDialogService,
          useValue: {},
        },
      ],
    });
    fixture = TestBed.createComponent(TeamMembersComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
