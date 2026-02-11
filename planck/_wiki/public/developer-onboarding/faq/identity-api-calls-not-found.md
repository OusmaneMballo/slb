# Getting 404 on api/getPlugins or api/GetAuthorizedAppMarks calls

## Issue

When opening localhost, if if it loads but then nothing shows up. Check the console of the browser and see if you have HTTP 404 Not Found for calls like :

- getPlugins : <https://localhost/api/plugins/getPlugins>
- GetAuthorizedAppMarks : <https://localhost/api/UserManagement/GetAuthorizedAppMarks>

The issue could be either faulty nginx configuration or faulty identity service.
Try:

```bat
planck-cli setup-nginx
```

If this doesn't solve the issue then do:

```bat
planck-cli stop
```

Navigate to:
``C:\PlanckData\Services\Slb.Planck.Core.Identity.Service``
and remove all the files inside this folder. If it prompts file is in use, stop the service from Windows service utitlity and recheck if any service is running, stop all of them and force delete.
Once that is done, do:

```bat
planck-cli start
planck-cli proxy --type=heisenberg
planck-cli create-user --force -all
```
