using Slb.Planck.Core.Common;
using Slb.Planck.Core.Logging.Abstractions;

namespace Slb.Planck.PluginName.Services
{
    public class MessageService : IMessageService
    {
        private readonly ILogger _logger;

        public MessageService(ILogger logger) => _logger = logger.ThrowIfNull<ILogger>(nameof(logger));


        public string GetMessage()
        {
            _logger.LogInformation($"PluginName - MessageService - Get message");
            return "Hello from PluginName..";
        }
    }
}
