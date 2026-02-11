# Api Registry

The **ApiHub** gateway service maps incoming requests from the front-end onto rabbitmq message bus requests for the downstream services to respond. It performs this http <-> messagebus translation by scanning for <service>.http.json & <service>.signalr.json files located in subfolders within `%PLANCK_CONFIG_DIR%/ApiRegistry` (commonly `C:\ProgramData\Schlumberger\Planck\ApiRegistry`).

If it detects duplicate mappings amongst these [http / signalr].json files there may be subsequent issues in translating those specific request types.
The `planck-cli scan` command can check for such duplicates, and report them.

To fix this issue:

- stop the ApiHub service
- delete all the duplicate <service>.Messages.<version> leaving ONLY the required one. This is most likely the latest version but it really depends on the version of the service that you have installed and its corresponding messages version. (Each service has a specific version of it's supported messages versions)
- restart the ApiHub service
