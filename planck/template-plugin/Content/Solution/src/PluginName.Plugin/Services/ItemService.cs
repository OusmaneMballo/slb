#if(includeDB)
using Slb.Planck.Core.Common;
using Slb.Planck.Core.Logging.Abstractions;
using PluginName.Repository.Domains;
using PluginName.Repository.Repositories;
using Slb.Planck.PluginName.Messages;

namespace Slb.Planck.PluginName.Services
{
    internal class ItemService : IItemService
    {
        private readonly IRepository<Item> _taskItemRepository;
        private readonly ILogger _logger;

        public ItemService(IRepository<Item> taskItemRepository, ILogger logger)
        { 
            _taskItemRepository = taskItemRepository;
            _logger = logger.ThrowIfNull<ILogger>(nameof(logger));

         }

        public void AddItem(CreateItemRequest createTaskItemRequest)
        {
            try
            {
                _logger.LogInformation($"PluginName - ItemService - Add Item");
                var taskItem = new Item(Guid.NewGuid().ToString(), createTaskItemRequest.Title, false);

                _taskItemRepository.AddAsync(taskItem);
            }
            catch (Exception ex)
            {
                _logger.LogInformation($"PluginName - ItemService - Add: {ex.Message}");
                throw new Exception(ex.Message);
            }
        }

        public ListItemResponse GetItems(ListItemRequest listTaskItemRequest)
        {
            try
            {
                _logger.LogInformation($"PluginName - ItemService - Get Items");
                var taskItems = new ListItemResponse { items = _taskItemRepository.GetAllAsync().Result };

                return taskItems;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PluginName - ItemService - {ex.Message}");
                throw new Exception(ex.Message);
            }
        }
    }
}
#endif
