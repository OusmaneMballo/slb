import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { RouterModule } from '@angular/router';
import { IconModule } from '@sdo/web-components/icon';
import { ErrorComponent } from './error/error.component';

@Component({
  standalone: true,
  selector: 'sdo-plugin-not-found-error',
  styles: [
    `
      :host {
        display: flex;
        flex-direction: column;
        flex: 1;
      }
    `,
  ],
  template: `<sdo-error
    [title]="'Error loading plugin'"
    [code]="''"
    [message]="
      'Try selecting another plugin from home screen, if problem persists contact the administrator.'
    "
    [buttonText]="'Home'"
    [link]="'/'"
    [hideBranding]="true"
  ></sdo-error>`,
  imports: [CommonModule, RouterModule, IconModule, ErrorComponent],
})
export class PluginNotFoundComponent {}
