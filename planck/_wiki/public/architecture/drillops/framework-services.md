# Services

This section lists the main services available within DrillOps-Rig

## Businesses

The Businesses service manages the Well domain object and its associated objects; e.g., Wellbore, Rig and Job.
In particular, Businesses manages the lifecycle state of the Well and fires state change events. Many components of the system respond to Well state changes.

## WellProgramManager

Serves as ingestion point for DDP (Digital Drilling Program) as well as Well activation/deactivation.
Implements basic format and some content validation for the incoming DDPs.
Exposes DDP content to other domain services.

## Comment

Keeps a time-indexed log of user and system provided textual entries that usually correlate with specific noteworthy events.

## EventLog

Supports the receipt and subsequent notification of system generated events and alarms to the user. (This service will soon be enhanced to be a event broker responsible for receiving and storing events, dispatching notifications to interested recipients (both user and system) with retries and acknowledgements, as well as maintaining an audit trail of such activities)

## TimeData / DepthData

The TimeData services manages time channels, which are named time-indexed arrays of doubles. It provides APIs to write, read and subscribe to time channels. It also manages the catalog that defines the set of time (and depth) data channels used in the system -- specifying, their mnemonic (name), unit quantity, and description.

An example time channel is TopDrive.TRQ, which records the top-drive torque measured at points in time (typically once a second). The TimeData service API supports queries like "what values of top-drive torque were measured between time1 and time2."

The DepthData service creates corresponding depth channels from time channels. It "gates" time channels to the depth domain by aligning the time channel samples on a depth index. The DepthData service API allows queries like "what values of top-drive torque were measured between depth1 and depth2".

## Trajectory

The Trajectory service manages the wellbore trajectories acquired/computed from MWD tools. A trajectory defines a wellbore's path in 3D space. It receives downhole measured gravitation and magnetic axis measurements and produces computed survey stations, which contain: the inclination/azimuth angles and X, Y displacement from the well head for each station. The stations are indexed by both measured depth and true vertical depth.

## Settings

The settings service manges system wide configuration settings. Examples are: the current display unit system, and the log file verbosity level.

## Orca

Service is scope is Plan/Activities, Formation and Risks. Risks and Formations are readonly object received from DDP.
Activities initialized based on DDP plan, can be edited during wellconstruction.Exposes APIs to enable user to view Plan, Formations and Risks, as well as editing plan and report entries.
Dependencies: Wellprogram Manager, Timeseries.

## Localization

Performs simple key-based lookup to support localized translations of unit measurements and other keywords.

## ApiGateway & ApiHub

The ApiGateway is the entry point of the system with respect to handling http request / response invocations. The ApiGateway forwards incoming requests to the appropriate upstream service via either http or the RabbitMQ message bus. It also performs unit conversion of simple requests and responses based on the desired unit system requested by the client.

The ApiGateway also exposes a SwaggerUI to enable a developer-friendly way to invoke the exposed APIs

The ApiHub service _used_ to be the single entry point, but proved challenging to upgrade to AspNetCore. It is retains solely to expose SignalR-based events to the front-end. The new AspNetCore stack does support SignalR, however, newer versions of SignalR are not compatible with the current front-end code.

## Quantities

The Quantities service manages the OSDD units catalog. The catalog defines a set of unit quantities (e.g., "Length" and "Temperature") and the units defined for these quantities (e.g., "ft", "m" and "degF", "degC"). Other components of the system access this catalog to perform unit conversions and to determine the display unit settings for data channels and values in the public API.

## TubularString

Manages the BHA (Bottom Hole Assembly) and associated Runs (Dilling / Casing / ...).
It handles the drilling equipment catalog, as well as is responsible for any equipment configuration files that might be required during specific Runs.
The equipment model used internally comes from the 'DrillingSharedComponent' developed in BGC.

## Identity

The identity service performs several key roles that are closely related:

- user identity - user profiles, roles, groups, permissions
- feature definitions per deployment (DrillOps vs. Connect BHA)
- plugin identity - service to service access control
- secure token server - generation of access tokens, public keys for token verification
- discovery - service lookup

## ComputationProcesses

The ComputationProcesses service hosts computations that compute derived TimeData channels from acquired and other computed TimeData channels. Example computations include "rig states", "bit depth", and "rate of progress". Each computation defines a configuration object that provides parameters to the computation (set from the UI, e.g.), a set of input channels, and a set of output channels.

## PrismGateway

Responsible for requests (REST, IoT) that egress the Planck system and talk to DrillOps Town. This includes:

- querying the list of Wells available in town
- importing new wells from Town to rig
- publishing data from active well from rig back to Town
- managing which Town deployment data/requests should be sent to

## ControlGateway

ControlGateway is responsible for the communication to te Rig Control System (RCS). It processes the command packages from Automation and sends them with the appropriate protocol to the selected RCS.
Also, for all drivers with the exception of Presto 1.0, ControlGateway is responsible for the data acquisition from the RCS.

## PrestoGateway

PrestoGateway is responsible for the acquisition of RCS data in the case that the Presto 1.0 DDS based driver is selected.
This is only applicable to the RoF or GT1000 rigs.

## Protocols

## ShockVibration

## DrillerMonitoring

## PipeTally

## SensuTools

## Telemetry

The Telemetry service is responsible data acquisition from surface sensors, and the demodulation of down-hole data. This includes:

- Acquisition from the following hardware: eSAM, PIB, PIBv3, and XM4
- Managing telemetry configurations and receivers used for demodulation of downhole data
- Spectrogram computations of demodulation input channels (SPT and Stake)
- Recording of demodulation channels in PBIN file format

## EmDownlink

The EM Downlink service enables sending commands to the MWD (Measurement While Drilling) tool by way of the Electro Magnetic medium. This is accomplished by sending commands through serial comms to an EM Downlinker hardware which then transmits an EM signal to the Stake sensors on the surface. The EM signals are then received down-hole by the MWD tool. Currently, there are two EM Downlinker hardwares that are supported: Legacy Pathfinder Downlinker and the XEM Downlinker. There are 3 MWD tools that currently support EM downlinks: Aruba, XBolt, and XEM.

## Downlink

The Downlink service enables sending commands to the MWD (Measurement While Drilling) tool by way of Flow and RPM modulation. It provides the user with a catalog of commands per tool with the required modulation patterns, and enables the user to initiate a downlink. The service then generates real-time instructions for the driller to manually execute the downlink. The service also contains a downlink monitor which monitors the Flow and RPM channels to detect unplanned downlinks.

## HvLogMemory

The HvLogMemory service is responsible for doing the Recorded Mode (RM) processing for the following MWD tools: TelePacer, Aruba, SlimPulse, XBolt, and XEM. When drilling with an MWD tool, the tool samples measurements and stores them in its internal memory. At the end of the run, the tool is pulled out of hole, and the memory is dumped and processed. The processing of this recorded data (Recorded Mode Processing) is critical to the job since this is the data we deliver to the client in the form of logs.

## Automation

## Steering

The steering service is responsible for managing and monitoring directional drilling operation. The service processes surface & downhole channels and directional surveys in real-time to detect the following states: slide/rotate, crossover, continuous survey, estimated bit location, and bottom hole assembly tendencies along with key performance indicators. In addition to the state detection, the service generates drilling trajectory recommendation per survey for driller/directional drillers to follow.
