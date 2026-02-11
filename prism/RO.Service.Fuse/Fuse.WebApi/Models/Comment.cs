namespace Slb.Prism.RO.Service.Fuse.WebApi.Models;

public class Comment
{
    public DateTime CreatedDate { get; set; }

    public User User { get; set; }
    public string Message { get; set; }
}