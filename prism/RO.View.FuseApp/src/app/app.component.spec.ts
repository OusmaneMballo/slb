import { ComponentFixture, TestBed } from '@angular/core/testing';
import { ToastModule, ToastService } from '@sdo/web-components/toast';
import { ActivatedRoute, RouterModule } from '@angular/router';

import { AvatarComponent } from './core/components/avatar/avatar.component';
import { AppComponent } from './app.component';

describe('AppComponent', () => {
  let component: AppComponent;
  let fixture: ComponentFixture<AppComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AppComponent, AvatarComponent, ToastModule, RouterModule],
      providers: [
        ToastService,
        {
          provide: ActivatedRoute,
          useValue: {},
        },
      ],
    }).compileComponents();

    fixture = TestBed.createComponent(AppComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
