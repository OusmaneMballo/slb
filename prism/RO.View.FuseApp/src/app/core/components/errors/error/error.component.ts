import { CommonModule, NgForOf } from '@angular/common';
import { Component, Input, inject } from '@angular/core';
import { Router, RouterModule } from '@angular/router';
import { ButtonModule } from '@sdo/web-components/button';
import { IconModule } from '@sdo/web-components/icon';

@Component({
  standalone: true,
  selector: 'sdo-error',
  templateUrl: './error.component.html',
  styleUrls: ['./error.component.scss'],
  imports: [CommonModule, RouterModule, IconModule, ButtonModule, NgForOf],
})
export class ErrorComponent {
  public readonly router = inject(Router);

  @Input()
  public title: string = '';

  @Input()
  public hideBranding: boolean = false;

  @Input()
  public message: string = '';

  @Input()
  public code: string = '';

  @Input()
  public buttonText: string = 'Home';

  @Input()
  public link: string = '/';

  @Input()
  public refreshLink: boolean = false;

  protected getMessages() {
    return this.message.split('<br>');
  }

  protected navigate() {
    if (this.refreshLink) location.href = this.link;
    else this.router.navigate([this.link]);
  }
}
