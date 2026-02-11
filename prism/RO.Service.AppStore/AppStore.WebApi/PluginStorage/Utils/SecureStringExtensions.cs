using System.Runtime.InteropServices;
using System.Security;

namespace Slb.Prism.RO.Service.AppStore.WebApi.PluginStorage.Utils
{
    public static class SecureStringExtensions
    {
        public static string MarshalToString(this SecureString secureString)
        {
            if (secureString == null || secureString.Length == 0)
                return string.Empty;
            
            IntPtr intPtr = IntPtr.Zero;
            try
            {
                intPtr = Marshal.SecureStringToGlobalAllocUnicode(secureString);
                return Marshal.PtrToStringUni(intPtr);
            }
            finally
            {
                if (intPtr != IntPtr.Zero)
                {
                    Marshal.ZeroFreeGlobalAllocUnicode(intPtr);
                }
            }
        }

    }
}
