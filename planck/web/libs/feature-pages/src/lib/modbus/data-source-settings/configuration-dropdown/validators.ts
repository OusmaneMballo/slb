import { AbstractControl, ValidationErrors, ValidatorFn } from "@angular/forms";
import difference from "lodash/difference";

import { ModbusBackendModel } from "../../../core";

/**
 * validate typed configuration
 */
export function configurationValidator(
  configurations: Array<ModbusBackendModel.DeviceConfiguration>,
): ValidatorFn {
  return (control: AbstractControl): ValidationErrors | null => {
    const controlValue: string = control.value;
    const isExistingConfig: boolean = !!difference(configurations, []).find(
      (config) => config.name === controlValue,
    );

    if (!isExistingConfig && controlValue) {
      return { nonExistingConfiguration: true };
    }
  };
}
