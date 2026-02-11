# .net core / docker

## Supporting Requirements

1. Deployability
    1. Support update of DrillOps onsite at a Rig location with limited bandwidth and unreliable connectivity
1. Availability - Minimize system downtime.
    1. 99.99 Operation requirement at rig
    1. Exclusive of Upgrade timeframe.
        1. Upgrade may include 10 mins of downtime (to be validated with Staffan/Benoit)
1. Licensing Cost
    1. Minimize licensing cost and maintenance overhead
1. Support Multiple Product Configurations / Environment
    1. DrillOps
    1. Heisenberg
    1. ...
1. Security
    1. Removing Windows / IIS will reduce the attack surface of DrillOps in the future

## .Net Core / Docker Migration Strategy

### Phase 1: Minimum to Support Concerto Service in DrillOps

1. Update build agent to support Visual Studio 2017
1. Migrate Planck Common libraries to multi-target both .Net Standard 1.6 (or 2.0 if available) and .Net Framework 4.6.1
    1. Slb.Planck.Core.Messaging
    1. Slb.Planck.Core.Common
    1. Slb.Planck.Core.Common.Application
1. Add support to CDasS for .Net Core Service Packaging and deployment
    1. Choco packaging for .Net Core Service as a self contained deployment or Add .Net Core runtime dependency
1. Optional:  Migrate Cache to .Net core supported version
    1. Upgrade Cache
    1. Use .Net Core supported version of libs
    1. Migrate Slb.Planck.Core.DataAccess.ISC to multi-target both .Net Standard 1.6 (or 2.0 if available) and .Net Framework 4.6.1

### Phase 2: Migrate Exiting Services to .Net Core (Allegro, Maestro, Sydney)

1. Migrate Maestro services to .Net Core
1. Migrate Cache to latest version (if not completed in Phase 1)
    1. Cache upgrade to latest version
    1. Use .Net Core supported version of libs
    1. Migrate Slb.Planck.Core.DataAccess.ISC to multi-target both .Net Standard 1.6 (or 2.0 if available) and .Net Framework 4.6.1
1. Migrate Allegro service(s) to .Net Core
1. Migrate API Hub (Gateway)
    1. Web API support may not be too difficult, but will require some changes
    1. SignalR Hub is not supported by .Net Core. This migration cannot be done until [SignalR](https://github.com/aspnet/SignalR) support is provided in .Net Core or a different solution is selected such as directly using [Web Sockets](https://docs.microsoft.com/en-us/aspnet/core/fundamentals/websockets).

### Phase 3: Deploy .Net Core Service(s) via Docker (Linux)

1. Update build agent to support docker builds, Docker Engine
    1. [Visual Studio based Build](https://docs.microsoft.com/en-us/dotnet/core/docker/visual-studio-tools-for-docker)
    1. Or Container base build
1. Update CDaSS to support docker build environment
1. Update developer environment for Docker
    1. VS 2017
    1. Docker for Windows
    1. Windows 10
1. Migrate .Net core based services to build as Docker Image
    1. Maintaining both docker and choco packaging may be required to support Heisenberg.
1. Modify Release definition to deploy with service docker container

### Phase 4: Migrate Web Applications to Docker

1. Remove dependency on IIS
    1. Select alternative Web Application hosting (NodeJS, Kestrel, NGenX)
1. Create Docker file for Web Application
1. Modify Release definition

### Phase 5: Migrate all DrillOps Native Services to Linux compatible c/c++

1. Remove all Microsoft/Windows specific libraries from OpenDSP (Keith Ray)

### Phase 6: Migrate remaining DrillOps Applications

1. Migrate abbl applications (Etude / CLD)
1. Migrate Symphony services
