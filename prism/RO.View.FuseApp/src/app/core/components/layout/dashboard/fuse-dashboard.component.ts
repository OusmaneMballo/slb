import {
  ChangeDetectionStrategy,
  Component,
  Input,
  OnChanges,
  OnDestroy,
  OnInit,
  Output,
  Renderer2,
  SimpleChange,
  ViewEncapsulation,
} from '@angular/core';
import { Observable, Subscription } from 'rxjs';
import { map, publishReplay, refCount, scan, tap } from 'rxjs/operators';

import { ThemeModule, ThemeService } from '@sdo/web-components/core';

import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import {
  AppItem,
  DashboardAppNavModule,
  DashboardDrawerModule,
  DashboardDrawerService,
  DashboardFooterNotification,
  DashboardFooterNotificationModule,
  DashboardFooterNotificationService,
  DashboardHeaderModule,
  DashboardHeaderToolbarItem,
  DashboardHeaderToolbarService,
  DashboardLayoutChangeService,
  DashboardLayoutState,
  DashboardLeftNavModule,
  DashboardPageTitleModule,
  DashboardService,
  MenuItem,
} from '@sdo/web-components/layout';
import { ToastModule } from '@sdo/web-components/toast';
import { AppTitleComponent } from './app-title/app-title.component';

@Component({
  standalone: true,
  selector: 'sdo-fuse-dashboard',
  templateUrl: 'fuse-dashboard.component.html',
  styleUrls: ['fuse-dashboard.component.scss'],
  encapsulation: ViewEncapsulation.None,
  changeDetection: ChangeDetectionStrategy.OnPush,
  providers: [DashboardLayoutChangeService, DashboardService],
  imports: [
    CommonModule,
    DashboardDrawerModule,
    DashboardAppNavModule,
    DashboardHeaderModule,
    DashboardPageTitleModule,
    DashboardLeftNavModule,
    DashboardFooterNotificationModule,
    RouterModule,
    ThemeModule,
    ToastModule,
    AppTitleComponent,
  ],
})
export class FuseDashboardComponent implements OnInit, OnChanges, OnDestroy {
  private layoutChangeSubscription: Subscription;
  private headerToolbarService: DashboardHeaderToolbarService;
  private themeService: ThemeService;
  private renderer: Renderer2;
  private drawerService: DashboardDrawerService;
  private dashboardLayoutChangeService: DashboardLayoutChangeService;
  private dashboardFooterNotificationService: DashboardFooterNotificationService;

  public isNavEmbedded: boolean;
  public isDrawerEmbedded: boolean;
  public displayedMenuItems: Array<MenuItem>;

  /**
   * Dashboard footer notification stream
   */
  public dashboardFooterNotification$: Observable<DashboardFooterNotification>;

  protected isGlobalNavOpen: boolean = false;
  @Input() public applicationIcon: string;
  @Input() public appItems: Array<AppItem>;
  @Input() public productName: string;
  @Input() public headerItems: Array<DashboardHeaderToolbarItem<any>>;

  @Output() public drawerLayoutChange: Observable<DashboardLayoutState>;

  constructor(
    headerToolbarService: DashboardHeaderToolbarService,
    themeService: ThemeService,
    renderer: Renderer2,
    drawerService: DashboardDrawerService,
    dashboardLayoutChangeService: DashboardLayoutChangeService,
    dashboardFooterNotificationService: DashboardFooterNotificationService,
  ) {
    this.headerToolbarService = headerToolbarService;
    this.themeService = themeService;
    this.renderer = renderer;
    this.drawerService = drawerService;
    this.dashboardLayoutChangeService = dashboardLayoutChangeService;
    this.drawerLayoutChange = this.drawerService.getLayoutChangeStream();
    this.dashboardFooterNotificationService =
      dashboardFooterNotificationService;

    this.layoutChangeSubscription = this.drawerLayoutChange
      .pipe(
        tap((drawerState) => {
          this.dashboardLayoutChangeService.changeDrawerLayoutState(
            drawerState,
          );
        }),
      )
      .subscribe((drawerState) => {
        this.isDrawerEmbedded =
          drawerState === DashboardLayoutState.OpenEmbedded;
      });
  }

  public ngOnInit(): void {
    this.setThemeClassOnBody();
    this.setMaterialOverrideClassOnBody();

    this.dashboardFooterNotification$ =
      this.dashboardFooterNotificationService.dashboardFooterNotification$.pipe(
        publishReplay(1),
        refCount(),
      );
  }

  public ngOnChanges(changes: { [propKey: string]: SimpleChange }): void {
    if (changes.headerItems) {
      this.handleHeaderItemsChanges(changes.headerItems);
    }
  }

  public ngOnDestroy(): void {
    this.layoutChangeSubscription.unsubscribe();
  }

  protected changeGlobalNavigationVisibility(
    visibility: boolean = !this.isGlobalNavOpen,
  ): void {
    this.isGlobalNavOpen = visibility;
  }

  private handleHeaderItemsChanges(change: SimpleChange): void {
    const items: Array<DashboardHeaderToolbarItem<any>> = change.currentValue;
    this.headerToolbarService.set(items);
  }

  private setThemeClassOnBody(): void {
    // returns an object containing both the old and the new value
    const storeOldAndNew: (
      acc: { old: string; new: string },
      value: string,
      index: number,
    ) => { old: string; new: string } = (
      acc: { old: string; new: string },
      curr: string,
    ) => ({
      old: acc.new,
      new: curr,
    });

    this.themeService.theme$
      .pipe(
        map((themeName) => `theme-${themeName}`),
        scan(storeOldAndNew, { old: '', new: '' }),
      )
      .subscribe((name: { old: string; new: string }) => {
        if (name.new) {
          this.renderer.addClass(document.body, name.new);
        }

        if (name.old) {
          this.renderer.removeClass(document.body, name.old);
        }
      });
  }

  private setMaterialOverrideClassOnBody(): void {
    this.renderer.addClass(document.body, 'sdo');
  }
}
