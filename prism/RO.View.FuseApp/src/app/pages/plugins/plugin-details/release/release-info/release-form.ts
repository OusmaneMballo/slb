import {
  FieldDescriptor,
  FieldLayout,
  FieldState,
} from '@sdo/web-components/field';

export const metaDataFormDefinition: Array<FieldDescriptor> = [
  {
    type: 'text',
    name: 'name',
    label: 'Name',
    layout: FieldLayout.Vertical,
    validators: ['required'],
    position: {
      row: 1,
      col: 1,
    },
  },
  {
    type: 'text',
    name: 'shortDescription',
    label: 'Short Description',
    layout: FieldLayout.Vertical,
    validators: ['required'],
    position: {
      row: 2,
      col: 1,
    },
  },
  {
    type: 'textEditor',
    name: 'fullDescription',
    label: 'Full Description',
    layout: FieldLayout.Vertical,
    position: {
      row: 3,
      col: 1,
    },
  },
  {
    type: 'text',
    name: 'icon',
    label: 'Icon',
    layout: FieldLayout.Vertical,
    validators: ['required'],
    position: {
      row: 4,
      col: 1,
    },
  },
  {
    type: 'text',
    name: 'tags',
    label: 'Tags',
    layout: FieldLayout.Vertical,
    position: {
      row: 5,
      col: 1,
    },
  },
  {
    type: 'text',
    name: 'deploymentTargets',
    label: 'Deployment Targets',
    layout: FieldLayout.Vertical,
    state: FieldState.Readonly,
    position: {
      row: 6,
      col: 1,
    },
  },
];

export const manifestFormDefinition: Array<FieldDescriptor> = [
  {
    type: 'text',
    name: 'schemaVersion',
    label: 'Schema Version',
    state: FieldState.Readonly,
    layout: FieldLayout.Vertical,
  },
  {
    type: 'text',
    name: 'id',
    label: 'ID',
    state: FieldState.Readonly,
    layout: FieldLayout.Vertical,
  },
  {
    type: 'text',
    name: 'name',
    label: 'Name',
    state: FieldState.Readonly,
    layout: FieldLayout.Vertical,
  },
  {
    type: 'text',
    name: 'version',
    label: 'Version',
    state: FieldState.Readonly,
    layout: FieldLayout.Vertical,
  },
  {
    type: 'text',
    name: 'date',
    label: 'Date',
    state: FieldState.Readonly,
    layout: FieldLayout.Vertical,
  },
  {
    type: 'text',
    name: 'publisher',
    label: 'Publisher',
    state: FieldState.Readonly,
    layout: FieldLayout.Vertical,
  },
  {
    type: 'text',
    name: 'description',
    label: 'Description',
    state: FieldState.Readonly,
    layout: FieldLayout.Vertical,
  },

  {
    type: 'text',
    name: 'tags',
    label: 'Tags',
    state: FieldState.Readonly,
    layout: FieldLayout.Vertical,
  },
  {
    type: 'text',
    name: 'implements',
    label: 'Implements',
    state: FieldState.Readonly,
    layout: FieldLayout.Vertical,
  },
  {
    type: 'text',
    name: 'deploymentTargets',
    label: 'Deployment Targets',
    state: FieldState.Readonly,
    layout: FieldLayout.Vertical,
  },
  {
    type: 'text',
    name: 'dependencies',
    label: 'Dependencies',
    state: FieldState.Readonly,
    layout: FieldLayout.Vertical,
  },
];
