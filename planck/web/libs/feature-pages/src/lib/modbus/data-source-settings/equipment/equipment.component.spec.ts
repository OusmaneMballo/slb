import { CUSTOM_ELEMENTS_SCHEMA, NO_ERRORS_SCHEMA } from "@angular/core";
import { ComponentFixture, TestBed } from "@angular/core/testing";
import { MatCardModule } from "@angular/material/card";
import { of } from "rxjs";
import { v4 as uuidv4 } from "uuid";

import { EquipmentComponent } from "./equipment.component";
import { ModbusBackendModel, ModbusStoreFacade } from "../../../core";

jest.mock("uuid", () => ({
  v4: () => "123e4567-e89b-12d3-a456-42661417400",
}));

describe("EquipmentComponent", () => {
  let component: EquipmentComponent;
  let fixture: ComponentFixture<EquipmentComponent>;
  let modbusFacadeMock: any;

  const equipment: ModbusBackendModel.ModbusEquipment = {
    internalId: `${uuidv4()}0`,
    name: "Equipment-1",
    serverId: "1",
    pollRate: "1000",
    functionCode: ModbusBackendModel.FunctionCode.Holding,
    channels: [
      {
        dataType: ModbusBackendModel.DataType.Int16SB,
        address: 1,
        channelName: "Channel_1",
        unit: "degC",
      },
      {
        dataType: ModbusBackendModel.DataType.Int16SB,
        address: 2,
        channelName: "Channel_2",
        unit: "Pa",
      },
    ],
  };

  beforeEach(() => {
    modbusFacadeMock = {
      setSelectedEquipment: jest.fn(),
      getSelectedEquipment: jest.fn(),
    };
    modbusFacadeMock.getSelectedEquipment.mockImplementation(() => {
      return of(equipment);
    });
  });

  beforeEach(() => {
    TestBed.configureTestingModule({
      declarations: [EquipmentComponent],
      imports: [MatCardModule],
      providers: [
        {
          provide: ModbusStoreFacade,
          useValue: modbusFacadeMock,
        },
      ],
      schemas: [CUSTOM_ELEMENTS_SCHEMA, NO_ERRORS_SCHEMA],
    });
    fixture = TestBed.createComponent(EquipmentComponent);
    component = fixture.componentInstance;

    component.equipment = {
      internalId: `${uuidv4()}0`,
      name: "Equipment-1",
      serverId: "1",
      pollRate: "1000",
      functionCode: ModbusBackendModel.FunctionCode.Holding,
      channels: [
        {
          dataType: ModbusBackendModel.DataType.Int16SB,
          address: 1,
          channelName: "Channel_1",
          unit: "degC",
        },
        {
          dataType: ModbusBackendModel.DataType.Int16SB,
          address: 2,
          channelName: "Channel_2",
          unit: "Pa",
        },
      ],
    };

    fixture.detectChanges();
  });

  it("should create", () => {
    expect(component).toBeTruthy();
  });

  it("should have equipment input property", () => {
    expect(component.equipment).toBeDefined();
  });

  it("should have correct equipment name", () => {
    expect(component.equipment.name).toEqual("Equipment-1");
  });
});
