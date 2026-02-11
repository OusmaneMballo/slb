# OPC UA client functional requirements

- Client should write acquired data channels as time series to DrillOps time database - Done

- Client should support reading around xxx data channels

- Time channels to be saved in the context of active wellbore with original naming from OPC server (no need for mapping to DrillOps naming convention)

- Frequency of acquisition required: x Hz

- Data types used for equipment health data channels: float, int32 - Done

- Data type used for metadata channels (asset ID, software version etc.): string - under discussion - time data api still not ready to support strings. Alternative is to use a passthrough mechanism to route to a second-party plugin for the necessary handling.
  
- **Passthrough mechanism** for non-time series data to route to a second-party plugin for the necessary handling - To start (End Q4)

- Client should handle auto reconnect to OPC-UA server in cases where server does not handle reconnects (handling of forced restart, reconnect and recreation of subscriptions if needed)- To start (End Q3)

- Configurable server IP address and port settings to connect from OPC-UA client to server - Done

- Configurable username and password settings to authenticate to OPC-UA server - Expected to start by mid Q4 2024

- Capable of configuring channels to the OPC-UA Server - Modify the configuration file, later will be in the UI

- Client application should start automatically at system startup and run as a background service (with no user intervention) - Expected (End 2024Q3)

