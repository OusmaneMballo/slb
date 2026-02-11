import {
  FieldDescriptor,
  FieldLayout,
  FieldState,
} from '@sdo/web-components/field';
import { DateTime } from 'luxon';

import { PluginPack, PluginStatus } from 'src/app/core/models';

const textStyle = 'style="color: rgb(112, 112, 112);"';

export const pluginPackFormDefinition: Array<FieldDescriptor> = [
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
    label: 'Plugin-Pack ID',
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
    type: 'textEditor',
    name: 'overview',
    label: 'Overview',
    validators: ['required'],
    position: {
      row: 3,
      colSpan: 2,
      rowSpan: 'fill',
    },
  },
];

export const defaultPluginPack: PluginPack = <PluginPack>{
  status: PluginStatus.New,
  createdDate: DateTime.now(),
  overview: `<p><em ${textStyle}>Summary</em></p>
<p><em ${textStyle}>High level overview of the plugin pack describing goals,
timelines and testing plans</em></p>
<p><br></p>
<p><em ${textStyle}>Deployment goals</em></p>
<p><em ${textStyle}>Achievements that are intended to be gained by deploying the plugin pack</em></p>
<p><br></p>
<p><em ${textStyle}>Sustaining Strategy</em></p>
<p><em ${textStyle}>Long-term support and maintenance strategy including plans for upgrades & critical fixes</em></p>`,
};

export function fieldDescriptorsDisable(
  fieldDescriptors: Array<FieldDescriptor>,
) {
  fieldDescriptors.forEach((def) => (def.state = FieldState.Readonly));

  return fieldDescriptors;
}

export function fieldDescriptorsEnable(
  fieldDescriptors: Array<FieldDescriptor>,
) {
  fieldDescriptors.forEach((def) => (def.state = FieldState.Active));

  return fieldDescriptors;
}
