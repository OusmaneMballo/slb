using System.Net;
using System.Net.Mime;
using Microsoft.AspNetCore.Mvc;
using Slb.Planck.Apis.AppStore.V1;
using Slb.Planck.Apis.AppStore.V1.Messages;
using Slb.Prism.RO.Service.AppStore.WebApi.PluginStorage;

namespace Slb.Prism.RO.Service.AppStore.WebApi.Controllers
{
    /// <inheritdoc />
    [ApiController]
    public class PluginStorageController : AppStoreControllerBase
    {
        private readonly IPluginStorage _pluginStorage;

        public PluginStorageController(IPluginStorage pluginStorage)
        {
            _pluginStorage = pluginStorage;
        }

        /// <inheritdoc />
        public override async Task<PluginSearchResponse> Search(PluginSearchRequest request, CancellationToken cancellationToken = default)
        {
            if (request == null) throw new ArgumentNullException(nameof(request));

            return new PluginSearchResponse { Plugins = await _pluginStorage.Search(request, cancellationToken) };
        }

        /// <inheritdoc />
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(FileStreamResult))]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public override async Task<IActionResult> Download(string source, string id, string version, CancellationToken cancellationToken = default)
        {
            try
            {
                var fileName = string.Join("_", $"{id}-{version}".Split(Path.GetInvalidFileNameChars())) + ".plx";
                var (stream, length) = await _pluginStorage.Download(id, version, source, cancellationToken);
                return File(stream, MediaTypeNames.Application.Octet, fileName);
            }
            catch (HttpRequestException ex)
            {
                if (ex.StatusCode == HttpStatusCode.NotFound)
                    return new NotFoundResult();
                throw;
            }
        }

        /// <inheritdoc />
        public override Task<PluginResponse> GetPlugin(string source, string id, string version, CancellationToken cancellationToken = default)
            => _pluginStorage.GetPlugin(id, version, source, cancellationToken);

        /// <inheritdoc />
        public override async Task<ActionResult> PublishToStore(PublishToStoreRequest request, CancellationToken cancellationToken = default)
        {
            try
            {
                await _pluginStorage.PublishToStore(request.Id, request.Version, cancellationToken);
                return Ok(); // return OK with code 200
            }
            catch (Exception)
            {
                return new NotFoundResult();
            }
        }

        /// <inheritdoc />
        public override async Task<ActionResult> HideFromStore(HideFromProductionRequest request, CancellationToken cancellationToken = default(CancellationToken))
        {
            try
            {
                await _pluginStorage.HideFromProduction(request.Id, request.Version, request.IsHidden, cancellationToken);
                return Ok(); // return OK with code 200
            }
            catch (Exception)
            {
                return new NotFoundResult();
            }
        }
    }
}
