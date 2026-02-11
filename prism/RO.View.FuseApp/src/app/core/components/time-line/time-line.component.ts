import { CommonModule, NgFor } from '@angular/common';
import {
  Component,
  effect,
  inject,
  OnDestroy,
  signal,
  Signal,
} from '@angular/core';
import { ThemeService as CoreThemeService } from '@sdo/web-components/core';
import { IconModule } from '@sdo/web-components/icon';
import { MessageModule } from '@sdo/web-components/message';
import { PipesModule } from '@sdo/web-components/pipes';
import {
  BarController,
  BarElement,
  CategoryScale,
  ChartConfiguration,
  Colors,
  Legend,
  LinearScale,
} from 'chart.js';
import ChartDataLabels from 'chartjs-plugin-datalabels';
import { BaseChartDirective, provideCharts, ThemeService } from 'ng2-charts';
import { Subscription } from 'rxjs';
import { PlatformPluginReleasesStore } from '../../signal-stores/platform-pluing-releases/platform-plugin-releases.store';

@Component({
  standalone: true,
  selector: 'sdo-time-line',
  templateUrl: './time-line.component.html',
  styleUrls: ['./time-line.component.scss'],
  imports: [
    CommonModule,
    PipesModule,
    BaseChartDirective,
    MessageModule,
    IconModule,
    NgFor,
  ],
  providers: [
    ThemeService,
    provideCharts({
      registerables: [
        BarController,
        Legend,
        Colors,
        CategoryScale,
        LinearScale,
        BarElement,
        ChartDataLabels,
      ],
    }),
  ],
})
export class TimeLineComponent implements OnDestroy {
  public readonly ppss = inject(PlatformPluginReleasesStore);
  public readonly themeService = inject(ThemeService);
  public readonly CoreThemeService = inject(CoreThemeService);
  private subscription: Subscription = new Subscription();

  public barChartOptions: Signal<ChartConfiguration<'bar'>['options']>;
  public barChartData: Signal<any>;

  protected timelineData: Signal<any>;

  // protected barChartOptions: signal<any>();
  private drillOpsColor = '#2979ff';
  private connectBHAColor = '#6201ea';
  private borderColorLight = '#cccfde';
  private borderColorDark = '#383d5c';
  private textColorDark = '#ebecf2';
  private textColorLight = '#22263d';
  private labelColor = '#f2f3f5';
  private fontSize = 14;

  constructor() {
    this.subscription.add(
      this.CoreThemeService.theme$.subscribe((theme) => {
        this.updateTheme(theme);
      }),
    );

    effect(() => {
      this.setBarChartOptions();
      this.initBarChartData();
    });
  }

  public ngOnDestroy(): void {
    this.subscription.unsubscribe();
  }

  private initBarChartData() {
    let dataSets = this.ppss.stackDataset();

    if (dataSets.length > 0) {
      dataSets = dataSets.map((item) => {
        return {
          ...item,
          borderWidth: 10,
          borderRadius: Number.MAX_VALUE,
          backgroundColor: [
            item.stack.toLowerCase() === 'drillops'
              ? this.drillOpsColor
              : this.connectBHAColor,
          ],
        };
      });

      this.barChartData = signal({
        labels: [1],
        datasets: dataSets,
      });
    }
  }

  private setBarChartOptions() {
    const platformVersions = this.ppss.platformReleases();
    const pluginVersions = this.ppss.pluginReleases();
    const platforms = this.ppss.platforms();

    this.barChartOptions = signal({
      animation: false,
      maintainAspectRatio: false,
      indexAxis: 'y',
      responsive: true,
      borderColor: 'transparent',

      plugins: {
        legend: {
          display: false,
          labels: {
            font: {
              size: this.fontSize,
            },
          },
        },
        tooltip: {
          enabled: false,
        },
        datalabels: {
          font: {
            size: this.fontSize,
          },
          listeners: {
            click: (context) => {
              const pluginVersion = <string>(
                context.chart.data.labels[context.dataIndex]
              );
              const link = pluginVersions[pluginVersion].packageUrl;
              window.open(link, '_blank').focus();
            },
            enter: (context) => {
              context.chart.canvas.style.cursor = 'pointer';
            },
            leave: (context) => {
              context.chart.canvas.style.cursor = 'default';
            },
          },
          formatter: (value, context) => context.dataset.label,
          color: this.labelColor,
        },
      },
      scales: {
        y: {
          stacked: true,
          title: {
            text: 'Plugin Releases',
          },
          border: {
            display: false,
          },
          grid: {
            display: true,
          },
          afterBuildTicks: (axis) => {
            axis.ticks = platforms.map((item, index) => ({
              value: index,
            }));
          },
          ticks: {
            callback: () => '',
          },
        },
        x: {
          stacked: true,
          title: {
            display: true,
            text: 'Platform Releases',
            padding: {
              top: 30,
            },
            font: {
              size: this.fontSize,
            },
          },
          afterBuildTicks: (axis) => {
            axis.ticks = platformVersions.map((item, index) => ({
              value: index,
            }));
          },

          ticks: {
            font: {
              size: this.fontSize,
            },
            callback: (v) => platformVersions[v],
          },
        },
      },
    });
  }

  protected updateTheme(theme: string) {
    let overrides: ChartConfiguration<'bar'>['options'];
    if (theme === 'dark') {
      overrides = {
        plugins: {
          legend: {
            labels: {
              color: this.textColorDark,
            },
          },
          datalabels: {
            color: this.labelColor,
          },
        },
        scales: {
          x: {
            title: {
              color: this.textColorDark,
            },
            ticks: {
              color: this.textColorDark,
            },
          },
          y: {
            title: {
              color: this.textColorDark,
            },
            ticks: {
              color: this.textColorDark,
            },
          },
        },
      };
    } else {
      overrides = {
        plugins: {
          legend: {
            labels: {
              color: this.textColorLight,
            },
          },
          datalabels: {
            color: this.labelColor,
          },
        },
        scales: {
          x: {
            title: {
              color: this.textColorLight,
            },
            ticks: {
              color: this.textColorLight,
            },
          },
          y: {
            title: {
              color: this.textColorLight,
            },
            ticks: {
              color: this.textColorLight,
            },
          },
        },
      };
    }

    this.themeService.setColorschemesOptions(overrides);
  }
}
