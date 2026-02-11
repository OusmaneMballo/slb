namespace Slb.Planck.Modbus.Messages;

/// <summary>
/// Answer to a StartRequest
/// </summary>
public class StartResponse
{
    /// <summary>
    /// true is the start was successful
    /// </summary>
    public bool Result { get; set; }
}
