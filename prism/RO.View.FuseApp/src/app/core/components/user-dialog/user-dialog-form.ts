import { FieldDescriptor, FieldLayout } from '@sdo/web-components/field';

export const userDialogFormDefinition: Array<FieldDescriptor> = [
  {
    type: 'text',
    name: 'givenName',
    label: 'First Name',
    layout: FieldLayout.Vertical,
    validators: ['required'],
    position: {
      row: 1,
      col: 1,
    },
  },
  {
    type: 'text',
    name: 'surname',
    label: 'Last Name',
    layout: FieldLayout.Vertical,
    validators: ['required'],
    position: {
      row: 1,
      col: 2,
    },
  },
  {
    type: 'text',
    name: 'email',
    label: 'Email',
    layout: FieldLayout.Vertical,
    validators: ['required', 'email'],
    position: {
      row: 2,
      col: 1,
    },
  },
  {
    type: 'checkList',
    name: 'roles',
    label: 'Roles',
    layout: FieldLayout.Vertical,
    validators: ['required'],
    position: {
      row: 3,
      col: 1,
    },
    items: [
      'Business Approver',
      'Contributors',
      'Deployment Manager',
      'QA Approver',
      'Readers',
      'Technical Approver',
    ],
  },
];
