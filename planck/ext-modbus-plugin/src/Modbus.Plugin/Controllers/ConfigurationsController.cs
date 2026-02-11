using Slb.Planck.Core.Common;
using Slb.Planck.Modbus.Logic.DataHandler;
using Slb.Planck.Modbus.Messages;

namespace Slb.Planck.Modbus.Controllers;

[ApiController]
[Route("api/v2/modbus/configurations")]
public class ConfigurationsController : ControllerBase
{
    private readonly IDeviceConfigurationManager _deviceConfigurationManager;

    public ConfigurationsController(IDeviceConfigurationManager deviceConfigurationManager)
    {
        _deviceConfigurationManager = deviceConfigurationManager.ThrowIfNull(nameof(deviceConfigurationManager));
    }

    [HttpPost]
    public async Task<ActionResult<CreateConfigurationResponse>> CreateConfiguration([FromBody] CreateConfigurationRequest request, CancellationToken cancellationToken)
    {
        var result = await _deviceConfigurationManager.Create(request.Title, request.Title, request.Configuration, cancellationToken);
        return Ok(new CreateConfigurationResponse() { ConfigurationId = result });
    }

    [HttpPut("{Id}")]
    public ActionResult<UpdateConfigurationResponse> UpdateConfiguration([FromHeader] string Id, [FromBody] UpdateConfigurationRequest request)
    {
        return new UpdateConfigurationResponse();
    }

    [HttpGet]
    public async Task<ActionResult<GetConfigurationsResponse>> GetAll(CancellationToken cancellationToken)
    {
        var result = await _deviceConfigurationManager.GetAll(cancellationToken);
        return Ok(new GetConfigurationsResponse() { DeviceConfigurations = result });
    }

    [HttpGet("{Id}")]
    public async Task<ActionResult<GetConfigurationResponse>> GetConfiguration(string Id, CancellationToken cancellationToken)
    {
        var result = await _deviceConfigurationManager.Get(Id, cancellationToken);
        return Ok(new GetConfigurationResponse() { Configuration = result });
    }

    [HttpDelete("{Id}")]
    public ActionResult<DeleteConfigurationResponse> DeleteConfiguration(string Id, CancellationToken cancellationToken)
    {
        _deviceConfigurationManager.Delete(Id, cancellationToken);
        return Ok();
    }
}
