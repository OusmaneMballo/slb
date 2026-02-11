import { Location } from "@angular/common";
import { HttpClient } from "@angular/common/http";
import { Injectable } from "@angular/core";
import { Observable } from "rxjs";

import { ModbusBackendModel } from "../models";

@Injectable()
export class DeviceConfigurationsService {
  private baseUrl = "/apis/slb-acquisition-modbus/api/v2/modbus/";
  constructor(private http: HttpClient) {}

  public getDeviceConfigurations(): Observable<ModbusBackendModel.GeConfigurationsResponse> {
    return this.http.get<ModbusBackendModel.GeConfigurationsResponse>(
      Location.joinWithSlash(this.baseUrl, "configurations"),
    );
  }

  public createDeviceConfiguration(
    deviceConfiguration: ModbusBackendModel.CreateConfigurationRequest,
  ): Observable<ModbusBackendModel.CreateConfigurationResponse> {
    return this.http.post<ModbusBackendModel.CreateConfigurationResponse>(
      Location.joinWithSlash(this.baseUrl, "configurations"),
      deviceConfiguration,
    );
  }

  public deleteDeviceConfiguration(
    id: string,
  ): Observable<ModbusBackendModel.DeleteConfigurationResponse> {
    return this.http.delete(
      Location.joinWithSlash(this.baseUrl, `/configurations/${id}`),
    );
  }
}
