import { SdoDialogConfig, SdoThemePalette } from '@sdo/web-components/core';
import { FieldDescriptor, FieldLayout } from '@sdo/web-components/field';

import {
  PluginPackDialogSettings,
  PluginPackDialogData,
} from 'src/app/core/models';

export const pluginPackBuildDefinition: Array<FieldDescriptor> = [
  {
    type: 'text',
    name: 'version',
    label: 'Version',
    placeholder: 'X.X.X',
    layout: FieldLayout.Vertical,
    validators: [
      'required',
      {
        validator: 'pattern',
        pattern:
          '^(?:[0-9]|[1-9][0-9]).(?:[0-9]|[1-9][0-9]).(?:[0-9]|[1-9][0-9]{0,2})$',
      },
    ],
  },
  {
    type: 'text',
    name: 'shortDescription',
    label: 'Short Description',
    validators: ['required'],
    layout: FieldLayout.Vertical,
  },
  {
    type: 'textEditor',
    name: 'fullDescription',
    label: 'Full Description',
    validators: ['required'],
    layout: FieldLayout.Vertical,
  },
];

export const pluginPackBuildConfig: SdoDialogConfig = {
  panelClass: 'medium',
  disableClose: false,
  hasBackdrop: true,
  data: <PluginPackDialogSettings>{
    submitButtonColor: SdoThemePalette.Primary,
    initialData: <PluginPackDialogData>{
      version: '',
      shortDescription: '',
      fullDescription: '',
    },
    fieldDescriptors: pluginPackBuildDefinition,
  },
};
