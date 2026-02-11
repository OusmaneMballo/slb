import { Location } from "@angular/common";
import { HttpClient } from "@angular/common/http";
import { Injectable } from "@angular/core";
import { Observable } from "rxjs";

import { ModbusBackendModel } from "../models";

@Injectable()
export class ModbusService {
  private baseUrl = "/apis/slb-acquisition-modbus/api/v2/modbus/";
  constructor(private http: HttpClient) {}

  public createDevice(
    connectionRequest: ModbusBackendModel.CreateDeviceRequest,
  ): Observable<ModbusBackendModel.CreateDeviceResponse> {
    return this.http.post<ModbusBackendModel.CreateDeviceResponse>(
      Location.joinWithSlash(this.baseUrl, "create"),
      connectionRequest,
    );
  }

  public updateDevice(
    connectionRequest: ModbusBackendModel.UpdateDeviceRequest,
  ): Observable<any> {
    return this.http.put<any>(
      Location.joinWithSlash(this.baseUrl, "update"),
      connectionRequest,
    );
  }

  public getDevices(): Observable<ModbusBackendModel.GetDevicesResponse> {
    return this.http.get<ModbusBackendModel.GetDevicesResponse>(
      Location.joinWithSlash(this.baseUrl, "devices"),
    );
  }

  public getDevice(
    deviceId: string,
  ): Observable<ModbusBackendModel.GetDeviceResponse> {
    return this.http.get<ModbusBackendModel.GetDeviceResponse>(
      Location.joinWithSlash(this.baseUrl, `devices/${deviceId}`),
    );
  }

  public startAcquisition(
    startRequest: ModbusBackendModel.StartRequest,
  ): Observable<ModbusBackendModel.StartResponse> {
    return this.http.post<ModbusBackendModel.StartResponse>(
      Location.joinWithSlash(this.baseUrl, "start"),
      startRequest,
    );
  }

  public stopAcquisition(
    stopRequest: ModbusBackendModel.StopRequest,
  ): Observable<ModbusBackendModel.StopResponse> {
    return this.http.post<ModbusBackendModel.StopResponse>(
      Location.joinWithSlash(this.baseUrl, "stop"),
      stopRequest,
    );
  }

  public deleteDevice(
    deleteDeviceRequest: ModbusBackendModel.DeleteDeviceRequest,
  ): Observable<ModbusBackendModel.DeleteDeviceResponse> {
    return this.http.delete<ModbusBackendModel.DeleteDeviceResponse>(
      Location.joinWithSlash(
        this.baseUrl,
        `/devices/${deleteDeviceRequest.DeviceId}`,
      ),
    );
  }

  public getChannelData(
    getChannelDataRequest: ModbusBackendModel.GetChannelDataRequest,
  ): Observable<ModbusBackendModel.GetChannelDataResponse> {
    return this.http.post<ModbusBackendModel.GetChannelDataResponse>(
      Location.joinWithSlash(this.baseUrl, "getChannelData"),
      getChannelDataRequest,
    );
  }
}
