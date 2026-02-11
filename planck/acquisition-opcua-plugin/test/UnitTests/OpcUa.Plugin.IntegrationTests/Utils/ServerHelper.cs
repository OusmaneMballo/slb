namespace OpcUa.Plugin.Full.UnitTests.Utils;

public class ServerHelper
{
    public static void StartServer()
    {
        //note: may need to config the app in the firewall to make the test work
        var pInfo = new ProcessStartInfo
        {
            UseShellExecute = true,
            CreateNoWindow = false,
            WindowStyle = ProcessWindowStyle.Normal,
            WorkingDirectory = "OpcUaTestServer",
            FileName = "OpcUaTestServer.exe"
        };

        Process.Start(pInfo);
    }
    public static void StopServer()
    {
        foreach (var process in Process.GetProcessesByName("OpcUaTestServer"))
        {
            process.Kill();
        }
    }

}