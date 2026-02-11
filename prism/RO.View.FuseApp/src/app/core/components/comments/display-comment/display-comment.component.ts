import { Component, Input } from '@angular/core';
import { AvatarComponent } from 'src/app/core/components/avatar/avatar.component';
import { Comment } from 'src/app/core/models/comments.model';
import { CommonModule } from '@angular/common';
import { DateFormatPipe } from '../../../../pipes/date-format/date-format.pipe';

@Component({
  standalone: true,
  selector: 'sdo-display-comment',
  templateUrl: './display-comment.component.html',
  styleUrls: ['./display-comment.component.scss'],
  imports: [CommonModule, AvatarComponent, DateFormatPipe],
})
export class CommentComponent {
  @Input() public comment: Comment;
}
