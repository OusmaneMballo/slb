namespace PluginName.Repository.Domains;
public class Item
{
    public string Id { get; set; }

    public string Title { get; set; }

    public bool IsDone { get; set; }

    
    public Item(string id, string title, bool isDone)
    {
        Id = id;
        Title = title;
        IsDone = isDone;
    }

}

