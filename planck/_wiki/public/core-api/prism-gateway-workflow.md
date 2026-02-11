# Prism Gateway Workflow

## Retry strategy and policies for Real-time communication failure

- Strategy

    1. Ready for try to recover at anytime or any stages. For real-time streaming, the IoT communication or Web Api call could fail at any time, so PrismGateway/Connect should be ready to (try to) recover from any failures. Such failures include network failure, Rig or town Services unavailable, etc.
    1. Stop and try to recover if failure happens at anytime or any stage. Since PrismGateway does not have idea about the data importance, so for any data, it it fails to be sent to town, then the whole streaming will be stopped, and enter recovery mode.
    1. Leveled recovery. The recovery should have layered retry. This can address problems at different level, such as Api level, session level, workflow level. Start from lower towards higher level gradually.

- Policies
    1. Retry policy - Attempt-based retry policy. Please refer to [MS practices enterprise library - RetryPolicy](https://www.c-sharpcorner.com/UploadFile/vendettamit/retrypolicy-using-microsoft-practices-enterprise-library/). Basically it is attempts-based retry. Retry attempts is configurable, and default is 5.

        ![ ](./attachments/prism-gateway-workflow/prism-gateway-3.png)

    1. Four levels layered retry

        ![ ](./attachments/prism-gateway-workflow/prism-gateway-4.png)

        - L1: IoT Api / Web Api level tries to recover Api call level failure. By default, it retries 5 times with 5 seconds wait (configurable), if still fails, then
        - L2: IoT connection level tries to fix IoT connection issue, re-establish IoT connection with same IoT connection string. If still fails, then
        - L3: Prism session level tries to stop all the session triggered tasks, and re-establish IoT connection with same IoT connection string. If still fails, then
        - L4: Workflow level retries to disconnect from Prism and reconnect to Prism, IoT connection will be recreated with refresh connection string. If still fails, then it will fail fully.

Usually how long it takes for each level to complete the retry depends on network speed and the busy status of the running system. Typlically:

1. With Katy office network and dev standard laptop, for network not available, then available case
    - L1 takes around 20 seconds to complete
    - L2 takes around 40 seconds to complete
    - L3 takes around 70 seconds to complete
    - L4 takes around 3 minutes to complete

1. With VSAT in Katy office network and dev standard laptop, for network not available, then available case
    - L1 takes around 2 minimutes to complete
    - L2 takes around 3 minutes to complete
    - L3 takes around 5 minutes to complete
    - L4 takes around 9 minutes to complete

## Rig site health monitoring

## Heartbeat to Prism

## Prioritized message sending
