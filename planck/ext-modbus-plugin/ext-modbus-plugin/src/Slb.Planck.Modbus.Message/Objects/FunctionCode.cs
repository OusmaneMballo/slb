namespace Slb.Planck.Modbus.Messages.Objects;

/// <summary>
/// the different modbus function supported
/// </summary>
public enum FunctionCode
{
    /// <summary>
    /// coil
    /// </summary>
    Coil = 1,

    /// <summary>
    /// discrete
    /// </summary>
    Discrete = 2,

    /// <summary>
    /// holding
    /// </summary>
    Holding = 3,

    /// <summary>
    /// input
    /// </summary>
    Input = 4
}
