using Microsoft.AspNetCore.Http;

namespace Slb.Planck.Modbus.Logic.Configuration
{
    /// <summary>
    /// Get the content of an uploaded file.
    /// </summary>
    public interface IXmlConfigFileChecker
    {
        /// <summary>
        /// Get the content of an uploaded file.
        /// </summary>
        /// <param name="file"></param>
        /// <returns></returns>
        string GetFileContent(IFormFile file);
        /// <summary>
        /// Verify if the configuration format is valid
        /// </summary>
        /// <param name="file"></param>
        /// <returns></returns>
        string CheckXmlFormat(string fileContent);
    }
}
