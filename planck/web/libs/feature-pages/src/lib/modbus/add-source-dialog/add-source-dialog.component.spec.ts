import { Component, NO_ERRORS_SCHEMA } from "@angular/core";
import { ComponentFixture, TestBed } from "@angular/core/testing";
import { MatLegacyDialogRef as MatDialogRef } from "@angular/material/legacy-dialog";

import { FormComponent } from "@sdo/web-components/field";
import { ToastService } from "@sdo/web-components/toast";

import { AddSourceComponent } from "./add-source-dialog.component";

@Component({
  selector: "sdo-form",
  template: "",
  providers: [
    {
      provide: FormComponent,
      useClass: StubFormComponent,
    },
  ],
})
class StubFormComponent {
  getFieldByName(name: string) {
    const displayName = "Test Display Name";
    const ipAddress = "192.168.0.1";
    const port = 8080;
    switch (name) {
      case "displayName":
        return { value: displayName };
      case "ipAddress":
        return { value: ipAddress };
      case "port":
        return { value: port };
    }
  }
}

describe("AddSourceComponent", () => {
  let component: AddSourceComponent;
  let fixture: ComponentFixture<AddSourceComponent>;
  let dialog: MatDialogRef<AddSourceComponent>;
  const toastServiceMock: ToastService = <ToastService>{};
  let matDialogRefMock: any;

  beforeEach(() => {
    matDialogRefMock = { close: jest.fn() };
  });

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [AddSourceComponent, StubFormComponent],
      providers: [
        {
          provide: MatDialogRef,
          useValue: matDialogRefMock,
        },
        {
          provide: ToastService,
          useValue: toastServiceMock,
        },
      ],
      schemas: [NO_ERRORS_SCHEMA],
    }).compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(AddSourceComponent);
    component = fixture.componentInstance;
    component.formComponent = TestBed.createComponent(StubFormComponent)
      .componentInstance as FormComponent;
    dialog = TestBed.inject(MatDialogRef);
    fixture.detectChanges();
  });

  describe("Component", () => {
    it("should create", () => {
      expect(component).toBeTruthy();
    });
  });

  describe("addParameters", () => {
    it("should close the dialog with the correct data", () => {
      const closeSpy = jest.spyOn(dialog, "close");

      const displayName = "Test Display Name";
      const ipAddress = "192.168.0.1";
      const port = 8080;

      component.addParameters();

      expect(closeSpy).toHaveBeenCalledWith({
        data: {
          DisplayName: displayName,
          IpAddress: ipAddress,
          Port: port,
        },
      });
    });
  });

  describe("cancel", () => {
    it("should close the dialog", () => {
      const closeSpy = jest.spyOn(dialog, "close");

      component.cancel();

      expect(closeSpy).toHaveBeenCalled();
    });
  });
});
