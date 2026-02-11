import { Component, NO_ERRORS_SCHEMA, Renderer2 } from '@angular/core';
import { ComponentFixture, TestBed, waitForAsync } from '@angular/core/testing';
import { BehaviorSubject } from 'rxjs';

import { ThemeService } from '@sdo/web-components/core';
import { ToastService } from '@sdo/web-components/toast';
import {
  DashboardLayoutChangeService,
  DashboardFooterNotification,
  DashboardLayoutState,
  DashboardDrawerService,
  DashboardFooterNotificationService,
  DashboardHeaderToolbarService,
} from '@sdo/web-components/layout';

import { FuseDashboardComponent } from './fuse-dashboard.component';

describe('FuseDashboardComponent', () => {
  let fixture: ComponentFixture<any>;
  let instance: TestComponent;
  let component: FuseDashboardComponent;

  let headerToolbarServiceMock: any;
  let themeServiceMock: any;
  let rendererMock: any;
  let drawerServiceMock: any;
  let dashboardLayoutChangeServiceMock: any;
  let dashboardFooterNotificationServiceMock: any;
  let toastServiceMock: any;

  let drawerState$: BehaviorSubject<any>;
  let themeState$: BehaviorSubject<any>;
  let footerNotification$: BehaviorSubject<DashboardFooterNotification>;

  beforeEach(waitForAsync(() => {
    drawerState$ = new BehaviorSubject(DashboardLayoutState.Closed);
    themeState$ = new BehaviorSubject('');
    footerNotification$ = new BehaviorSubject({
      showNotification: false,
    });

    headerToolbarServiceMock = { set: jest.fn() };
    themeServiceMock = {
      theme$: themeState$,
    };
    rendererMock = { addClass: jest.fn(), removeClass: jest.fn() };
    drawerServiceMock = {
      getLayoutChangeStream: jest.fn().mockReturnValue(drawerState$),
    };

    dashboardLayoutChangeServiceMock = {
      changeNavLayoutState: jest.fn(),
      changeDrawerLayoutState: jest.fn(),
    };

    dashboardFooterNotificationServiceMock = {
      dashboardFooterNotification$: jest.fn(),
    };
    dashboardFooterNotificationServiceMock.dashboardFooterNotification$ =
      footerNotification$;

    toastServiceMock = {
      registerPlaceholderNode: jest.fn(),
      unregisterPlaceholderNode: jest.fn(),
    };

    TestBed.configureTestingModule({
      declarations: [
        TestComponent,
        TestHeaderComponent,
        TestLeftNavComponent,
        TestPageTitleComponent,
        TestDrawerComponent,
        TestFooterNotificationComponent,
      ],
      providers: [
        {
          provide: DashboardHeaderToolbarService,
          useValue: headerToolbarServiceMock,
        },
        {
          provide: ThemeService,
          useValue: themeServiceMock,
        },
        Renderer2,
        {
          provide: DashboardDrawerService,
          useValue: drawerServiceMock,
        },
        {
          provide: DashboardLayoutChangeService,
          useValue: dashboardLayoutChangeServiceMock,
        },
        {
          provide: DashboardFooterNotificationService,
          useValue: dashboardFooterNotificationServiceMock,
        },
        {
          provide: ToastService,
          useValue: toastServiceMock,
        },
      ],
      schemas: [NO_ERRORS_SCHEMA],
    });
    TestBed.compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(TestComponent);
    instance = fixture.debugElement.componentInstance;

    component = new FuseDashboardComponent(
      headerToolbarServiceMock,
      themeServiceMock,
      rendererMock,
      drawerServiceMock,
      dashboardLayoutChangeServiceMock,
      dashboardFooterNotificationServiceMock,
    );

    fixture.detectChanges();
  });

  it('should exist component', () => {
    expect(component).toBeDefined();
  });

  it('should check initialisation', () => {
    component.ngOnInit();

    expect(rendererMock.addClass).toHaveBeenCalledWith(document.body, 'sdo');

    themeState$.next('old');

    expect(rendererMock.addClass).toHaveBeenCalledWith(
      document.body,
      'theme-old',
    );

    themeState$.next('new');

    expect(rendererMock.removeClass).toHaveBeenCalledWith(
      document.body,
      'theme-old',
    );

    expect(rendererMock.addClass).toHaveBeenCalledWith(
      document.body,
      'theme-new',
    );
  });

  xit('should render components with showChrome', () => {
    instance.showChrome = true;

    fixture.detectChanges();

    expect(
      fixture.debugElement.nativeElement.querySelector(
        'sdo-dashboard-left-nav',
      ),
    ).not.toBeNull();

    expect(
      fixture.debugElement.nativeElement.querySelector(
        '.sdo-dashboard__page-head',
      ),
    ).not.toBeNull();

    expect(
      fixture.debugElement.nativeElement.querySelector(
        '.sdo-dashboard__content',
      ).classList,
    ).not.toContain('no-chrome');
  });

  it('should check drawer state change', waitForAsync(() => {
    drawerState$.next(DashboardLayoutState.OpenEmbedded);

    expect(
      dashboardLayoutChangeServiceMock.changeDrawerLayoutState,
    ).toHaveBeenCalledWith(DashboardLayoutState.OpenEmbedded);

    expect(component.isDrawerEmbedded).toBeTruthy();
  }));

  xit('should hide components without showChrome', () => {
    instance.showChrome = false;

    fixture.detectChanges();

    expect(
      fixture.debugElement.nativeElement.querySelector(
        'sdo-dashboard-left-nav',
      ),
    ).toBeNull();

    expect(
      fixture.debugElement.nativeElement.querySelector(
        '.sdo-dashboard__page-head',
      ),
    ).toBeNull();

    expect(
      fixture.debugElement.nativeElement.querySelector(
        '.sdo-dashboard__content',
      ).classList,
    ).toContain('no-chrome');
  });

  xit('should check left nav state change', () => {
    //component.navLayout = DashboardLayoutState.OpenEmbedded;

    expect(component.isNavEmbedded).toBeTruthy();
    expect(
      dashboardLayoutChangeServiceMock.changeNavLayoutState,
    ).toHaveBeenCalledWith(DashboardLayoutState.OpenEmbedded);
  });

  xit('should handle headerItems change', () => {
    instance.headerItems = [{ first: 1 }, { second: 2 }];

    fixture.detectChanges();

    expect(headerToolbarServiceMock.set).toHaveBeenCalledWith(
      instance.headerItems,
    );
  });
});

@Component({
  template: `
    <sdo-dashboard
      [showChrome]="showChrome"
      [headerItems]="headerItems"
    ></sdo-dashboard>
  `,
})
class TestComponent {
  public showChrome: boolean;
  public headerItems: Array<any>;
}

@Component({
  template: ` <div></div> `,
  selector: 'sdo-dashboard-header',
})
class TestHeaderComponent {}

@Component({
  template: ` <div></div> `,
  selector: 'sdo-dashboard-left-nav',
})
class TestLeftNavComponent {}

@Component({
  template: ` <div></div> `,
  selector: 'sdo-dashboard-page-title',
})
class TestPageTitleComponent {}

@Component({
  template: ` <div></div> `,
  selector: 'sdo-dashboard-drawer',
})
class TestDrawerComponent {}

@Component({
  template: ` <div></div> `,
  selector: 'sdo-dashboard-footer-notification',
})
class TestFooterNotificationComponent {}
