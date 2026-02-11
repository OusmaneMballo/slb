#if(includeDB)
using PluginName.Repository.Domains;

namespace Slb.Planck.PluginName.Messages
{
    public class ListItemResponse
    {
        public IEnumerable<Item> items { get; set; }
    }
}
#endif
