import {
  ChangeDetectorRef,
  Component,
  EventEmitter,
  OnDestroy,
  OnInit,
  Output,
  ViewChild,
  ViewEncapsulation,
} from "@angular/core";
import { Subscription } from "rxjs";

import { ButtonType } from "@sdo/web-components/button";
import {
  CommonDialogConfig,
  SdoCommonDialogService,
  SdoThemePalette,
} from "@sdo/web-components/core";
import {
  CellValueChange,
  Column,
  TableComponent,
  TableConfig,
  TableToolBarButtons,
} from "@sdo/web-components/table";

import { ModbusBackendModel, ModbusStoreFacade } from "../../../core";
import { getDataTypeLength } from "../../../shared/utils/configuration.helper";

interface ChannelListData {
  dataType: { dataType: ModbusBackendModel.DataType; display: string };
  address: number;
  channelName: string;
  unit: string;
}

@Component({
  selector: "sdo-channel-list",
  templateUrl: "./channel-list.component.html",
  styleUrls: ["./channel-list.component.scss"],
  encapsulation: ViewEncapsulation.None,
})
export class ChannelListComponent implements OnInit, OnDestroy {
  private subscription: Subscription;
  private busyChannels: ModbusBackendModel.BusyChannels[];

  protected readonly ButtonType = ButtonType;
  protected readonly SdoThemePalette = SdoThemePalette;
  protected config: TableConfig = {
    editType: null,
    enableSelectionByCheckbox: true,
    reorderRowsByDrag: false,
  };

  public columns: Column[] = [
    {
      field: {
        label: "Data Type",
        type: "dropdown",
        name: "dataType",
        idFieldName: "dataType",
        labelFieldName: "display",
        items: [
          { dataType: ModbusBackendModel.DataType.Coil, display: "Coil" },
          { dataType: ModbusBackendModel.DataType.Int16, display: "Int16" },
          { dataType: ModbusBackendModel.DataType.Int16SB, display: "Int16SB" },
          { dataType: ModbusBackendModel.DataType.UInt16, display: "UInt16" },
          {
            dataType: ModbusBackendModel.DataType.UInt16SB,
            display: "UInt16SB",
          },
          { dataType: ModbusBackendModel.DataType.Int32, display: "Int32" },
          { dataType: ModbusBackendModel.DataType.Int32SW, display: "Int32SW" },
          { dataType: ModbusBackendModel.DataType.Int32SB, display: "Int32SB" },
          { dataType: ModbusBackendModel.DataType.UInt32, display: "UInt32" },
          {
            dataType: ModbusBackendModel.DataType.UInt32SW,
            display: "UInt32SW",
          },
          {
            dataType: ModbusBackendModel.DataType.UInt32SB,
            display: "UInt32SB",
          },
          { dataType: ModbusBackendModel.DataType.Int64, display: "Int64" },
          { dataType: ModbusBackendModel.DataType.UInt64, display: "UInt64" },
          { dataType: ModbusBackendModel.DataType.Float, display: "Float" },
          { dataType: ModbusBackendModel.DataType.FloatSW, display: "FloatSW" },
          { dataType: ModbusBackendModel.DataType.FloatSB, display: "FloatSB" },
          { dataType: ModbusBackendModel.DataType.Double, display: "Double" },
        ],
        validators: ["required"],
      },
    },
    {
      field: {
        type: "numeric",
        name: "address",
        label: "Address",
        validators: ["required"],
      },
    },
    {
      field: {
        type: "text",
        label: "Channel Name",
        name: "channelName",
        validators: ["required"],
      },
    },
    {
      field: {
        type: "text",
        name: "unit",
        label: "Unit",
        validators: ["required"],
      },
    },
  ];

  public toolBarButtons: TableToolBarButtons[] = [
    TableToolBarButtons.Add,
    TableToolBarButtons.Delete,
    TableToolBarButtons.Insert,
  ];

  public selectedEquipment: ModbusBackendModel.ModbusEquipment;
  @ViewChild(TableComponent) public tableComponent: TableComponent<any>;
  @Output()
  public channelsUpdated: EventEmitter<ModbusBackendModel.ModbusEquipment> =
    new EventEmitter<ModbusBackendModel.ModbusEquipment>();
  public tableData: ChannelListData[] = [];

  constructor(
    private modbusFacade: ModbusStoreFacade,
    private dialogService: SdoCommonDialogService,
    private cdRef: ChangeDetectorRef,
  ) {
    this.subscription = new Subscription();
  }

