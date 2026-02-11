import { CommonModule } from '@angular/common';
import { Component, EventEmitter, Input, Output } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { MatLegacyInputModule as MatInputModule } from '@angular/material/legacy-input';
import { IconModule } from '@sdo/web-components/icon';

@Component({
  standalone: true,
  selector: 'sdo-search',
  templateUrl: './search.component.html',
  styleUrls: ['./search.component.scss'],
  imports: [CommonModule, IconModule, MatInputModule, FormsModule],
})
export class SearchComponent {
  @Input() public text: string = '';
  @Input() public placeholder: string = 'Search';
  @Input() public disabled: boolean = false;

  @Output()
  public change: EventEmitter<string> = new EventEmitter<string>();

  public onChange($event) {
    this.change.emit($event);
  }
}
