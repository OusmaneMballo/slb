using System.Collections.Concurrent;
using Azure.Storage.Blobs;
using Slb.Prism.RO.Service.Fuse.WebApi.Utils;

namespace Slb.Prism.RO.Service.Fuse.WebApi.FileStorage;

public interface IAzureBlobStorage
{
    BlobContainerClient GetOrCreateContainer(string containerName);
}

public class AzureBlobStorage : IAzureBlobStorage
{
    private readonly ConcurrentDictionary<string, BlobContainerClient> _containers = new();
    private readonly Lazy<BlobServiceClient> _serviceClient;
    private BlobServiceClient ServiceClient => _serviceClient.Value;

    public AzureBlobStorage(IConfigResolver configResolver)
    {
        _serviceClient = new Lazy<BlobServiceClient>(() =>
        {
            var connectionString = configResolver.StorageAccountConnectionString.ToUnsecuredString();

            return new BlobServiceClient(connectionString);
        });
    }

    public BlobContainerClient GetOrCreateContainer(string containerName)
    {
        var client = _containers.GetOrAdd(containerName, name =>
        {
            var c = ServiceClient.GetBlobContainerClient(name);
            c.CreateIfNotExists();
            return c;
        });

        return client;
    }
}