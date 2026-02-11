import map from "lodash/map";
import { v4 as uuidv4 } from "uuid";

import { ModbusBackendModel } from "../../core";

const DEFAULT_VERSION = "1";

// Create new empty equipment into a Device
export function addEmptyEquipment(device: ModbusBackendModel.Device): {
  updatedDevice: ModbusBackendModel.Device;
  newEquipment: ModbusBackendModel.ModbusEquipment;
} {
  if (!device) {
    return;
  }

  const newEquipmentId = uuidv4();
  const newEquipment = {
    internalId: newEquipmentId,
    name: "",
    serverId: "",
    pollRate: "1000",
    functionCode: ModbusBackendModel.FunctionCode.Holding,
    channels: [],
    valid: false,
  };

  if (!device.configuration?.equipments) {
    return {
      updatedDevice: {
        ...device,
        configuration: {
          version: DEFAULT_VERSION,
          equipments: [newEquipment],
        },
      },
      newEquipment,
    };
  }

  return {
    updatedDevice: {
      ...device,
      configuration: {
        version: DEFAULT_VERSION,
        equipments: [...device.configuration.equipments, newEquipment],
      },
    },
    newEquipment,
  };
}

// delete the equipment with the given uuid internalId from the Device
export function removeEquipment(
  device: ModbusBackendModel.Device,
  uuid: string,
): ModbusBackendModel.Device {
  if (
    !device ||
    !device.configuration ||
    !device.configuration.equipments ||
    !uuid
  ) {
    return;
  }

  const equipments = [...device.configuration.equipments];
  for (let i = equipments.length - 1; i >= 0; --i) {
    if (equipments[i].internalId === uuid) {
      equipments.splice(i, 1);
    }
  }

  return {
    ...device,
    configuration: {
      version: DEFAULT_VERSION,
      equipments: [...equipments],
    },
  };
}

// update the equipment with the given internalId from the Device
export function updateEquipment(
  device: ModbusBackendModel.Device,
  equipment: ModbusBackendModel.ModbusEquipment,
): ModbusBackendModel.Device {
  if (
    !device ||
    !device.configuration ||
    !device.configuration.equipments ||
    !equipment ||
    !equipment.internalId
  ) {
    return;
  }

  const equipments = [...device.configuration.equipments];
  for (let i = equipments.length - 1; i >= 0; --i) {
    if (equipments[i].internalId === equipment.internalId) {
      equipments[i] = {
        ...equipments[i],
        serverId: equipment.serverId,
        name: equipment.name,
        functionCode: equipment.functionCode,
        pollRate: equipment.pollRate,
        valid: equipment.valid,
      };
    }
  }

  return {
    ...device,
    configuration: {
      version: DEFAULT_VERSION,
      equipments: [...equipments],
    },
  };
}

export function modifyChannels(
  device: ModbusBackendModel.Device,
  equipmentInternalId: string,
  channels: ModbusBackendModel.ModbusChannel[],
): ModbusBackendModel.Device {
  if (!device || !device.configuration || !device.configuration.equipments) {
    return;
  }

  const equipments = device.configuration.equipments.map((equipment) => {
    if (equipment.internalId === equipmentInternalId) {
      return {
        ...equipment,
        channels: [...channels],
      };
    }

    return equipment;
  });

  return {
    ...device,
    configuration: {
      version: DEFAULT_VERSION,
      equipments,
    },
  };
}

export function sortConfigurationsByDisplayName(
  configurations: Array<ModbusBackendModel.DeviceConfiguration>,
): Array<string> {
  const collator: Intl.Collator = new Intl.Collator(undefined, {
    numeric: true,
    sensitivity: "base",
  });
  const displayNames: Array<string> = map(configurations, "name");
  return displayNames.sort(collator.compare);
}

// Calculate the data length based on the data type
export function getDataTypeLength(
  dataType: ModbusBackendModel.DataType,
): number {
  switch (dataType) {
    case ModbusBackendModel.DataType.Coil:
    case ModbusBackendModel.DataType.Int16:
    case ModbusBackendModel.DataType.Int16SB:
    case ModbusBackendModel.DataType.UInt16:
    case ModbusBackendModel.DataType.UInt16SB:
      return 1;
    case ModbusBackendModel.DataType.UInt32:
    case ModbusBackendModel.DataType.UInt32SW:
    case ModbusBackendModel.DataType.UInt32SB:
    case ModbusBackendModel.DataType.Int32:
    case ModbusBackendModel.DataType.Int32SW:
    case ModbusBackendModel.DataType.Int32SB:
    case ModbusBackendModel.DataType.Float:
    case ModbusBackendModel.DataType.FloatSW:
    case ModbusBackendModel.DataType.FloatSB:
      return 2;
    case ModbusBackendModel.DataType.Double:
    case ModbusBackendModel.DataType.Int64:
    case ModbusBackendModel.DataType.UInt64:
      return 4;
    default:
      return 1;
  }
}

export function getErrorMessage(errorResponse: any): string {
  return errorResponse?.error.error !== undefined
    ? errorResponse?.error.error.message
    : errorResponse?.error.message;
}
