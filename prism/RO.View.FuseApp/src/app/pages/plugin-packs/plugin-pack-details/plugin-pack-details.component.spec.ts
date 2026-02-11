import { ComponentFixture, TestBed } from '@angular/core/testing';
import { HttpClient } from '@angular/common/http';
import { ActivatedRoute } from '@angular/router';

import { ToastService } from '@sdo/web-components/toast';
import { PluginPackDetailsComponent } from './plugin-pack-details.component';

describe('PluginPackDetailsComponent', () => {
  let component: PluginPackDetailsComponent;
  let fixture: ComponentFixture<PluginPackDetailsComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [PluginPackDetailsComponent],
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

    fixture = TestBed.createComponent(PluginPackDetailsComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
