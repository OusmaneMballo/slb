import { ComponentFixture, TestBed } from '@angular/core/testing';
import { BrowserAnimationsModule } from '@angular/platform-browser/animations';

import { SinglePluginStore } from 'src/app/core/signal-stores/plugins-stores/plugin/single-plugin.store';
import { UserInfoStore } from 'src/app/core/signal-stores/user-info/user-info.store';

import { CommentsComponent } from './comments.component';

describe('CommentsComponent', () => {
  let component: CommentsComponent;
  let fixture: ComponentFixture<CommentsComponent>;

  let spsMock: any;
  let uisMock: any;

  beforeEach(() => {
    spsMock = {
      plugin: jest.fn(),
    };
    uisMock = {
      currentUser: jest.fn(),
    };
  });

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [BrowserAnimationsModule, CommentsComponent],
      providers: [
        {
          provide: SinglePluginStore,
          useValue: spsMock,
        },
        {
          provide: UserInfoStore,
          useValue: uisMock,
        },
      ],
    }).compileComponents();

    fixture = TestBed.createComponent(CommentsComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
