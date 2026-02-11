using Azure;

namespace Slb.Prism.RO.Service.Fuse.WebApi.FileStorage;

public interface IFileStorageService
{
    /// <summary>
    /// Uploads the specified file to file storage
    /// </summary>
    /// <param name="container">logical folder name</param>
    /// <param name="fileName">name of the file that is uploaded</param>
    /// <param name="stream">stream representing the file contents</param>
    /// <param name="cancellationToken">token to cancel the operation</param>
    /// <returns>Unique identifier of the file. This Id will be required to download the file.</returns>
    Task<string> Upload(string container, string fileName, Stream stream, CancellationToken cancellationToken = default);

    /// <summary>
    /// Downloads the specified file
    /// </summary>
    /// <param name="container">name of the logical folder the file was stored in</param>
    /// <param name="fileId">unique identifier of the file</param>
    /// <param name="cancellationToken">token to cancel the operation</param>
    /// <returns>Both the file name and a stream representing the file contents. NOTE: the stream that is returned needs to be manually disposed.</returns>
    Task<BlobDownloadResult> Download(string container, string fileId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes specifies file
    /// </summary>
    /// <param name="container">name of the logical folder the file was stored in</param>
    /// <param name="fileId">unique identifier of the file</param>
    /// <param name="cancellationToken">token to cancel the operation</param>
    /// <returns></returns>
    Task Delete(string container, string fileId, CancellationToken cancellationToken = default);
}

public class FileStorageService : IFileStorageService
{
    private readonly IAzureBlobStorage _blobStorage;
    private const string FileNameKey = "fileName";

    public FileStorageService(IAzureBlobStorage blobStorage)
    {
        _blobStorage = blobStorage;
    }

    public async Task<string> Upload(string container, string fileName, Stream stream, CancellationToken cancellationToken = default)
    {
        if (fileName == null) throw new ArgumentNullException(nameof(fileName));
        if (stream == null) throw new ArgumentNullException(nameof(stream));

        var id = Guid.NewGuid().ToString();
        var client = _blobStorage.GetOrCreateContainer(container).GetBlobClient(id);
        var metadata = new Dictionary<string, string>
        {
            {FileNameKey, fileName}
        };
        await client.UploadAsync(content: stream, metadata: metadata, cancellationToken: cancellationToken);

        return id;
    }

    public async Task<BlobDownloadResult> Download(string container, string fileId, CancellationToken cancellationToken = default)
    {
        var client = _blobStorage.GetOrCreateContainer(container).GetBlobClient(fileId);

        var response = await client.DownloadStreamingAsync(cancellationToken: cancellationToken);

        if (!response.HasValue)
            return null;

        var value = response.Value;

        if (!value.Details.Metadata.TryGetValue(FileNameKey, out var fileName))
            throw new InvalidOperationException("could not retrieve file name");

        return new BlobDownloadResult
        {
            FileName = fileName,
            Content = value.Content,
            ContentLength = value.Details.ContentLength,
            ContentType = value.Details.ContentType,
        };
    }

    public async Task Delete(string container, string fileId, CancellationToken cancellationToken = default)
    {
        var client = _blobStorage.GetOrCreateContainer(container).GetBlobClient(fileId);
        try
        {
            var response = await client.DeleteAsync(cancellationToken: cancellationToken);
            if (response.IsError)
                throw new InvalidOperationException($"failed to delete blob entry with id = {fileId}");
        }
        catch (RequestFailedException ex) when (ex.ErrorCode != "BlobNotFound")
        {
            //suppress 
        }
    }
}