using AutoMapper;

using Slb.Planck.Apis.AppStore.Client;
using Slb.Prism.RO.Service.Fuse.WebApi.Models;

using AppStoreMessage = Slb.Planck.Apis.AppStore.V1.Messages;

namespace Slb.Prism.RO.Service.Fuse.WebApi.Services;

public interface IAppStoreService
{
    public Task PublishToStore(Build build, CancellationToken cancellationToken);
}

public class AppStoreService : IAppStoreService
{
    private readonly IAppStoreRpcClient _appStoreClient;
    private readonly IAuditLogService _auditLogService;
    private readonly IMapper _mapper;
    private readonly ILogger<IAppStoreService> _logger;

    public AppStoreService(
        IAppStoreRpcClient appStoreClient,
        IAuditLogService auditLogService,
        IMapper mapper,
        ILogger<IAppStoreService> logger)
    {
        _appStoreClient = appStoreClient ?? throw new ArgumentNullException(nameof(appStoreClient));
        _auditLogService = auditLogService ?? throw new ArgumentNullException(nameof(auditLogService));
        _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task PublishToStore(Build build, CancellationToken cancellationToken)
    {
        var request = new AppStoreMessage.PublishToStoreRequest()
        {
            Id = build.PluginId,
            Version = build.Version,
        };

        try
        {
            await _auditLogService.Log(build, $"Pushing '${build.Id}/${build.Version}' to production store...");
            //todo: void method for now 
            await _appStoreClient.PublishToStoreAsync(request, cancellationToken);
            await _auditLogService.Log(build, $"Build '${build.Id}/${build.Version}' has been pushed to production store.");
        }
        catch (Exception ex)
        {
            _logger.LogError($"Failed to push build {build.Id}/{build.Version} to production store. {ex.Message}");
            throw new ProblemDetailsException($"Unable to publish the plugin to production.");
        }
    }
}
