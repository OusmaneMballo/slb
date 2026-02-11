using System.IO;

using Microsoft.AspNetCore.Http;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

using Moq;

using Modbus.Repository.DataBase;
using Modbus.Repository.Repositories;

namespace Slb.Planck.Modbus.Logic.UnitTest;

public static class TestUtility
{
    public static IFormFile CreateIFormFile()
    {
        var xmlConfig = GetXmlConfig();
        var stream = new MemoryStream();
        var writer = new StreamWriter(stream);
        writer.Write(xmlConfig);
        writer.Flush();
        stream.Position = 0;

        var file = new FormFile(stream, 0, stream.Length, "a-name", "FileName")
        {
            Headers = new HeaderDictionary(),
            ContentType = "application/xml"
        };
        return file;
    }

    public static string GetXmlConfig()
    {
        return File.ReadAllText("Data\\modbus-config-ad66-test.xml");
    }

    public static DeviceRepository CreateTestDatabase()
    {
        var dbConnection = new SqliteConnection("DataSource=:memory:");
        dbConnection.Open();

        var dbOptions = new DbContextOptionsBuilder<DatabaseContext>().UseSqlite(dbConnection).Options;
        var dbContext = new DatabaseContext(dbOptions);
        dbContext.Database.EnsureCreated();

        var serviceScopeMock = new Mock<IServiceScope>();
        serviceScopeMock.Setup(s => s.ServiceProvider.GetService(typeof(DatabaseContext))).Returns(dbContext);

        var serviceScopeFactoryMock = new Mock<IServiceScopeFactory>();
        serviceScopeFactoryMock.Setup(f => f.CreateScope()).Returns(serviceScopeMock.Object);

        return new DeviceRepository(serviceScopeFactoryMock.Object);
    }
}