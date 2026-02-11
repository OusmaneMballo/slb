import {
  ChangeDetectionStrategy,
  Component,
  EventEmitter,
  Input,
  OnDestroy,
  Output,
  ViewEncapsulation,
} from '@angular/core';
import { Observable, Subject, Subscription } from 'rxjs';
import { tap } from 'rxjs/operators';

import { ThemeModule } from '@sdo/web-components/core';

import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import {
  DashboardAppNavModule,
  DashboardDrawerModule,
  DashboardDrawerService,
  DashboardFooterNotificationModule,
  DashboardHeaderModule,
  DashboardLayoutChangeService,
  DashboardLayoutState,
  DashboardLeftNavModule,
  DashboardPageTitleModule,
  DashboardService,
  MenuItem,
} from '@sdo/web-components/layout';
import { ToastModule } from '@sdo/web-components/toast';

const BETA_TAG = 'beta';

@Component({
  standalone: true,
  selector: 'sdo-page-with-nav',
  templateUrl: 'page-with-nav.component.html',
  styleUrls: ['page-with-nav.component.scss'],
  encapsulation: ViewEncapsulation.None,
  changeDetection: ChangeDetectionStrategy.OnPush,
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
  ],
  providers: [DashboardLayoutChangeService, DashboardService],
})
export class PageWithNavComponent implements OnDestroy {
  private layoutChangeSubscription: Subscription;
  private drawerService: DashboardDrawerService;
  private dashboardLayoutChangeService: DashboardLayoutChangeService;
  private navLayoutChangedBF: Subject<DashboardLayoutState> = new Subject();
  private navLayoutBF: DashboardLayoutState;

  public isNavEmbedded: boolean;
  public isDrawerEmbedded: boolean;
  public displayedMenuItems: Array<MenuItem>;

  @Input() public pageTitle: string;

  @Input() public pageNotice: string;

  @Input() public set menuItems(menuItems: Array<MenuItem>) {
    this.displayedMenuItems = menuItems?.map((menuItem) => {
      const filteredTags =
        menuItem.tags?.filter((tag) => tag.toLowerCase() === BETA_TAG) || [];
      return { ...menuItem, tags: filteredTags };
    });
  }

  @Input()
  public set navLayout(layout: DashboardLayoutState) {
    if (this.navLayoutBF === layout) {
      return;
    }

    this.navLayoutBF = layout;
    this.isNavEmbedded = layout === DashboardLayoutState.OpenEmbedded;

    this.navLayoutChangedBF.next(layout);
    this.dashboardLayoutChangeService.changeNavLayoutState(layout);
  }

  public get navLayout(): DashboardLayoutState {
    return this.navLayoutBF;
  }

  @Output()
  public navLayoutChange: Observable<DashboardLayoutState> =
    this.navLayoutChangedBF.asObservable();

  @Output() public drawerLayoutChange: Observable<DashboardLayoutState>;

  @Output() public menuItemsExpandChange: EventEmitter<MenuItem[]> =
    new EventEmitter();

  constructor(
    drawerService: DashboardDrawerService,
    dashboardLayoutChangeService: DashboardLayoutChangeService,
  ) {
    this.drawerService = drawerService;
    this.dashboardLayoutChangeService = dashboardLayoutChangeService;
    this.drawerLayoutChange = this.drawerService.getLayoutChangeStream();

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

  public ngOnDestroy(): void {
    this.layoutChangeSubscription.unsubscribe();
  }

  protected onMenuItemsExpandChange(menuItems: MenuItem[]): void {
    this.menuItemsExpandChange.emit(menuItems);
  }
}
