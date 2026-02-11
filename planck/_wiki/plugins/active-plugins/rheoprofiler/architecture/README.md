# Architecture

Please record all architecture decisions in the [ADR](./adr/README.md) folder.


## System Architecture

### AutoProfiler Machine

- Contains PLCs that send measurement data to the WinCC OPC UA Server.
- Contains the WinCC OPC UA Server, which sends measurement data, alarms, alerts, and asset IDs.

### REIS Edge Machine

- Slb.Planck.OpcuaClient.Plugin connects to the OPC UA server, saves time data channels to the Time Data API Service DB, redirects HTTP calls to the AutoProfiler plugin, and publishes non-time data to RabbitMQ topic exchanges.
- Slb.Planck.AutoProfiler.Plugin handles messages from RabbitMQ or HTTP calls, subscribes to topic exchanges using a subscription ID, and publishes Prism Messages containing Drilling Fluid Reports to the PrismGateway service.
- Slb.Planck.Protocols.Plugin manages WITS/WITSML communication with EDR and WITSML servers.
- Slb.Planck.PrismGateway.Service connects to RCIS via the IoT Hub and transfers real-time channels and Prism messages.

### RCIS

- Hosts the DrillingFluidAdvisor (DFA) application, which consumes real-time channels and WITSML/custom objects, particularly drilling fluid reports.

### Communication Paths and Protocols

- OPC UA: Used by the WinCC OPC UA Server to communicate with the OpcuaClient plugin.
- AMQP with RabbitMQ: The OpcuaClient publishes non-time data to RabbitMQ topic exchanges, which the AutoProfiler plugin subscribes to.
- HTTP: OpcuaClient redirects HTTP calls to the AutoProfiler plugin.
WITS/WITSML: ProtocolsPlugin communicates with EDR and WITSML servers.
- IoT Hub: PrismGatewayService transfers real-time channels and Prism messages to RCIS via the IoT Hub.

### Data Flows

- Time Data Channels: Sent from the OpcuaClient to the Time Data API Service DB.
- Non-Time Data: Published by the OpcuaClient to RabbitMQ and consumed by the AutoProfiler plugin.
- Prism Messages (Drilling Fluid Reports): Published by the AutoProfiler plugin to the PrismGatewayService and sent to RCIS.
- Real-Time Channels and WITSML Objects: Transferred by the PrismGatewayService to RCIS and consumed by DFA.

The new architecture is described in the diagram below:

![architecture-diagram](./diagrams/architecture-integration-with-drillops.png)

![higlevel-architecture-diagram](./diagrams/high-level-architecture-crillops-connect-autoprofiler.png)

The system architecture of the RheoProfiler is further described in the [system-architecture-diagram.md](./diagrams/system-architecture-diagram.md)

### For reference:

The previous architecture is described in the diagram below:

 ![previous-architecture](./diagrams/architecture-prior-to-integration-with-drillops.png)

