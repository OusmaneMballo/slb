using System.Threading.Tasks;

using Moq;

using Slb.Planck.Apis.Businesses.Client;
using Slb.Planck.Core.Businesses.Messages.Reader;
using Slb.Planck.Core.Businesses.Messages.Objects;
using Slb.Planck.Core.Logging.Abstractions;

using Slb.Planck.Modbus.Logic.ServiceClients;

namespace Slb.Planck.Modbus.Logic.UnitTest;

public class ActiveWellWatcherTests
{
    public ActiveWellWatcherTests()
    { }

    [Fact]
    public async void ActiveWell()
    {
        var businessesClientMock = new Mock<IBusinessesClient>();

        GetActiveWellInfoResponse response = new GetActiveWellInfoResponse()
        {
            ActiveWell = new WellInfo()
            {
                Uid = "12345",
                ActiveWellbore = new WellboreInfo() 
                { 
                    Id = "abcd" 
                }
            }
        };

        businessesClientMock.Setup(
            m => m.GetActiveWellInfoAsync(
                It.IsAny<GetActiveWellInfoRequest>(),
                It.IsAny<string>(),
                It.IsAny<CancellationToken>()
                ))
            .Returns(() => Task.FromResult(response));

        var tstObj = new ActiveWellWatcher(businessesClientMock.Object, NullLogger.Instance);

        var result = await tstObj.GetActiveWellAsync(CancellationToken.None);

        Assert.Equal("12345", result.WellId);
        Assert.Equal("abcd", result.WellboreId);
    }
}
