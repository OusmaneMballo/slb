using Slb.Planck.Core.Common;
using Slb.Planck.Core.Logging.Abstractions;
using Microsoft.EntityFrameworkCore;
using PluginName.Repository.Data;
using PluginName.Repository.Domains;

namespace PluginName.Repository.Repositories
{
    public class ItemRepository : IRepository<Item>
    {
        private readonly DatabaseContext _databaseContext;
        private readonly ILogger _logger;

        public ItemRepository(DatabaseContext databaseContext, ILogger logger)
        {
            _databaseContext = databaseContext;
            _logger = logger.ThrowIfNull<ILogger>(nameof(logger));
        }

        public async Task AddAsync(Item entity)
        {
            if (entity == null)
            {
                _logger.LogInformation($"PluginName - ItemRepository - Add: ArgumentNullException: {nameof(entity)}");
                throw new ArgumentNullException(nameof(entity));
            } 

            _logger.LogInformation($"PluginName - ItemRepository - Add Item entity");
            await _databaseContext.Items.AddAsync(entity);
            _databaseContext.SaveChanges();
        }
        public void Delete(Item entity)
        {
            if (entity == null)
            {
                _logger.LogInformation($"PluginName - ItemRepository - Delete: ArgumentNullException {nameof(entity)}");
                throw new ArgumentNullException();
            }

            _logger.LogInformation($"PluginName - ItemRepository - Add Item entity");
            _databaseContext.Items.Remove(entity);
            _databaseContext.SaveChanges();

        }
        public async Task<IEnumerable<Item>> GetAllAsync()
        {
            _logger.LogInformation($"PluginName - ItemRepository - Get Item entities");
            return await _databaseContext.Items.ToListAsync();
        }
        public Task<Item> GetByIdAsync(string id) => throw new NotImplementedException();
        public void UpdateAsync(Item entity) => throw new NotImplementedException();
    }
}
