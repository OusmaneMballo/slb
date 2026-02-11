import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { RouterModule } from '@angular/router';
import { IconModule } from '@sdo/web-components/icon';
import { ErrorComponent } from './error/error.component';

@Component({
  standalone: true,
  selector: 'sdo-page-not-found-error',
  template: `<sdo-error
    [title]="'The page was not found'"
    [code]="'404'"
    [message]="
      'You may have typed the address incorrectly or you may have used an outdated link.'
    "
    [buttonText]="'Home'"
    [link]="'/'"
  ></sdo-error>`,
  imports: [CommonModule, RouterModule, IconModule, ErrorComponent],
})
export class PageNotFoundComponent {}
