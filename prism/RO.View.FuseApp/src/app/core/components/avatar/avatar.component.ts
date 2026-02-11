import { CommonModule } from '@angular/common';
import { Component, Input } from '@angular/core';
import { standardColors } from './colors';

@Component({
  standalone: true,
  selector: 'sdo-avatar',
  templateUrl: './avatar.component.html',
  styleUrls: ['./avatar.component.scss'],
  imports: [CommonModule],
})
export class AvatarComponent {
  @Input() public name: string;

  @Input() public subTitle: string;

  @Input() public id: string;

  public get initials(): string {
    return this.name
      ? this.name
          .split(' ')
          .map((n) => n[0])
          .join('')
      : '';
  }

  public get bgColor(): string {
    if (this.id) {
      const index = this.stringToHashCode(this.id) % standardColors.length;
      return standardColors[index];
    }

    return standardColors[0];
  }

  private stringToHashCode(str: string): number {
    let hash = 0;
    for (let i = 0; i < str.length; i++) {
      const chr = str.charCodeAt(i);

      hash = (hash << 5) - hash + chr;
      hash |= 0;
    }

    return Math.abs(hash);
  }
}
