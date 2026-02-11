/* eslint-disable no-null/no-null */
import {
  UntypedFormControl,
  ValidationErrors,
  ValidatorFn,
} from "@angular/forms";
import first from "lodash/first";

import { configurationValidator } from "./validators";
import { ModbusBackendModel } from "../../../core";

describe("Modbus.ConfigurationDropdown.Validators", () => {
  const AVAILABLE_CONFIGURATIONS: Array<ModbusBackendModel.DeviceConfiguration> =
    [
      {
        id: "1",
        title: "config-1",
        userName: "john",
        configuration: "",
      },
      {
        id: "2",
        title: "config-2",
        userName: "john",
        configuration: "",
      },
    ];

  describe("configurationValidator", () => {
    const error: ValidationErrors = {
      nonExistingConfiguration: true,
    };

    const configurations: Array<ModbusBackendModel.DeviceConfiguration> =
      AVAILABLE_CONFIGURATIONS;
    const validatorFn: ValidatorFn = configurationValidator(configurations);
    let formControl: UntypedFormControl;

    beforeEach(() => {
      formControl = new UntypedFormControl("configurationControl");
    });

    it("shouldn't return error if control value is undefined", () => {
      formControl.setValue(undefined);

      expect(validatorFn(formControl)).toBeFalsy();
    });

    it("shouldn't return error if control value matches one of configuration's", () => {
      formControl.setValue(first(AVAILABLE_CONFIGURATIONS).displayName);

      expect(validatorFn(formControl)).toBeFalsy();
    });

    it("should return error if control value matches none of configuration's", () => {
      formControl.setValue("Drilling_TeleScope");

      expect(validatorFn(formControl)).toEqual(error);
    });
  });
});
