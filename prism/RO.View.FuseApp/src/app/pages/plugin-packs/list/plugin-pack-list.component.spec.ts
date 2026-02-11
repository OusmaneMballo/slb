import { ComponentFixture, TestBed } from '@angular/core/testing';
import { HttpClient } from '@angular/common/http';
import { ActivatedRoute } from '@angular/router';
import { NoopAnimationsModule } from '@angular/platform-browser/animations';

import { ToastService } from '@sdo/web-components/toast';
import { PluginService } from 'src/app/core/services';

import { PluginPackListComponent } from './plugin-pack-list.component';

describe('PluginPackListComponent', () => {
  let component: PluginPackListComponent;
  let fixture: ComponentFixture<PluginPackListComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [NoopAnimationsModule, PluginPackListComponent],
      providers: [
        ToastService,
        PluginService,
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

    fixture = TestBed.createComponent(PluginPackListComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
