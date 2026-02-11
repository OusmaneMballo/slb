namespace Slb.Planck.Modbus.Logic.ServiceClients;

/// <summary>
/// minimum WellInfo needed
/// </summary>
/// <param name="WellId"></param>
/// <param name="WellboreId"></param>
public record ActiveWellContext(string WellId, string WellboreId)
{
}
