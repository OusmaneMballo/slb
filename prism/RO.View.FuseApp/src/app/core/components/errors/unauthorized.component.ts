import { CommonModule } from '@angular/common';
import { Component, isDevMode } from '@angular/core';
import { RouterModule } from '@angular/router';
import { IconModule } from '@sdo/web-components/icon';
import { ErrorComponent } from './error/error.component';

@Component({
  standalone: true,
  selector: 'sdo-unauthorized-error',
  template: `<sdo-error
      *ngIf="!devMode()"
      [title]="'You are not authorized'"
      [code]="'401'"
      [message]="
        'Please try accessing Fuse again or request access from administrator.'
      "
      [buttonText]="'Home'"
      [link]="'/'"
      [refreshLink]="'true'"
    ></sdo-error>

    <sdo-error
      *ngIf="devMode()"
      [title]="'You are not authorized'"
      [code]="'401'"
      [message]="
        'Looks like you are in development mode.<br>Please try authenticating using the development login or request access from administrator.'
      "
      [buttonText]="'Dev Login'"
      [link]="'/localdev/login'"
      [refreshLink]="'true'"
    ></sdo-error> `,
  imports: [CommonModule, RouterModule, IconModule, ErrorComponent],
})
export class UnauthorizedComponent {
  protected devMode() {
    return isDevMode();
  }
}
