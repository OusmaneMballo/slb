using Xunit;

using Slb.Planck.Tools.PluginCli.Services;

namespace Slb.Planck.Tools.PluginCli.UnitTests
{
    public class EnvironmentCheckerTests
    {
        [Fact]
        public void ExtractVersionCorrect()
        {
            var result = EnvironmentChecker.ExtractVersionNumber("6.0.417 [C:\\Program Files\\dotnet\\sdk]");
            Assert.Equal("6.0.417", result);
        }

        [Fact]
        public void ExtractVersionFailed()
        {
            var result = EnvironmentChecker.ExtractVersionNumber("6.a.417 [C:\\Program Files\\dotnet\\sdk]");
            Assert.Empty(result);
        }
    }
}
