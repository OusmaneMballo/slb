/**
 * Device configuration
 */
export interface DeviceConfiguration {
  /**
   *  The type of the device
   */
  id: string;

  /**
   *  The address of the device
   */
  title: string;

  /**
   *  The status of the device
   */
  userName: string;

  /**
   *  Channels configured on the device
   */
  configuration: string;

  /**
   * Date of creation
   */
  createdAt?: Date | string;
}
