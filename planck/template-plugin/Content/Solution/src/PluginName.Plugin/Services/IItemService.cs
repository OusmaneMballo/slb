#if(includeDB)
using Slb.Planck.PluginName.Messages;

namespace Slb.Planck.PluginName.Services
{
    public interface IItemService
    {
        public void AddItem(CreateItemRequest createItemRequest);
        public ListItemResponse GetItems(ListItemRequest listItemRequest);
    }
}
#endif