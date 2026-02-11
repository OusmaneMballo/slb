using System.ComponentModel;
using Slb.Planck.Apis.OpcUa.V1.Messages.Objects;

namespace Slb.Acquisition.OpcUa.Driver;

public partial class OpcUaConnection
{
    private static Softing.Opc.Ua.Client.SecurityPolicy SecurityPolicyMapping(SecurityPolicy policy) =>
        policy switch
        {
            SecurityPolicy.None => Softing.Opc.Ua.Client.SecurityPolicy.None,
            SecurityPolicy.Basic256 => Softing.Opc.Ua.Client.SecurityPolicy.Basic256,
            SecurityPolicy.Basic128Rsa15 => Softing.Opc.Ua.Client.SecurityPolicy.Basic128Rsa15,
            SecurityPolicy.Basic256Sha256 => Softing.Opc.Ua.Client.SecurityPolicy.Basic256Sha256,
            SecurityPolicy.Aes128_Sha256_RsaOaep => Softing.Opc.Ua.Client.SecurityPolicy
                .Aes128_Sha256_RsaOaep,
            SecurityPolicy.Aes256_Sha256_RsaPss => Softing.Opc.Ua.Client.SecurityPolicy
                .Aes256_Sha256_RsaPss,
            _ => throw new InvalidEnumArgumentException(nameof(policy), (int)policy, typeof(SecurityPolicy))
        };

    private static Opc.Ua.MessageSecurityMode SecurityModeMapping(MessageSecurityMode mode) =>
        mode switch
        {
            MessageSecurityMode.None => Opc.Ua.MessageSecurityMode.None,
            MessageSecurityMode.Sign => Opc.Ua.MessageSecurityMode.Sign,
            MessageSecurityMode.SignAndEncrypt => Opc.Ua.MessageSecurityMode.SignAndEncrypt,
            _ => throw new InvalidEnumArgumentException(nameof(mode), (int)mode, typeof(MessageSecurityMode))
        };

}