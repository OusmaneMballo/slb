using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Slb.Planck.Apis.AppStore.V1.Messages;

/// <summary>
/// Request to hide or unhide a release to production store
/// </summary>
public class HideFromProductionRequest
{
    /// <summary>
    /// Release Id
    /// </summary>
    public string Id { get; set; }
    /// <summary>
    /// Release version
    /// </summary>
    public string Version { get; set; }
    /// <summary>
    /// Release status. Prop used to do a roll-back
    /// </summary>
    public bool IsHidden { get; set; }
}
