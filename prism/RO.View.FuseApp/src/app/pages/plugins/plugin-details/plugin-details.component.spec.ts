import { ComponentFixture, TestBed } from '@angular/core/testing';
import { HttpClient } from '@angular/common/http';
import { ActivatedRoute } from '@angular/router';

import { ToastService } from '@sdo/web-components/toast';

import { PluginDetailsComponent } from './plugin-details.component';

describe('PluginDetailsComponent', () => {
  let component: PluginDetailsComponent;
  let fixture: ComponentFixture<PluginDetailsComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [PluginDetailsComponent],
      providers: [
        ToastService,
        {
          provide: HttpClient,
          useValue: {},
        },
        {
          provide: ActivatedRoute,
          useValue: {
            snapshot: {
              params: {
                pluginId: 'ad3f1642-f2d4-44a2-aa8d-67d42f307aa0',
              },
            },
          },
        },
      ],
    }).compileComponents();

    fixture = TestBed.createComponent(PluginDetailsComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
