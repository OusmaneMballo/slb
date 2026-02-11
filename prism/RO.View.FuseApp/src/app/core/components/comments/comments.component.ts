import { CommonModule } from '@angular/common';
import { Component, inject } from '@angular/core';

import { UserInfoStore } from 'src/app/core/signal-stores/user-info/user-info.store';
import { SinglePluginStore } from 'src/app/core/signal-stores/plugins-stores/plugin/single-plugin.store';

import { AddCommentComponent } from './add-comment/add-comment.component';
import { CommentComponent } from './display-comment/display-comment.component';

@Component({
  standalone: true,
  selector: 'sdo-comments',
  templateUrl: './comments.component.html',
  styleUrls: ['./comments.component.scss'],
  imports: [CommonModule, AddCommentComponent, CommentComponent],
})
export class CommentsComponent {
  public readonly cps = inject(SinglePluginStore);
  public readonly userInfoStore = inject(UserInfoStore);
}
