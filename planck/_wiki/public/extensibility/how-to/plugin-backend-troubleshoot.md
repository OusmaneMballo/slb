# Troubleshoot plugin Back-End

This section gives some tricks when you cannot communicate with your plugin backend.

## Check the API

Using any API testing tool (Postman, Insomnia...), Verify that you can communicate with the Back-End.
This verification can be done at 3 levels

- In debug Mode within Visual Studio.
- Direct call to the installed plugin
- Call through **Identity** service to the installed plugin.

## debug through Visual Studio

This method should be used when you want to be sure the controller in the plugin Back-End is called correctly. With this method you can debug the Back-End and reach breakpoints in the code.

Ensure the plugin project is **Set as Startup project** in the solution.
Then open the **Launch Profiles** dialog box of the project and specify the following settings.

![debug settings](./attachments/plugin-debug-settings.png)

**Note:** Double check that the port number you specify is not in conflict with another running service. If there is a conflict the service will fail to start. Check the error messages in the console window.

## Direct call

This method can be used to check the direct communication with the production plugin.
The first step for this method is to find the port number that has been assigned to your plugin.
To do so use [Swagger](http://localhost:9301/swagger/ui/index?url=http://localhost:9301/swagger/docs)
, and call the **/identity/Discovery/getServiceInterfaces** API provided by the **Identity** service. your installed service should appears in the plugin list with a port assigned to it.

![Service Interfaces](./attachments/plugin-get-service-interfaces.png)

With the port number you can then do a REST call using you favorite tool (Insomnia...).

![API Direct Call](./attachments/plugin-api-direct-call.png)

**Note:** For direct call the URL is always prefixed with **api**.