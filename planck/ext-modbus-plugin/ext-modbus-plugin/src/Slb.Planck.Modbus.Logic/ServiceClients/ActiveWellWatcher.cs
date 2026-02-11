using Slb.Planck.Core.Common;
using Slb.Planck.Core.Logging.Abstractions;

using Slb.Planck.Apis.Businesses.Client;
using Slb.Planck.Core.Businesses.Messages.Subscription;
using Slb.Planck.Core.Businesses.Messages.Objects;

namespace Slb.Planck.Modbus.Logic.ServiceClients;

public class ActiveWellWatcher : IActiveWellWatcher, IDisposable
{
    private readonly IBusinessesClient _businessesClient;
    private readonly ILogger _logger;

    private ActiveWellContext _currentWell = null;
    private bool _disposed = false;

    public event EventHandler WellStateChangedEvent;

    public ActiveWellWatcher(IBusinessesClient businessesClient, ILogger logger)
    {
        _businessesClient = businessesClient.ThrowIfNull(nameof(businessesClient));
        _logger = logger.ThrowIfNull(nameof(logger));

        _businessesClient.WellChangedEvent += OnWellChangedEvent;
    }

    public async Task<ActiveWellContext> GetActiveWellAsync(CancellationToken cancellationToken)
    {
        if (null != _currentWell)
        {
            return _currentWell;
        }

        var response = await _businessesClient.GetActiveWellInfoAsync(new(), null, cancellationToken);
        if ((response == null) || (response.ActiveWell == null))
        {
            _logger.LogError($"Unable to find an active Well.");
            return null;
        }
        _currentWell = CreateWellContext(response.ActiveWell);
        return _currentWell;
    }

    private void OnWellChangedEvent(object sender, WellChangedEvent evt)
    {
        if (evt == null || evt.ChangeType != WellChangeType.StateChanged)
        {
            return;
        }

        _logger.LogDebug($"Receive WellChangedEvent. Well:{evt.Well.LegalName}, Change: {evt.ChangeType}");

        if (evt.Well.Status == WellState.NotActive)
        {
            _currentWell = null;
            _logger.LogInformation("Well Deactivation detected.");
        }
        else if (evt.Well.Status == WellState.Active)
        {
            _currentWell = CreateWellContext(evt.Well);
            _logger.LogInformation($"Well Activation detected. New well is: '{evt.Well.LegalName}' ({evt.Well.Uid}).");
        }

        WellStateChangedEvent?.Invoke(this, EventArgs.Empty);
    }

    private static ActiveWellContext CreateWellContext(WellInfo wellInfo)
    {
        return new ActiveWellContext(wellInfo.Uid, wellInfo.ActiveWellbore.Id);
    }

    #region IDisposable
    protected virtual void Dispose(bool disposing)
    {
        if (!_disposed)
        {
            if (disposing)
            {
                _businessesClient.WellChangedEvent -= OnWellChangedEvent;
            }

            _disposed = true;
        }
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    ~ActiveWellWatcher()
    {
        Dispose(false);
    }
    #endregion
}
