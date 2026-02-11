import {
  Component,
  Input,
  Output,
  EventEmitter,
  OnInit,
  OnDestroy,
  OnChanges,
} from "@angular/core";
import { Observable, Subscription } from "rxjs";

import { ButtonType } from "@sdo/web-components/button";
import { SdoThemePalette } from "@sdo/web-components/core";
import { FieldDescriptor } from "@sdo/web-components/field";

import { ModbusBackendModel, ModbusStoreFacade } from "../../../core";

@Component({
  selector: "sdo-equipment",
  templateUrl: "./equipment.component.html",
  styleUrls: ["./equipment.component.scss"],
})
export class EquipmentComponent implements OnInit, OnDestroy, OnChanges {
  private subscription: Subscription;
  private deleteEvent: EventEmitter<string> = new EventEmitter<string>();
  private updateEquipmentEvent: EventEmitter<ModbusBackendModel.ModbusEquipment> =
    new EventEmitter<ModbusBackendModel.ModbusEquipment>();

  protected readonly ButtonType = ButtonType;
  protected readonly SdoThemePalette = SdoThemePalette;

  public expanded: boolean = false;
  public formModel: any;
  public errorTooltipMessage: string;
  public dynamicFieldDescriptors: FieldDescriptor[] = [
    {
      label: "Server ID",
      name: "serverId",
      type: "numeric",
      validators: [
        "required",
        { validator: "min", minValue: 1 },
        { validator: "max", maxValue: 255 },
      ],
    },
    {
      label: "Name",
      name: "name",
      type: "text",
      validators: [
        { validator: "required" },
        {
          validator: "minLength",
          minLengthValue: 3,
          customMessage: "Name should be at least 3 characters long.",
        },
      ],
      position: { col: 2 },
    },
    {
      label: "Register Type",
      type: "dropdown",
      name: "functionCode",
      idFieldName: "id",
      labelFieldName: "label",
      items: [
        { id: ModbusBackendModel.FunctionCode.Coil, label: "Coil" },
        { id: ModbusBackendModel.FunctionCode.Discrete, label: "Discrete" },
        { id: ModbusBackendModel.FunctionCode.Input, label: "Input" },
        { id: ModbusBackendModel.FunctionCode.Holding, label: "Holding" },
      ],
      validators: ["required"],
    },
    {
      label: "Poll Rate (s)",
      name: "pollRate",
      type: "numeric",
      precision: 2,
      validators: [
        { validator: "required" },
        { validator: "min", minValue: 0.25 },
      ],
      position: { col: 2 },
    },
  ];

  @Input() public equipment: ModbusBackendModel.ModbusEquipment;
  @Output() public equipmentDeleted: Observable<string> =
    this.deleteEvent.asObservable();
  @Output()
  public equipmentUpdated: Observable<ModbusBackendModel.ModbusEquipment> =
    this.updateEquipmentEvent.asObservable();
  public invalidEquipment: boolean = true;

  constructor(private modbusFacade: ModbusStoreFacade) {
    this.subscription = new Subscription();
  }

  public ngOnInit(): void {
    if (!this.formModel) {
      this.formModel = {
        serverId: this.equipment.serverId,
        name: this.equipment.name,
        functionCode: {
          id: this.equipment.functionCode,
          label: ModbusBackendModel.FunctionCode[this.equipment.functionCode],
        },
        pollRate: this.pollRateInSeconds(this.equipment.pollRate),
      };
    }

    this.subscription.add(
      this.modbusFacade.getSelectedEquipment().subscribe((equipment) => {
        if (equipment && equipment?.internalId === this.equipment.internalId) {
          this.expanded = true;
        } else {
          this.expanded = false;
        }
      }),
    );
  }

  public ngOnChanges(changes: any): void {
    if (changes.equipment && changes.equipment.currentValue) {
      const containsInvalidChannels =
        this.equipment.channels?.length > 0
          ? this.equipment.channels.some((channel) => !channel.valid)
          : true;
      const equipmentInvalid = !this.equipment.valid;
      this.invalidEquipment = equipmentInvalid || containsInvalidChannels;

      this.errorTooltipMessage = null;
      if (equipmentInvalid) {
        this.errorTooltipMessage = "Please fill out all required fields.";
      }

      if (containsInvalidChannels) {
        this.errorTooltipMessage =
          "Equipment channels contain invalid data. Please correct the errors.";
      }
    }
  }

  public ngOnDestroy(): void {
    this.subscription.unsubscribe();
  }
  public onDelete() {
    this.deleteEvent.emit(this.equipment.internalId);
  }

  public onEdit() {
    this.expanded = !this.expanded;
    this.expanded
      ? this.modbusFacade.setSelectedEquipment(this.equipment)
      : this.modbusFacade.setSelectedEquipment(null);
  }
  protected enumNumberToString(value: number): string {
    return ModbusBackendModel.FunctionCode[value];
  }

  private onApplyChanges($event) {
    const equipment = $event.value;
    const updatedEquipment: ModbusBackendModel.ModbusEquipment = {
      ...this.equipment,
      name: equipment.name,
      serverId: equipment.serverId,
      functionCode: equipment.functionCode.id,
      pollRate: this.pollRateInMillisSeconds(equipment.pollRate),
      valid: $event.isValid,
    };

    this.updateEquipmentEvent.emit(updatedEquipment);
  }

  protected onValidationComplete($event) {
    this.onApplyChanges($event);
  }

  private pollRateInSeconds(value: string): number {
    return +value / 1000;
  }

  private pollRateInMillisSeconds(value: number): string {
    const result = value * 1000;
    return result.toString();
  }
}
