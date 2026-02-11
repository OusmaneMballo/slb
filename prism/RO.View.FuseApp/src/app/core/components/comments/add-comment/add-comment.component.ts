import { CommonModule } from '@angular/common';
import { Component, inject } from '@angular/core';
import { DateTime } from 'luxon';
import { FormsModule } from '@angular/forms';
import { MatIconModule } from '@angular/material/icon';
import { MatLegacyInputModule as MatInputModule } from '@angular/material/legacy-input';
import { ButtonModule } from '@sdo/web-components/button';
import { FieldModule } from '@sdo/web-components/field';
import { IconModule } from '@sdo/web-components/icon';
import { AvatarComponent } from 'src/app/core/components/avatar/avatar.component';
import { UserInfoStore } from 'src/app/core/signal-stores/user-info/user-info.store';
import { SinglePluginStore } from 'src/app/core/signal-stores/plugins-stores/plugin/single-plugin.store';

@Component({
  standalone: true,
  selector: 'sdo-add-comment',
  templateUrl: './add-comment.component.html',
  styleUrls: ['./add-comment.component.scss'],
  imports: [
    CommonModule,
    FormsModule,
    IconModule,
    ButtonModule,
    MatIconModule,
    FieldModule,
    MatInputModule,
    AvatarComponent,
  ],
})
export class AddCommentComponent {
  public readonly cps = inject(SinglePluginStore);
  public readonly userInfoStore = inject(UserInfoStore);

  public maxCommentLength: number = 256;

  protected comment: string = '';

  protected addComment() {
    this.cps.update({
      ...this.cps.plugin(),
      comments: [
        ...this.cps.plugin().comments,
        {
          createdDate: DateTime.utc(),
          message: this.comment,
          user: this.userInfoStore.currentUser(),
        },
      ],
    });
    this.comment = '';
  }
}
