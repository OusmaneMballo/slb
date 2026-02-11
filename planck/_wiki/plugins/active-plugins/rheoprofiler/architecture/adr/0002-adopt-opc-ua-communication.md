[//]: <> (Note: This is a comment that doesn't outputted in the html rendering)
[//]: <> (Title should be short present tense imperative phrase less than 50 characters, like a git commit message.)

# Use OPC UA for RheoProfiler communication with DrillOps

[//]: <> (date of creation)
Date: 2024-09-04

**Status**: accepted

## Context

When integrating RheoProfiler with DrillOps, the team needs to decide on the communication protocol between the two systems. The two main options are WITS0 and OPC UA. A comparison of the two options is provided in the [System Architecture Diagram](../diagrams/system-architecture-diagram.md).

## Decision

The team has decided to use OPC UA for the communication between RheoProfiler and DrillOps. The team will use the OPC UA client plugin in DrillOps.

OPC UA provides advanced security features, including encryption, authentication, and authorization. It also supports a wide range of data types, including strings, complex data structures, and timestamps. It is more modern and follows industry known standards.

The WinCC OPC UA Server will be used for this purpose, as it is included with WinCC RT Professional and provides advanced security features, regular security updates, and enhanced protection against cyber threats.

## Consequences

By adopting OPC UA, the team will benefit from the work of DrillOps Data Aggregation (Connect) team.

The OPC UA Client plugin in DrillOps will be responsible for handling the OPC UA communication, including reading and writing data, monitoring connection status, and handling notifications and alarms. This plugin is currently under development and will be ready for testing in the lab setup in the office in 2024/2025.
The plan is to release a first version of OPC UA client plugin in DrillOps in 2024 with a UI to load a configuration file.

Note that non-time series data would have to use a passthrough mechanism in the OPC UA client plugin in DrillOps to route to a second-party plugin for the necessary handling. Therefore, for any non-time series data, a separate plugin will be required to handle the data.

## Alternatives Considered

WITS0 and WITSML

## References

- [Principle of operation the WinCC OPC UA Server](https://support.industry.siemens.com/cs/mdm/109755215?c=108928861451&lc=en-WW)
- mising links below:
- [Security concept of OPC UA]()
- [Using OPC in WinCC]()
- [Licensing]()
- [Requirements]()
