namespace Slb.Planck.Modbus.Logic.ServiceClients;

/// <summary>
/// Contract to monitor the current active well
/// </summary>
public interface IActiveWellWatcher
{
    /// <summary>
    /// event to monitor changes on the current Well ID
    /// </summary>
    event EventHandler WellStateChangedEvent;

    /// <summary>
    /// retrune info about the current active well
    /// </summary>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<ActiveWellContext> GetActiveWellAsync(CancellationToken cancellationToken);
}
