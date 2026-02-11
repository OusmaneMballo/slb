import { CommonModule } from '@angular/common';
import {
  AfterViewInit,
  ChangeDetectorRef,
  Component,
  OnInit,
  ViewChild,
  inject,
  signal,
} from '@angular/core';
import { RouterModule } from '@angular/router';
import { PanelModule } from '@sdo/web-components/expansion-panel';

import { MatIconModule } from '@angular/material/icon';
import { MatLegacyDialogModule as MatDialogModule } from '@angular/material/legacy-dialog';
import { MatLegacyListModule as MatListModule } from '@angular/material/legacy-list';

import { Observable } from 'rxjs';

import { ButtonModule, ButtonType } from '@sdo/web-components/button';
import { CommonDialogModule, SdoThemePalette } from '@sdo/web-components/core';
import { IconModule } from '@sdo/web-components/icon';
import { TextEditorModule } from '@sdo/web-components/text-editor';
import { ActionBarModule } from '@sdo/web-components/action-bar';
import { AsyncLoaderModule } from '@sdo/web-components/async-loader';
import {
  FieldModule,
  FieldValidationModule,
  FormComponent,
} from '@sdo/web-components/field';
import { PageWithActionBarModule } from '@sdo/web-components/page-with-action-bar';
import { TabsModule } from '@sdo/web-components/tabs';
import { TagModule } from '@sdo/web-components/tag';

import { AppTitleDirective } from 'src/app/core/directives/portal.directive';

import { Plugin } from 'src/app/core/models';
import { DateFormatPipe } from 'src/app/pipes/date-format/date-format.pipe';

import { SinglePluginStore } from 'src/app/core/signal-stores';

import { StatusLightComponent } from '../../../core/components/status-light/status-light.component';
import { SubHeaderComponent } from '../../../core/components/sub-header/sub-header.component';
import {
  defaultPlugin,
  pluginFormDefinition,
  fieldDescriptorsActive,
} from '../plugin-form';

/*
 * const myEmptyPlugin: Partial<Plugin> = {
 *   name: "1",
 *   pluginId: "2",
 *   projectManager: "3",
 *   productChampion: "4",
 *   dloId: "5",
 *   overview: "6",
 *   platforms: ["DrillOps", "ConnectBHA"],
 * };
 */

@Component({
  standalone: true,
  selector: 'sdo-new-plugin',
  templateUrl: './new-plugin.component.html',
  styleUrls: ['./new-plugin.component.scss'],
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
    SubHeaderComponent,
    AppTitleDirective,
    StatusLightComponent,
    FieldModule,
    FieldValidationModule,
  ],
})
export class NewPluginComponent implements AfterViewInit, OnInit {
  public readonly cps = inject(SinglePluginStore);
  public readonly ref = inject(ChangeDetectorRef);

  public isValid$: Observable<boolean>;
  public plugin = signal<Partial<Plugin>>({ ...defaultPlugin });

  @ViewChild('form', { static: true })
  protected formComponent: FormComponent<Partial<Plugin>>;

  protected readonly ButtonType = ButtonType;
  protected readonly SdoThemePalette = SdoThemePalette;

  public ngOnInit(): void {
    if (this.formComponent) {
      this.isValid$ = this.formComponent.isValid$;
    }
  }

  public ngAfterViewInit(): void {
    this.formComponent.dynamicFieldDescriptors =
      fieldDescriptorsActive(pluginFormDefinition);
    this.ref.detectChanges();
  }

  public Submit() {
    this.cps.create(<Plugin>{
      ...this.formComponent.value,
    });
    if (this.cps.updateStatus) {
      this.resetform();
    }
  }

  private resetform() {
    this.plugin.set({ ...defaultPlugin });
  }
}
