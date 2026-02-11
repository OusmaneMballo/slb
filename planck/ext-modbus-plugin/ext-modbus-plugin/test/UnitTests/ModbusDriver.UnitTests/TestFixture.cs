using System;

using Xunit;

namespace Slb.Planck.Modbus.ModbusDriver.UnitTests;

class TestFixture : IDisposable
{
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
    }
}

[CollectionDefinition("Modbus.UnitTest.Collection")]
public class ModbusTestCollection : ICollectionFixture<TestFixture>
{
    // empty class intended to define the [CollectionDefinition] and 
    // the ICollectionFixture<> interfaces.
    // All tests in this assembly should run in SEQUENTIAL mode
}
