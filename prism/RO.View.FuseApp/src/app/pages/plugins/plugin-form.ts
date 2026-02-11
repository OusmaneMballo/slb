import {
  FieldContentAlign,
  FieldDescriptor,
  FieldLayout,
  FieldState,
} from '@sdo/web-components/field';
import { Plugin } from 'src/app/core/models/plugin.model';
import { DateTime } from 'luxon';
import { PluginStatus } from 'src/app/core/models/status.model';

export const pluginFormDefinition: Array<FieldDescriptor> = [
  {
    type: 'text',
    name: 'name',
    label: 'Name',
    layout: FieldLayout.Vertical,
    validators: ['required', { validator: 'maxLength', maxLengthValue: 120 }],
    position: {
      row: 1,
      col: 1,
    },
  },
  {
    type: 'text',
    name: 'pluginId',
    label: 'Plugin ID',
    layout: FieldLayout.Vertical,
    hints: [
      'We recommend using <company>-<scope>-<name> string syntax (i.e. slb-automation-downhole)',
    ],
    validators: ['required', { validator: 'maxLength', maxLengthValue: 120 }],
    position: {
      row: 1,
      col: 2,
    },
  },
  {
    type: 'text',
    name: 'projectManager',
    label: 'Project Manager',
    layout: FieldLayout.Vertical,
    validators: ['required', { validator: 'maxLength', maxLengthValue: 120 }],
    position: {
      row: 2,
      col: 1,
    },
  },
  {
    type: 'text',
    name: 'productChampion',
    label: 'Product Champion',
    layout: FieldLayout.Vertical,
    validators: ['required', { validator: 'maxLength', maxLengthValue: 120 }],
    position: {
      row: 2,
      col: 2,
    },
  },
  {
    type: 'checkList',
    name: 'platforms',
    label: 'Platforms',
    items: ['DrillOps', 'ConnectBHA'],
    contentAlign: FieldContentAlign.Horizontal,
    validators: ['required'],
    position: {
      row: 3,
      col: 1,
    },
  },
  {
    type: 'text',
    name: 'dloId',
    label: 'DPM-ID',
    layout: FieldLayout.Vertical,
    position: {
      row: 3,
      col: 2,
    },
  },
  {
    type: 'textEditor',
    name: 'overview',
    label: 'Overview',
    validators: ['required'],
    position: {
      row: 5,
      colSpan: 2,
      rowSpan: 'fill',
    },
  },
];

const textStyle = 'style="color: rgb(112, 112, 112);"';

export const defaultPlugin: Plugin = <Plugin>{
  status: PluginStatus.New,
  createdDate: DateTime.now(),
  overview: `<p><em ${textStyle}>Summary</em></p>
<p><em ${textStyle}>High level overview of the plugin describing goals,
timelines and testing plans</em></p>
<p><br></p>
<p><em ${textStyle}>Deployment goals</em></p>
<p><em ${textStyle}>Achievements that are intended to be gained by deploying the plugin</em></p>
<p><br></p>
<p><em ${textStyle}>Sustaining Strategy</em></p>
<p><em ${textStyle}>Long-term support and maintenance strategy including plans for upgrades & critical fixes</em></p>`,
};

export function fieldDescriptorsView(fieldDescriptors: Array<FieldDescriptor>) {
  fieldDescriptors.forEach((def) => (def.state = FieldState.View));
  return fieldDescriptors;
}

export function fieldDescriptorsDisable(
  fieldDescriptors: Array<FieldDescriptor>,
) {
  fieldDescriptors.forEach((def) => (def.state = FieldState.Readonly));

  return fieldDescriptors;
}

export function fieldDescriptorsActive(
  fieldDescriptors: Array<FieldDescriptor>,
) {
  fieldDescriptors.forEach((def) => (def.state = FieldState.Active));

  return fieldDescriptors;
}
