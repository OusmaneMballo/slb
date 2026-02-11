import { ComponentFixture, TestBed } from '@angular/core/testing';
import { HttpClient } from '@angular/common/http';
import { ActivatedRoute } from '@angular/router';
import { NoopAnimationsModule } from '@angular/platform-browser/animations';

import { ToastModule, ToastService } from '@sdo/web-components/toast';
import { FieldValidationModule } from '@sdo/web-components/field';

import { NewPluginPackComponent } from './new-plugin-pack.component';

describe('NewPluginPackComponent', () => {
  let component: NewPluginPackComponent;
  let fixture: ComponentFixture<NewPluginPackComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [
        NewPluginPackComponent,
        NoopAnimationsModule,
        ToastModule,
        FieldValidationModule.forRoot(),
      ],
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
      ],
    }).compileComponents();

    fixture = TestBed.createComponent(NewPluginPackComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
