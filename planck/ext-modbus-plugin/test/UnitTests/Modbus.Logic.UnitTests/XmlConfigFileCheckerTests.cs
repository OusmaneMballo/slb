using System;
using System.IO;

using Microsoft.AspNetCore.Http;

using Slb.Planck.Core.Logging.Abstractions;
using Slb.Planck.Modbus.Logic.Configuration;

namespace Slb.Planck.Modbus.Logic.UnitTest
{
    public class XmlConfigFileCheckerTests
    {
        private XmlConfigFileChecker _fileChecker;

        public XmlConfigFileCheckerTests()
        {
            _fileChecker = new XmlConfigFileChecker(NullLogger.Instance);
        }

        [Fact]
        public void CreationBadParams()
        {
            Assert.Throws<ArgumentNullException>(() => new XmlConfigFileChecker(null));
        }

        [Fact]
        public void GetFileContentBadParam()
        {
            Assert.Throws<ArgumentNullException>(() => _fileChecker.GetFileContent(null));
        }

        [Fact]
        public void ReadContent()
        {
            var stream = GenerateStreamFromString("my file content");
            var file = new FormFile(stream, 0, stream.Length, "a-name", "FileName")
            {
                Headers = new HeaderDictionary(),
                ContentType = "application/xml"
            };

            var content = _fileChecker.GetFileContent(file);
            Assert.Equal("my file content", content);
        }

        [Fact]
        public void CheckXmlBadFormat()
        {
            //Arrange
            var badConf = "my file content";


            var badResponse = _fileChecker.CheckXmlFormat(badConf);

            //act
            //Assert.Throws<ArgumentNullException>(() => _fileChecker.CheckXmlFormat(null));
            Assert.NotEmpty(badResponse);
        }

        [Fact]
        public void CheckXmlGoodFormat()
        {
            var goodConf = TestUtility.GetXmlConfig();
            var goodResponse = _fileChecker.CheckXmlFormat(goodConf);

            Assert.Empty(goodResponse);
        }

        private static Stream GenerateStreamFromString(string s)
        {
            var stream = new MemoryStream();
            var writer = new StreamWriter(stream);
            writer.Write(s);
            writer.Flush();
            stream.Position = 0;
            return stream;
        }
    }
}
