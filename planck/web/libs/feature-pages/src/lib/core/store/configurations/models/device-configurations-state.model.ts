import { ModbusBackendModel } from "../../../models";

/**
 * Configurations state model
 */
export interface DeviceConfigurationsState {
  /**
   * Array of configurations
   */
  list?: Array<ModbusBackendModel.DeviceConfiguration>;

  /*
   * Should show loader
   */
  isLoading?: boolean;

  /*
   * TODO: what usage ?
   */
  error?: string;
}
