import { FieldContentAlign, FieldDescriptor } from '@sdo/web-components/field';

export const acceptCommentDefinition: Array<FieldDescriptor> = [
  {
    type: 'radio',
    name: 'approval',
    label: 'Decision',
    items: ['Approve', 'Reject'],
    contentAlign: FieldContentAlign.Horizontal,
    validators: ['required'],
  },
  {
    type: 'textEditor',
    name: 'comment',
    label: 'Comment',
    validators: ['required'],
  },
];
