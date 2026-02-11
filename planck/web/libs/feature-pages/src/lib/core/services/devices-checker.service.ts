import { Injectable } from "@angular/core";

import { ModbusBackendModel } from "../models";

@Injectable()
export class DevicesCheckerService {
  public checkDeviceConfiguration(
    device: ModbusBackendModel.Device,
    busyChannels?: ModbusBackendModel.BusyChannels[],
  ): ModbusBackendModel.Device {
    if (!device) {
      return undefined;
    }

    if (!device.configuration) {
      return {
        ...device,
        configuration: undefined,
      };
    }

    const checkedEquipments: ModbusBackendModel.ModbusEquipment[] = [];
    device.configuration.equipments.forEach((equipment) => {
      if (equipment !== undefined) {
        checkedEquipments.push(
          this.checkEquipmentConfiguration(equipment, busyChannels),
        );
      }
    });

    const isInvalid =
      checkedEquipments?.length > 0
        ? checkedEquipments.some(
            (equipment) =>
              !equipment.valid ||
              equipment.channels.length < 1 ||
              equipment.channels.some((channel) => !channel.valid),
          )
        : true;

    return {
      ...device,
      configuration: {
        ...device.configuration,
        valid: !isInvalid,
        equipments: checkedEquipments,
      },
    };
  }

  private checkEquipmentConfiguration(
    equipment: ModbusBackendModel.ModbusEquipment,
    busyChannels: ModbusBackendModel.BusyChannels[],
  ): ModbusBackendModel.ModbusEquipment {
    const checkedChannels: ModbusBackendModel.ModbusChannel[] = [];
    equipment.channels.forEach((channel) => {
      if (channel !== undefined) {
        checkedChannels.push(
          this.checkChannelConfiguration(channel, busyChannels),
        );
      }
    });

    const isChannelsInvalid =
      checkedChannels?.length > 0
        ? checkedChannels.some((channel) => !channel.valid)
        : true;

    return {
      ...equipment,
      valid: !isChannelsInvalid,
      channels: checkedChannels,
    };
  }

  private checkChannelConfiguration(
    channel: ModbusBackendModel.ModbusChannel,
    busyChannels: ModbusBackendModel.BusyChannels[],
  ): ModbusBackendModel.ModbusChannel {
    let isValid = Boolean(
      channel.channelName &&
        channel.channelName !== "" &&
        channel.address &&
        channel.dataType &&
        channel.unit &&
        channel.unit !== "",
    );

    if (isValid && this.checkNameCollision(channel.channelName, busyChannels)) {
      channel.channelName = "";
      isValid = false;
    }

    return {
      ...channel,
      valid: isValid,
    };
  }

  private checkNameCollision(
    channelName: string,
    busyChannels: ModbusBackendModel.BusyChannels[],
  ): boolean {
    if (!busyChannels) {
      return false;
    }

    for (const busyChannel of busyChannels) {
      if (
        busyChannel.channels
          .map((channel) => channel.toLowerCase())
          .includes(channelName.toLowerCase())
      ) {
        return true;
      }
    }

    return false;
  }
}
