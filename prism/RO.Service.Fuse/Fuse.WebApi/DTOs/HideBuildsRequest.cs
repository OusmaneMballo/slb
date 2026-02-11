namespace Slb.Prism.RO.Service.Fuse.WebApi.DTOs
{
    public class HideBuildsRequest
    {
        /// <summary>
        /// List of build ids to hide/unhide from the store
        /// </summary>
        public string[] BuildsId { get; set; }
        /// <summary>
        /// True to hide, false to unhide
        /// </summary>
        public bool isHidden { get; set; }
    }
}
