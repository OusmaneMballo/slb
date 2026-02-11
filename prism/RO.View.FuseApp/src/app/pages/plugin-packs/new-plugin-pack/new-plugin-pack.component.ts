import { CommonModule } from '@angular/common';
import {
  AfterViewInit,
  ChangeDetectorRef,
  Component,
  OnInit,
  ViewChild,
  effect,
  inject,
  signal,
} from '@angular/core';
import { RouterModule } from '@angular/router';
import { PanelModule } from '@sdo/web-components/expansion-panel';

import { MatIconModule } from '@angular/material/icon';
import { MatLegacyDialogModule as MatDialogModule } from '@angular/material/legacy-dialog';
import { MatLegacyListModule as MatListModule } from '@angular/material/legacy-list';
import { ButtonModule } from '@sdo/web-components/button';
import {
  CommonDialogModule,
  SdoCommonDialogService,
} from '@sdo/web-components/core';
import { IconModule } from '@sdo/web-components/icon';
import { TextEditorModule } from '@sdo/web-components/text-editor';

import { DateFormatPipe } from 'src/app/pipes/date-format/date-format.pipe';

import { ActionBarModule } from '@sdo/web-components/action-bar';
import { AsyncLoaderModule } from '@sdo/web-components/async-loader';
import {
  FieldModule,
  FieldValidationModule,
  FormComponent,
  FieldLayout,
} from '@sdo/web-components/field';
import { PageWithActionBarModule } from '@sdo/web-components/page-with-action-bar';
import { TabsModule } from '@sdo/web-components/tabs';
import { TagModule } from '@sdo/web-components/tag';
import { Observable } from 'rxjs';
import { DisableDirective } from 'src/app/core/directives/disable.directive';
import { AppTitleDirective } from 'src/app/core/directives/portal.directive';
import { Plugin } from 'src/app/core/models/plugin.model';
import { UserPreferenceStore } from 'src/app/core/signal-stores/user-preference/user-preference.store';
import { StatusLightComponent } from '../../../core/components/status-light/status-light.component';
import { SubHeaderComponent } from '../../../core/components/sub-header/sub-header.component';
import {
  defaultPluginPack,
  pluginPackFormDefinition,
  fieldDescriptorsEnable,
} from '../plugin-pack-form';
import { PluginsStore } from 'src/app/core/signal-stores/plugins-stores/plugins/plugins.store';
import { PluginPack } from 'src/app/core/models/plugin-pack.model';
import { PluginStatus } from 'src/app/core/models';
import { SinglePackStore } from 'src/app/core/signal-stores';

@Component({
  standalone: true,
  selector: 'sdo-new-plugin-pack',
  templateUrl: './new-plugin-pack.component.html',
  styleUrls: ['./new-plugin-pack.component.scss'],
  providers: [SdoCommonDialogService],
  imports: [
    CommonModule,
    PanelModule,
    MatListModule,
    IconModule,
    MatDialogModule,
    MatIconModule,
    DateFormatPipe,
    ButtonModule,
    RouterModule,
    TextEditorModule,
    TagModule,
    CommonDialogModule,
    TabsModule,
    PageWithActionBarModule,
    ActionBarModule,
    AsyncLoaderModule,
    DisableDirective,
    SubHeaderComponent,
    AppTitleDirective,
    StatusLightComponent,
    FieldModule,
    FieldValidationModule,
  ],
})
export class NewPluginPackComponent implements AfterViewInit, OnInit {
  public readonly ref = inject(ChangeDetectorRef);
  public readonly ups = inject(UserPreferenceStore);
  public readonly sps = inject(SinglePackStore);
  public readonly pluginStore = inject(PluginsStore);
  public plugins: Plugin[] = [];
  public currentPluginSelected: Plugin[] = [];
  public value: Plugin[] = [];
  protected loading = signal(false);
  public isValid$: Observable<boolean>;
  public pluginPack = signal<Partial<PluginPack>>({ ...defaultPluginPack });
  public layout = FieldLayout.Vertical;
  constructor() {
    this.pluginStore.loadPlugins();

    effect(
      () => {
        if (this.pluginStore.plugins()) {
          this.plugins = this.pluginStore
            .plugins()
            ?.filter((x) => x.status === PluginStatus.Accepted);
        }

        this.pluginPack.set({ ...defaultPluginPack });
      },
      { allowSignalWrites: true },
    );
  }
  @ViewChild('pluginPackForm', { static: true })
  protected formComponent: FormComponent<Partial<PluginPack>>;

  public ngOnInit(): void {
    if (this.formComponent) {
      fieldDescriptorsEnable(pluginPackFormDefinition);
      this.isValid$ = this.formComponent.isValid$;
    }
  }

  public ngAfterViewInit(): void {
    this.formComponent.dynamicFieldDescriptors = pluginPackFormDefinition;
    this.ref.detectChanges();
  }

  public selectPlugin(selected: Plugin[]): void {
    this.currentPluginSelected = selected;
  }

  public Submit() {
    this.sps.create(<PluginPack>{
      ...this.formComponent.value,
      plugins: this.currentPluginSelected.map((x) => x.pluginId),
    });

    if (this.sps.updateStatus) {
      this.resetform();
    }
  }

  public resetform() {
    this.pluginPack.set({ ...defaultPluginPack });
    this.currentPluginSelected = [];
  }

  public MinimumPluginsSelectedRequired(): boolean {
    if (this.currentPluginSelected.length >= 2) return true;

    return false;
  }
}
