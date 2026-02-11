
using Slb.Planck.Tools.PluginCli.Utilities;

using Xunit;

namespace Slb.Planck.Tools.PluginCli.UnitTests
{
    public class VersionsComparatorTests
    {
        [Fact]
        public void CompareSmaller()
        {
            var result = VersionComparator.Compare("1.0.0", "1.0.1");
            Assert.Equal(-1.0, result);
        }

        [Fact]
        public void CompareEqual()
        {
            var result = VersionComparator.Compare("2.0.0", "2.0.0");
            Assert.Equal(0, result);
        }

        [Fact]
        public void CompareGreater()
        {
            var result = VersionComparator.Compare("2.0.0", "1.1.1");
            Assert.Equal(1.0, result);
        }
    }
}
