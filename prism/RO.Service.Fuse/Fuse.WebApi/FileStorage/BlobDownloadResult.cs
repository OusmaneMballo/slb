namespace Slb.Prism.RO.Service.Fuse.WebApi.FileStorage
{
    public class BlobDownloadResult
    {
        /// <summary>
        /// Content.
        /// </summary>
        public Stream Content { get; internal set; } 
        
        /// <summary>
        /// The number of bytes present in the response body.
        /// </summary>
        public long ContentLength { get; internal set; }

        /// <summary>
        /// The media type of the body of the response. For Download Blob this is 'application/octet-stream'
        /// </summary>
        public string ContentType { get; internal set; }

        /// <summary>
        /// Filename
        /// </summary>
        public string FileName { get; internal set; }
    }
}
