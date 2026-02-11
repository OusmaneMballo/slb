import {
  ChangeDetectionStrategy,
  Component,
  ElementRef,
  EventEmitter,
  Input,
  OnDestroy,
  OnInit,
  Output,
  ViewChild,
  ViewEncapsulation,
} from "@angular/core";
import {
  UntypedFormBuilder,
  UntypedFormControl,
  UntypedFormGroup,
} from "@angular/forms";
import { MatLegacyAutocompleteSelectedEvent as MatAutocompleteSelectedEvent } from "@angular/material/legacy-autocomplete";
import { Observable, Subscription } from "rxjs";

import { ModbusBackendModel } from "../../../core";

@Component({
  selector: "sdo-configuration-dropdown",
  templateUrl: "configuration-dropdown.component.html",
  styleUrls: ["configuration-dropdown.component.scss"],
  changeDetection: ChangeDetectionStrategy.OnPush,
  encapsulation: ViewEncapsulation.None,
})
export class ConfigurationDropdownComponent implements OnInit, OnDestroy {
  private formBuilder: UntypedFormBuilder;
  private subscription: Subscription;
  private isSelectedPageConfigurationModifiedBF: boolean;
  private sortedDisplayNames: Array<string>;

  /**
   * Reference for autoCompleteInput
   */
  @ViewChild("autoCompleteInput") public autoCompleteInput: ElementRef;

  /**
   * Configuration form
   */
  public form: UntypedFormGroup;

  /**
   * Array of filtered configurations based on configurationSearchString
   */
  public filteredConfigurations: Array<ModbusBackendModel.DeviceConfiguration>;

  /**
   * Selected configuration
   */
  public configurationTitle = new UntypedFormControl("");

  /**
   * Array of configurations
   */
  @Input() public configurations: Observable<
    Array<ModbusBackendModel.DeviceConfiguration>
  >;
  public localConfiguration: Array<ModbusBackendModel.DeviceConfiguration>;

  /**
   * Emit selected configuration
   */
  @Output() public configurationDropdownSelect: EventEmitter<string> =
    new EventEmitter();

  /**
   * Emit new configuration title
   */
  @Output() public newConfigurationTitle: EventEmitter<string> =
    new EventEmitter();

  constructor(formBuilder: UntypedFormBuilder) {
    this.formBuilder = formBuilder;
    this.subscription = new Subscription();
  }

  public ngOnInit(): void {
    this.configurations.subscribe((data) => {
      this.localConfiguration = data;
      this.filteredConfigurations = data;
    });
    this.resetFilteredConfiguration();
  }

  public ngOnDestroy(): void {
    this.subscription.unsubscribe();
  }

  public onOptionSelect(event: MatAutocompleteSelectedEvent): void {
    const selectedConfiguration: ModbusBackendModel.DeviceConfiguration =
      this.filteredConfigurations.find(
        (config) => config.title === event.option.value,
      );
    this.configurationDropdownSelect.emit(selectedConfiguration.id);
  }

  /**
   * Reset filtered configuration to default state
   */
  public resetFilteredConfiguration(): void {
    this.localConfiguration = this._filter(this.configurationTitle.value);
    this.newConfigurationTitle.emit(this.configurationTitle.value);
  }

  private _filter(value: string): ModbusBackendModel.DeviceConfiguration[] {
    const filterValue = value.toLowerCase();
    return this.filteredConfigurations.filter((option) =>
      option.title.toLowerCase().includes(filterValue),
    );
  }
}
