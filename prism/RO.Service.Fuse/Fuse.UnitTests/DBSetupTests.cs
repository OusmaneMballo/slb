using System.Net;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

using Xunit;
using Moq;

using Slb.Prism.Shared.Library.MongoDB;
using Slb.Prism.Shared.Library.Discovery.Resolver;
using Slb.Prism.RO.Service.Fuse.WebApi.DB;

using MongoDB.Bson.Serialization.Conventions;
using MongoDB.Bson.Serialization.IdGenerators;
using MongoDB.Bson.Serialization.Serializers;
using MongoDB.Bson.Serialization;

namespace Slb.Prism.RO.Service.Fuse.UnitTests;

public class DBSetupTests
{
    private IServiceCollection _services;
    private IConfiguration _configuration;
    private Mock<ISecretResolver> _mockSecretResolver;
    private Mock<IEntitiesConfiguration> _mockEntitiesConfiguration;

    private const string Environment = "TestEnv";
    private const string DatabaseId = "DatabaseId";

    private const string ConnectionString = "mongodb://localhost";
    private const string DatabaseName = "DatabaseName";

    public DBSetupTests()
    {
        _services = new ServiceCollection();
        _services.AddLogging();
        _services.AddSingleton<ILoggerFactory, NullLoggerFactory>();

        _configuration = CreateConfiguration(new()
            {
                { "env", Environment },
                { "Database:MongoConfig:DatabaseId", DatabaseId }
            });

        _mockSecretResolver = new();
        _mockSecretResolver.Setup(resolver => resolver.GetSecretAsync(It.Is<string>(value =>
            value == $"{Environment}-Mongo-{DatabaseId}-ReadWrite-ConnectionString")))
            .ReturnsAsync(new NetworkCredential("", ConnectionString).SecurePassword);
        _mockSecretResolver.Setup(resolver => resolver.GetSecretAsync(It.Is<string>(value =>
            value == $"{Environment}-Mongo-{DatabaseId}-ReadWrite-DatabaseName")))
            .ReturnsAsync(new NetworkCredential("", DatabaseName).SecurePassword);

        _services.AddSingleton(_mockSecretResolver.Object);

        _mockEntitiesConfiguration = new();
    }

    [Fact]
    public void AddDbServices_NullServices_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => DbSetup.AddDbServices(_services, null, _mockEntitiesConfiguration.Object));
        Assert.Throws<ArgumentNullException>(() => DbSetup.AddDbServices(_services, _configuration, null));
    }

    [Fact]
    public void Toto()
    {
        DbSetup.AddDbServices(_services, _configuration, _mockEntitiesConfiguration.Object);

        IConventionPack conventionPack = ConventionRegistry.Lookup(typeof(DbEntityBase));
        bool camelCaseConventionExists = conventionPack.Conventions.Any(convention => convention.Name == new CamelCaseElementNameConvention().Name);
        Assert.True(camelCaseConventionExists);

        IIdGenerator idGenerator = BsonSerializer.LookupIdGenerator(typeof(string));
        Assert.IsType<StringObjectIdGenerator>(idGenerator);

        IBsonSerializer decimalSerializer = BsonSerializer.LookupSerializer(typeof(decimal));
        Assert.IsType<DecimalSerializer>(decimalSerializer);

        BsonClassMap classMap = BsonClassMap.LookupClassMap(typeof(DbEntityBase));
        IBsonSerializer idMemberMapSerializer = classMap.IdMemberMap.GetSerializer();
        Assert.IsType<StringSerializer>(idMemberMapSerializer);

        _mockEntitiesConfiguration.Verify(entitiesConfiguration => entitiesConfiguration.Setup(
            It.IsAny<IEntitiesSetup>()
        ), Times.Once);

        ServiceProvider serviceProvider = _services.BuildServiceProvider();
        Assert.NotNull(serviceProvider.GetService<IDatabaseClient>());
    }

    private static IConfiguration CreateConfiguration(Dictionary<string, string> configuration)
    {
        return new ConfigurationBuilder().AddInMemoryCollection(configuration).Build();
    }
}
