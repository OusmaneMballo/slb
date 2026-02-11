import { ComponentFixture, TestBed } from '@angular/core/testing';
import { HttpClient } from '@angular/common/http';
import { ActivatedRoute } from '@angular/router';
import { NoopAnimationsModule } from '@angular/platform-browser/animations';

import { ToastService } from '@sdo/web-components/toast';
import { PluginService } from 'src/app/core/services';

import { PluginsListComponent } from './plugins-list.component';

describe('PluginsComponent', () => {
  let component: PluginsListComponent;
  let fixture: ComponentFixture<PluginsListComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [NoopAnimationsModule, PluginsListComponent],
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

    fixture = TestBed.createComponent(PluginsListComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
