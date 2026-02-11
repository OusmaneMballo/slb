[//]: <> (Note: This is a comment that doesn't outputted in the html rendering)
[//]: <> (Title should be short present tense imperative phrase less than 50 characters, like a git commit message.)

# Use Prism Gateway File Service 

[//]: <> (date of creation)
Date: 2024-09-06

**Status**: proposed 

## Context
The cement equipment health data from 400 to 2000 data channels are to be stored in the equipment historian for data analytics. The current workflow passing through the WCF Analytics Platform API and WCDF is not meant to be reproduced and can be seen as the only alternative at the time for legacy applications like CemCAT to archive the job file to the historian.


## Decision
We decided to test the Prism Gateway File Service of DrillOps Rig that will publish any data in the respective wellbore folders to RCIS Helios File Service in the respective well.
From there Helios Service and a rig health data service pipeline is responsible to archive the data to the GCP historian.

## Consequences
The prism gateway file service seems like a safer solution to transfer a file between rig and town efficiently. We would be reutilizing a proven service.
The well MUST be connected to RCIS.

Further testing and investigation is needed on Helios File Service and GCP historian side.

## Alternatives Considered
Direct Upload to WCDF via WCF analytics Platform api either via the current uplodDCR endpoint or a new endpoint specific for the cement health data.

We chose not to use the WCF Analytics Platform API and WCDF as it is not meant to be reproduced and can be seen as the only alternative at the time for legacy applications like CemCAT to archive the job file to the historian.


## References


