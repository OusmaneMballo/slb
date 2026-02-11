using System.Collections.Generic;
using System.Linq;
using Slb.Planck.Core.Application.Hosting.Utility;
using Slb.Planck.Modbus.Logic.Configuration;
using Slb.Planck.Modbus.Logic.DataPublish.Handlers;
using Slb.Planck.Modbus.Messages;

namespace Slb.Planck.Modbus.Controllers;

[ApiController]
[Route("api/v2/modbus")]
public class ModbusController : ControllerBase
{
    private readonly IModbusManager _modbusManager;
    private readonly IRawDataHandler _rawDataHandler;

    public ModbusController(IModbusManager modbusDeviceManager, IRawDataHandler rawDataHandler)
    {
        _modbusManager = modbusDeviceManager;
        _rawDataHandler = rawDataHandler;
    }

    [HttpPost("create")]
    public ActionResult<CreateDeviceResponse> CreateDeviceHandler([FromBody] CreateDeviceRequest request, CancellationToken cancellationToken)
    {
        var result = _modbusManager.Create(request.Name, request.TcpIpAddress, request.Port, cancellationToken);
        if (result == null)
        {
            throw new InvalidOperationException("Failed to create device.");
        }
        return Ok(new CreateDeviceResponse { device = result });
    }

    [HttpPost("start")]
    public ActionResult<StartResponse> StartHandler([FromBody] StartRequest request, CancellationToken cancellationToken)
    {
        var response = new StartResponse() { Result = _modbusManager.StartAcquisition(request.DeviceId, cancellationToken) };
        return Ok(response);
    }

    [HttpPost("stop")]
    public ActionResult<StopResponse> StopHandler([FromBody] StopRequest request, CancellationToken cancellationToken)
    {
        var response = new StopResponse() { Result = _modbusManager.StopAcquisition(request.DeviceId, cancellationToken) };
        return Ok(response);
    }

    [HttpGet("devices/{deviceId}")]
    public ActionResult<GetDeviceResponse> GetDevice(string deviceId, CancellationToken cancellationToken)
    {
        var device = _modbusManager.Get(deviceId, cancellationToken);
        if (device == null)
        {
            return NotFound();
        }
        return Ok(new GetDeviceResponse() { Device = device });
    }

    [HttpPut("update")]
    public IActionResult UpdateDevice([FromBody] UpdateDeviceRequest request, CancellationToken cancellationToken)
    {
        var errors = new List<string>();
        var device = _modbusManager.Update(request.Device, ref errors, cancellationToken);
        if (device == null)
        {
            return BadRequest(errors);
        }
        return Ok(new UpdateDeviceResponse() { Device = device });
    }

    [HttpGet("devices")]
    public ActionResult<GetDevicesResponse> GetAll(CancellationToken cancellationToken)
    {
        var result = _modbusManager.GetAll(cancellationToken);
        return Ok(new GetDevicesResponse() { Devices = result });
    }

    [HttpDelete("devices/{deviceId}")]
    public ActionResult<DeleteDeviceResponse> DeleteDevice(string deviceId, CancellationToken cancellationToken)
    {
        _modbusManager.Delete(deviceId, cancellationToken);
        return Ok();
    }

    [HttpGet("downloadConfiguration/{deviceId}")]
    public IActionResult DownloadConfiguration(string deviceId, CancellationToken cancellationToken)
    {
        var buffer = _modbusManager.GetConfiguration(deviceId, cancellationToken);
        if (!buffer.IsEmpty())
        {
            return FileDownload.Transfer(buffer, "configuration.json");
        }
        return NotFound();
    }

    [HttpPost("getChannelData")]
    public ActionResult<GetChannelDataResponse> GetChannelData(GetChannelDataRequest getChannelDataRequest, CancellationToken cancellationToken)
    {
        var result = _rawDataHandler.GetLatestChannelData(getChannelDataRequest.DeviceID);
        return Ok(new GetChannelDataResponse() { DeviceID = getChannelDataRequest.DeviceID, ChannelData = result });
    }
}
