namespace Slb.Planck.Modbus.Messages;

/// <summary>
/// Anwser to a StartRequest    
/// </summary>
public class StopResponse
{
    /// <summary>
    /// true is the stop was successful
    /// </summary>
    public bool Result { get; set; }
}

