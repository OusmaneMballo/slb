# System Architecture Diagram

![architecture-diagram](architecture-integration-with-drillops.png)

![higlevel-architecture-diagram](high-level-architecture-crillops-connect-autoprofiler.png)

## Southbound Communication options

The RheoProfiler system has two main communication options for southbound communication: OPC UA and WITS. The following table compares the two options:

| **Aspect**                  | **WITS**                                                | **OPC UA**                                                                                   |
|-----------------------------|---------------------------------------------------------|-----------------------------------------------------------------------------------------------|
| **Security**                | More susceptible to various types of attacks, including man-in-the-middle attacks, replay attacks, and unauthorized access | Advanced security features including encryption, authentication, authorization |
| **Cost**                    | No development needed in DrillOps, but needed in the HMI side to publish wits server - No licensing required                                   | No Development costs (development needed only to support non-time series data) - No licensing required (Included with WinCC RT Professional) |
| **Data Set**                | Real Time Process Data                                                                        | Real Time Process Data, Historical Data, Alarms and Events                          |
| **Data Types**              | Limited, essential numerical data                                                             | Wide range, strings, complex data structures, timestamps, etc.  (non-time data would have to use a passthrough mechanism in the opcua client plugin in DrillOps to route to a second party plugin for the necessary handling)                   |
| **Problem Detection**       | No continuous connection monitoring                                                           | Connection status monitoring, Notifications and alarms, QoS indicators             |
| **Ease of Integration/Deployment** | Requires medium network and software knowledge                                                | Requires medium network and software knowledge                                      |
| **Maintenance and Updates** | Less frequent updates                                                                         | Regular updates, broad community support, benefits from TCP/IP protocol improvements |
| **Scalability**             | Code change required in order to integrate new process tags                                   | Easier to integrate new process tags (e.g., Autoprofiler additional measurements)   |


## OPC UA Server Options

The following table compares the two OPC UA servers that could be used in the RheoProfiler system:

| **Aspect**              | **PLC OPC UA Server**                                                                  | **WinCC OPC UA Server**                                                                                                      |
|-------------------------|----------------------------------------------------------------------------------------|-----------------------------------------------------------------------------------------------------------------------------|
| **Security**             | Limited security features, more vulnerable to sophisticated cyber-attacks               | Advanced security features, regular security updates, advanced encryption options, enhanced protection against cyber threats |
| **Cost**                 | License cost $300 per unit (TBC)                                                       | No licensing required (Included with WinCC RT Professional)                                                                 |
| **Data Set**             | Real Time Process Data                                                                 | Real Time Process Data, Historical Data, Alarms and Events                                                                   |
| **Data Preprocessing**   | Minimal preprocessing capabilities; data is sent as-is                                  | Advanced preprocessing, aggregation, and transformation capabilities                                                       |
| **Troubleshooting**      | PLC skillset and Engineering Program (TIA Portal) required                              | Basic computer skills required                                                                                              |

