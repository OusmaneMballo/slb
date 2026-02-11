using System.IO;
using System.Xml.Linq;
using System.Xml.Schema;
using Microsoft.AspNetCore.Http;

using Slb.Planck.Core.Common;
using Slb.Planck.Core.Logging.Abstractions;

namespace Slb.Planck.Modbus.Logic.Configuration;

public class XmlConfigFileChecker : IXmlConfigFileChecker
{
    private readonly ILogger _logger;

    public XmlConfigFileChecker(ILogger logger)
    {
        _logger = logger.ThrowIfNull(nameof(logger));
    }

    public string GetFileContent(IFormFile file)
    {
        if (file == null)
        {
            _logger.LogError("XmlConfigFileChecker - no config file specified");
            throw new ArgumentNullException(nameof(file));
        }

        var content = GetByteArrayFromFormFile(file);
        if (string.IsNullOrEmpty(content))
        {
            _logger.LogError("XmlConfigFileChecker - the config file is empty");
        }

        return content;
    }

    private static string GetByteArrayFromFormFile(IFormFile formFile)
    {
        using var target = new MemoryStream();
        formFile.CopyTo(target);
        return System.Text.Encoding.Default.GetString(target.ToArray());
    }

    private static void ValidationEventHandler(object sender, ValidationEventArgs e)
    {
        throw new InvalidOperationException(e.Message);
    }

    public string CheckXmlFormat(string fileContent)
    {
        if (string.IsNullOrEmpty(fileContent))
        {
            var err = "XmlConfigFileChecker - the  file config is empty";
            _logger.LogError(err);
            return err;
        }

        try
        {
            var schemaPath = Path.Combine(AppContext.BaseDirectory, "Data\\ModBus_Equipment_Definition.xsd");
            var schema = new XmlSchemaSet();
            schema.Add("", schemaPath);

            TextReader reader = new StringReader(fileContent);
            var xDocument = XDocument.Load(reader);
            xDocument.Validate(schema, ValidationEventHandler);
            return string.Empty;
        }
        catch (Exception ex)
        {
            _logger.LogError($"XmlConfigFileChecker - {ex.Message}");
            return $"File configuration invalid: {ex.Message}";
        }
    }
}