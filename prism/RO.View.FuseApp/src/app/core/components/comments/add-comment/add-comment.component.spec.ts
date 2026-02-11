import { ComponentFixture, TestBed } from '@angular/core/testing';
import { BrowserAnimationsModule } from '@angular/platform-browser/animations';

import { UserInfoStore } from 'src/app/core/signal-stores/user-info/user-info.store';
import { SinglePluginStore } from 'src/app/core/signal-stores/plugins-stores/plugin/single-plugin.store';

import { AddCommentComponent } from './add-comment.component';

describe('AddCommentComponent', () => {
  let fixture: ComponentFixture<AddCommentComponent>;
  let component: AddCommentComponent;

  let spsMock: any;
  let uisMock: any;

  beforeEach(() => {
    spsMock = {};
    uisMock = {
      currentUser: jest.fn(),
    };
  });

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AddCommentComponent, BrowserAnimationsModule],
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

    fixture = TestBed.createComponent(AddCommentComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
