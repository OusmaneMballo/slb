namespace Slb.Prism.RO.Service.Fuse.WebApi.DTOs
{
    public class UserPreferenceCreate : UserPreferenceEdit
    {
        public string UserId { get; set; }
    }

    public class UserPreferenceEdit
    {
        public string Theme { get; set; }

        public string Role { get; set; }

        public string[] FavoritePlugins { get; set; }
    }
}
