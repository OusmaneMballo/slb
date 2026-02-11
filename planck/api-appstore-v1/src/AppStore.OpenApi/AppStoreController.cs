using Microsoft.AspNetCore.Mvc;
using NSwag.Annotations;
using Slb.Planck.Apis.AppStore.V1;
using Slb.Planck.Apis.AppStore.V1.Messages;
using Slb.Planck.Apis.OpenApi;

namespace Slb.Planck.Apis.AppStore.OpenApi;

[ApiController]
[OpenApiTag("AppStore", Description = "Plugins AppStore")]
public class AppStoreController : AppStoreControllerBase
{
    /// <inheritdoc />
    public override Task<PluginSearchResponse> Search(PluginSearchRequest request, CancellationToken cancellationToken = default) => throw new NotImplementedException();

    /// <inheritdoc />
    [HeaderParameter("Range")]
    public override Task<IActionResult> Download(string source, string id, string version, CancellationToken cancellationToken = default) => throw new NotImplementedException();

    /// <inheritdoc />
    public override Task<PluginResponse> GetPlugin(string source, string id, string version, CancellationToken cancellationToken = default) => throw new NotImplementedException();
    
    /// <inheritdoc />
    public override Task<ActionResult> PublishToStore(PublishToStoreRequest request, CancellationToken cancellationToken = default) => throw new NotImplementedException();

    /// <inheritdoc />
    public override Task<ActionResult> HideFromStore(HideFromProductionRequest request, CancellationToken cancellationToken = default) => throw new NotImplementedException();

    /// <inheritdoc />
    public override Task<IActionResult> Upload(IFormFile plxFile, CancellationToken cancellationToken = default) => throw new NotImplementedException();
}