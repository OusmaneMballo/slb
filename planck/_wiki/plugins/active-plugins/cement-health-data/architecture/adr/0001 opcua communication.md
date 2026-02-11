[//]: <> (Note: This is a comment that doesn't outputted in the html rendering)
[//]: <> (Title should be short present tense imperative phrase less than 50 characters, like a git commit message.)

# Use OPC UA for communication with DrillOps 

[//]: <> (date of creation)
Date: 2024-09-04

**Status**: accepted 

## Context
In order to acquire all the cement unit health data, the team needs to decide on the communication protocol between the Cement Health Data plugin and DrillOps. The two main options are OPC UA and Datascribe. 

## Decision
The team has decided to use OPC UA for the communication.

Datascribe is limited and legacy.

OPC UA provides advanced security features, including encryption, authentication, and authorization. It also supports a wide range of data types, including strings, complex data structures, and timestamps. It is more modern and follows industry known standards.

A OPC DA to OPC UA gateway will be used for this purpose on the HMI side.

## Consequences
By adopting OPC UA, the team will benefit from the work of DrillOps Data Aggregation (Connect) team. 

The OPC UA Client plugin in DrillOps will be responsible for handling the OPC UA communication, including reading and writing data, monitoring connection status, and handling notifications and alarms. This plugin is currently under development and will be ready for testing in the lab setup in the office in 2024/2025.
The plan is to release a first version of OPC UA client plugin in DrillOps in 2024 with a UI to load a configuration file.

Note that non-time series data would have to use a passthrough mechanism in the OPC UA client plugin in DrillOps to route to a second-party plugin for the necessary handling. Therefore, for any non-time series data, a separate plugin will be required to handle the data.

## Alternatives Considered
Datascribe

## References



