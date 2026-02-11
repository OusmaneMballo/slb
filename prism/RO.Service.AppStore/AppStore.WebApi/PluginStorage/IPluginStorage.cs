using Slb.Planck.Apis.AppStore.V1.Messages;

namespace Slb.Prism.RO.Service.AppStore.WebApi.PluginStorage;

/// <summary>
/// Represents the interface for plugin storage.
/// </summary>
public interface IPluginStorage
{
    /// <summary>
    /// Searches for plugins based on the specified search request.
    /// </summary>
    /// <param name="request">The plugin search request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An array of plugins.</returns>
    Task<Plugin[]> Search(PluginSearchRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets the plugin with the specified plugin ID, version, and source.
    /// </summary>
    /// <param name="pluginId">The plugin ID.</param>
    /// <param name="version">The plugin version.</param>
    /// <param name="source">The plugin source.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The plugin response.</returns>
    Task<PluginResponse> GetPlugin(string pluginId, string version, string source, CancellationToken cancellationToken = default);

    /// <summary>
    /// Downloads the plugin with the specified plugin ID, version, and source to the target stream.
    /// </summary>
    /// <param name="pluginId">The plugin ID.</param>
    /// <param name="version">The plugin version.</param>
    /// <param name="source">The plugin source.</param>
    /// <param name="targetStream">The target stream to write the plugin content.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    Task Download(string pluginId, string version, string source, Stream targetStream, CancellationToken cancellationToken = default);

    /// <summary>
    /// Downloads the plugin with the specified plugin ID, version, and source.
    /// </summary>
    /// <param name="pluginId">The plugin ID.</param>
    /// <param name="version">The plugin version.</param>
    /// <param name="source">The plugin source.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A tuple containing the plugin content stream and its length.</returns>
    Task<(Stream, long)> Download(string pluginId, string version, string source, CancellationToken cancellationToken = default);

    /// <summary>
    /// Publishes the plugin with the specified plugin ID and version to the store.
    /// </summary>
    /// <param name="pluginId">The plugin ID.</param>
    /// <param name="version">The plugin version.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    Task PublishToStore(string pluginId, string version, CancellationToken cancellationToken = default);

    /// <summary>
    /// Hide the plugin from the production store by specified the plugin ID and the plugin version
    /// </summary>
    /// <param name="pluginId"></param>
    /// <param name="version"></param>
    /// <param name="isHidden"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task HideFromProduction(string pluginId, string version, bool isHidden, CancellationToken cancellationToken = default);
}
