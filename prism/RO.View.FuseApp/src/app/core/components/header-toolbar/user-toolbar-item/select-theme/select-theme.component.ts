import { CommonModule } from '@angular/common';
import {
  ChangeDetectionStrategy,
  Component,
  Signal,
  inject,
} from '@angular/core';
import { MatLegacyRadioChange as MatRadioChange } from '@angular/material/legacy-radio';
import { RadioModule } from '@sdo/web-components/radio';

import { UserPreferenceStore } from '../../../../signal-stores';

@Component({
  standalone: true,
  selector: 'sdo-select-theme',
  templateUrl: './select-theme.component.html',
  styleUrls: ['./select-theme.component.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [RadioModule, CommonModule],
})
export class SelectThemeComponent {
  public userPreferenceStore = inject(UserPreferenceStore);
  protected isLightMode: Signal<boolean>;
  protected isDarkMode: Signal<boolean>;

  constructor() {
    this.isLightMode = this.userPreferenceStore.isLightMode;
    this.isDarkMode = this.userPreferenceStore.isDarkMode;
  }

  public onThemeRadioChange(radioChange: MatRadioChange): void {
    this.userPreferenceStore.setTheme(radioChange.value);
  }
}
