# Integration Tests

To run integration tests, the pipeline will use the choco-version of the plugin to install in a test environment.

## Creating choco

To do that, you have to add `createPluginChoco: 'true'` to your plugin's entry in `_config/build.yaml` [file](https://dev.azure.com/slb1-swt/Planck/_git/planck?path=/_config/build.yaml&version=GBmaster&line=92&lineEnd=92&lineStartColumn=5&lineEndColumn=22&lineStyle=plain&_a=contents) (there are examples in there).

## Adding the plugin to the RD

For DrillOps RD [chocolatey.sls](https://dev.azure.com/slb1-swt/Planck/_git/release-definition-drillops?path=/drillops/release/artifacts/chocolatey.sls), have your plugin listed before Allegro services. The version should be the version of the plugin's choco package.

## Waiting for the plugin

In the test fixture of your integration test project, you have to wait until the plugin is enabled to make sure the tests won't break because the plugin hasn't been fully loaded yet.

Also, get the plugin URI as given by Identity service.

```C#
public TestFixture()
{
    var pluginName = "ABC.Plugin";
    Toolbox = new Toolbox();

    var waitEnabled = Toolbox.Clients.PluginClient.WaitUntilPluginIsInStatus(pluginName, PluginStatus.Enabled, TimeSpan.FromSeconds(10));
    Assert.True(waitEnabled);

    var plugins = Toolbox.Clients.PluginClient.GetPlugins();
    var pluginUri = plugins.Where(x => x.Name == pluginName).Select(x => x.Details.Uri).FirstOrDefault(); // uri given by identity, ex: http://127.0.0.1:10502
    
    // use the pluginUri string to compose the URL for your plugin's APIs
    ...
}
```

## Migration from service to plugin

If the plugin you are creating used to be a service before, remove the service entry from [PlanckConfiguration.json](https://dev.azure.com/slb1-swt/Planck/_git/planck?path=/drillops-config/choco/tools/PlanckConfiguration.json). Normally, this should have been done before you get to a point where you're ready for integration tests.
