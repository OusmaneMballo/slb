import { DeviceConfiguration } from "./device-configuration";

/**
 * Device configuration response
 */
export interface GeConfigurationsResponse {
  /**
   *  List of the device configurations
   */
  deviceConfigurations: Array<DeviceConfiguration>;
}
