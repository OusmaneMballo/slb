using System.Text;
using Microsoft.Extensions.Logging;
using Opc.Ua;
using Slb.Planck.Apis.OpcUa.V1.Messages.Objects;
using Slb.Planck.Apis.OpcUa.V1.Messages.Rpc;
using Softing.Opc.Ua.Client;

namespace Slb.Acquisition.OpcUa.Driver;

public partial class OpcUaConnection : IOpcUaConnection
{
    private readonly UaApplication _application;
    private readonly ILogger _logger;
    private ClientSession? _session;

    public OpcUaConnection(UaApplication application, ILogger<OpcUaConnection> logger)
    {
        _application = application;
        _logger = logger;
    }

    internal async Task<ServerCertInfo?> ConnectAnonymouslyAsync(ConnectAnonymouslyRequest request, CancellationToken token = default)
    {
        try
        {
            var securityPolicy = SecurityPolicyMapping(request.SecurityPolicy);
            var securityMode = SecurityModeMapping(request.SecurityMode);
            // create the session object with anonymous login    
            _session = _application.CreateSession(request.Uri, securityMode, securityPolicy, MessageEncoding.Binary);

            _session.SessionName = request.ApplicationId;

            ServerCertInfo? cert = null;

            // note: the event is scheduled synchronously during ConnectAsync
            void OnCertificateValidation(CertificateValidator s, CertificateValidationEventArgs e)
            {
                token.Register(
                    DisconnectAsync().GetAwaiter().GetResult
                );
                
                cert = null;
                _application.Configuration.CertificateValidator.CertificateValidation -=
                    OnCertificateValidation;

                var error = e.Error;
                if (error != null)
                {
                    var info = new StringBuilder("error info: ");
                    while (error != null)
                    {
                        info.Append(error);
                        error = error.InnerResult;
                    }
                    _logger.LogError("Server cert validation: {info}", info);
                    return;
                }

                _logger.LogInformation("Validate server certificate! Subject: {subject}; Issuer: {issuer}; Valid From: {validFrom}; Valid To: {validTo}; Thumbprint: {thumbprint}", e.Certificate.Subject, e.Certificate.Subject == e.Certificate.Issuer ? "Self-signed" : e.Certificate.Issuer, e.Certificate.NotBefore, e.Certificate.NotAfter, e.Certificate.Thumbprint);

                if (request.AutoTrustOpcUaServerCert)
                {
                    // to accept the server cert directly
                    e.Accept = true;
                    return;
                }

                cert = new()
                {
                    Issuer = e.Certificate.Issuer,
                    Subject = e.Certificate.Subject,
                    Thumbprint = e.Certificate.Thumbprint,
                    StartDate = e.Certificate.NotBefore,
                    EndDate = e.Certificate.NotAfter,
                };

                // todo: notify to the client in v2 to let the user to review the server cert and then determine whether to trust it
            }
            _application.Configuration.CertificateValidator.CertificateValidation += OnCertificateValidation;
            _logger.LogInformation("Trying to connect to {Uri}", request.Uri);
            await _session.ConnectAsync(false, true).ConfigureAwait(false);
            _logger.LogInformation("Session is connected, {Uri}", request.Uri);

            IsConnected = true;
            return cert;
        }
        catch (Exception ex)
        {
            _logger.LogError("CreateSession: {exception}", ex);

            if (_session != null)
            {
                _session.Dispose();
                _session = null;
            }

            throw;
        }
    }

    public bool IsConnected { get; private set; }

    public async Task DisconnectAsync()
    {
        try
        {
            if (_session != null)
            {
                await _session.DisconnectAsync(true).ConfigureAwait(false);
                _session.Dispose();
                _session = null;
                IsConnected = false;
                _logger.LogInformation("Session is disconnected.");
                return;
            }
            _logger.LogInformation("Session already disconnected.");
        }
        catch (Exception ex)
        {
            _logger.LogError("Error while disconnect OpcUa server: {exception}", ex);
        }
    }
}