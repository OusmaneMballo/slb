using System.Net;
using System.Security;

namespace Slb.Prism.RO.Service.Fuse.WebApi.Utils;

public static class SecureStringExtensions
{
    public static string ToUnsecuredString(this SecureString secure)
    {
        return new NetworkCredential(string.Empty, secure).Password;
    }
}