  public ngOnInit(): void {
    this.subscription.add(
      this.modbusFacade.getSelectedEquipment().subscribe((equipment) => {
        this.selectedEquipment = equipment;
        if (equipment) {
          this.tableData = equipment.channels?.map((channel) => ({
            dataType: {
              dataType: channel.dataType,
              display: ModbusBackendModel.DataType[channel.dataType],
            },
            address: channel.address,
            channelName: channel.channelName,
            unit: channel.unit,
          }));
        }
      }),
    );
    this.subscription.add(
      this.modbusFacade.getBusyChannels().subscribe((busyChannels) => {
        if (busyChannels) {
          this.busyChannels = busyChannels;
        }
      }),
    );
  }

  onRowDataChange() {
    this.saveChannels();
  }

  private sortChannelsByAddress(tableData: ChannelListData[]) {
    return tableData.sort((a, b) => {
      return a.address - b.address;
    });
  }

  protected onCellValueChange(event: CellValueChange): void {
    this.tableComponent.data = this.sortChannelsByAddress(
      this.tableComponent.tableData,
    );
    const { isValid, message } = this.checkAddressAndChannelsValidations(
      event,
      this.tableComponent.tableData,
    );
    if (!isValid) {
      const config: CommonDialogConfig = {
        title: "Conflicts",
        text: message,
        confirmButtonLabel: "OK",
      };
      const confirmationHandler = () => {
        this.cdRef.detectChanges();
      };

      this.dialogService.openConfirmationDialog(config, confirmationHandler);

      const oldTableData = this.tableComponent.tableData;
      this.tableComponent.data = [];
      oldTableData[event.index][event.name] = undefined;
      this.tableComponent.data = oldTableData;
    }

    this.cdRef.detectChanges();
    this.saveChannels();
  }

  public onApplyChanges() {
    this.saveChannels();
  }

  private saveChannels() {
    this.selectedEquipment = {
      ...this.selectedEquipment,
      channels: this.tableComponent.tableData.map((item) => {
        const dataType = item.dataType?.dataType;
        const address = item.address;
        const channelName = item.channelName;
        const unit = item.unit;
        return {
          dataType,
          address,
          channelName,
          unit,
        };
      }),
    };
    this.channelsUpdated.emit(this.selectedEquipment);
  }

  private checkAddressAndChannelsValidations(
    event: CellValueChange,
    tableData: any,
  ): {
    isValid: boolean;
    message: string;
  } {
    if (event.name === "address") {
      const addresses = this.tableComponent.tableData
        .filter((item) => item.internalRowId !== event.row.internalRowId)
        .map((item) => item.address);
      const hasDuplicates = addresses.includes(event.newValue);

      if (hasDuplicates) {
        return {
          isValid: false,
          message: `Address ${event.newValue} already exists in this equipment. Please enter a unique address.`,
        };
      }

      const { valid, message } = this.checkAddressCollisions(
        event.index,
        tableData,
      );
      if (!valid) {
        return {
          isValid: false,
          message,
        };
      }
    } else if (event.name === "channelName") {
      for (const busyChannel of this.busyChannels) {
        if (
          busyChannel.channels
            .map((channel) => channel.toLowerCase())
            .includes(event.newValue.toLowerCase())
        ) {
          return {
            isValid: false,
            message: `Channel name <strong>${event.newValue}</strong> is already configured with 
            <br>          
            <br>          
            Device: <strong>${busyChannel.deviceName}</strong>`,
          };
        }
      }
    }

    return { isValid: true, message: "No conflicts." };
  }
  private checkAddressCollisions(
    index: number,
    tableData: any,
  ): {
    valid: boolean;
    message: string;
  } {
    if (index === 0) {
      return { valid: true, message: "" };
    }

    const previousChannel = tableData[index - 1];
    const currentChannel = tableData[index];
    const previousAddress = previousChannel.address;
    const dataLength = getDataTypeLength(previousChannel.dataType.dataType);

    if (
      currentChannel.address < previousAddress + dataLength &&
      currentChannel.address > previousAddress
    ) {
      return {
        valid: false,
        message: `The address value <strong>${currentChannel.address}</strong> has a colliding address with the previous one due to the data type <strong>${previousChannel.dataType.display}</strong> which consumes <strong>${dataLength}</strong> consecutive addresses. <br/><br/> Next valid address should be <strong>${previousAddress + dataLength}</strong>.`,
      };
    }

    return { valid: true, message: "" };
  }

  public ngOnDestroy(): void {
    this.subscription.unsubscribe();
  }
}
