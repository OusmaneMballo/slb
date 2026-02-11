using System.Threading.Tasks;

using Moq;

using Slb.Planck.Apis.TimeData.Client;

using Slb.Planck.Core.Logging.Abstractions;
using Slb.Planck.Core.TimeData.Messages.Context;
using Slb.Planck.Core.TimeData.Messages.Context.Objects;

using Slb.Planck.Modbus.Logic.ServiceClients;

namespace Slb.Planck.Modbus.Logic.UnitTest
{
    public class TimeDataWriterTests
    {
        private readonly Mock<ITimeDataClient> _timeDataClientMock;
        private readonly Mock<ILogger> _loggerMock;

        private TimeDataClientService _timeDataClient;

        public TimeDataWriterTests()
        {
            _timeDataClientMock = new Mock<ITimeDataClient>();
            _loggerMock = new Mock<ILogger>();

            _timeDataClient = new TimeDataClientService(_timeDataClientMock.Object, _loggerMock.Object);
        }

        [Fact]
        public async void CreateWriterContextAsync()
        {
            var response = new GetOrCreateWriterContextResponse()
            {
                Context = new TimeContext()
                {
                    Id = "abcd"
                }
            };

            _timeDataClientMock.Setup(
                m => m.GetOrCreateWriterContextAsync(It.IsAny<GetOrCreateWriterContextRequest>(), It.IsAny<CancellationToken>())
            ).Returns(Task.FromResult(response));

            var result = await _timeDataClient.CreateWriterContextAsync("1234", "DEvice1", new CancellationToken());
            Assert.Equal("abcd", result);

            _timeDataClientMock.Verify(
                m => m.GetOrCreateWriterContextAsync(It.IsAny<GetOrCreateWriterContextRequest>(), It.IsAny<CancellationToken>()),
                Times.Once());
        }
    }
}
