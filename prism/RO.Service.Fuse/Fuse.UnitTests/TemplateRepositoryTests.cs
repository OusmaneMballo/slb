using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Configuration;

using Xunit;
using Moq;

using Slb.Prism.RO.Service.Fuse.WebApi.Models;
using Slb.Prism.RO.Service.Fuse.WebApi.Services;

namespace Slb.Prism.RO.Service.Fuse.UnitTests;


public class TemplateRepositoryTests
{
    private readonly Dictionary<string, string> _inMemoryConfiguration =
        new Dictionary<string, string> {
            {"env", "intro"},
        };

    private readonly TemplateRepository _templateRepository;
    private readonly Mock<ILogger> _loggerMock = new Mock<ILogger>();
    private readonly IConfiguration _configurationStub;

    public TemplateRepositoryTests()
    {
        _configurationStub = new ConfigurationBuilder()
            .AddInMemoryCollection(_inMemoryConfiguration)
            .Build();

        _templateRepository = new TemplateRepository(_configurationStub, _loggerMock.Object);
    }

    [Fact]
    public void RequestTemplate()
    {
        var user = new User()
        {
            DisplayName = "toto",
            Email = "foo.gmail.com"
        };

        string[] userRoles = { "Business", "Technical" };
        var content = _templateRepository.GetTemplateRequestAccess(user, userRoles);

        Assert.NotEmpty(content);
        Assert.Contains("foo.gmail.com", content);
        Assert.Contains("toto", content);
        Assert.Contains("(from INT)", content);
    }
}
