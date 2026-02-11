using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Slb.Planck.Apis.AppStore.V1.Messages;

namespace Slb.Planck.Apis.AppStore.V1;

/// <summary>
/// API that provides AppStore capabilities
/// </summary>
[Route("api/appstore")]
public abstract class AppStoreControllerBase : ControllerBase
{
    /// <summary>
    /// Search for plugins in AppStore
    /// </summary>
    /// <param name="request">Plugin Search request</param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    [HttpPost("search")]
    public abstract Task<PluginSearchResponse> Search(PluginSearchRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Download plugin from AppStore
    /// </summary>
    /// <param name="source">Artifactory repo</param>
    /// <param name="id">Plugin id</param>
    /// <param name="version">Plugin version</param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    [HttpGet("download/{source}/{id}/{version}")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(FileStreamResult))]
    public abstract Task<IActionResult> Download(string source, string id, string version, CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns plugin metadata
    /// </summary>
    /// <param name="source">Artifactory repo</param>
    /// <param name="id">Plugin id</param>
    /// <param name="version">Plugin version</param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    [HttpGet("{source}/{id}/{version}")]
    public abstract Task<PluginResponse> GetPlugin(string source, string id, string version, CancellationToken cancellationToken = default);


    /// <summary>
    /// Publish a plugin to store
    /// </summary>
    /// <param name="request">PublishToStore request</param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    [HttpPost("publishToStore")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(void))]
    public abstract Task<ActionResult> PublishToStore(PublishToStoreRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Hide or unhide a release to store
    /// </summary>
    /// <param name="request"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    [HttpPost("hideFromStore")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(void))]
    public abstract Task<ActionResult> HideFromStore(HideFromProductionRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Upload plx file to store
    /// </summary>
    /// <param name="plxFile">Plugin file</param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    [HttpPost("upload")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(void))]
    public abstract Task<IActionResult> Upload(IFormFile plxFile, CancellationToken cancellationToken = default);

}