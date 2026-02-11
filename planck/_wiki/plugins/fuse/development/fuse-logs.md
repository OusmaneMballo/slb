# Fuse Backend logs

## Audit Logs

Fuse backend embedd its own internal log that are stoed in its MongoDB database.

These logs can be accessed through a dedicated `api/auditlogs` API (see Fuse Swagger for details).

## PRISM Logs

As PRISM service, Fuse logs are accessible through the [RCIS](https://ops.rcis.slb.com/) website.

to access them you can use the following procedure

1. Go to [https://ops.rcis.slb.com/](https://ops.rcis.slb.com/).

1. Go to the `Kibana` section for your deployment area `int`, `demo`...

![Kibana](../../../.attachments/plugins/fuse/development/fuse-logs/kibana-menu.png).

1. Accept the logging proposed by default, and select the `Default` space.

![Kibana](../../../.attachments/plugins/fuse/development/fuse-logs/elastic-default.png).

1. Once in `Elastic` web site select the `Logs` options.

![Kibana](../../../.attachments/plugins/fuse/development/fuse-logs/elastic-logs-menu.png).

1. Go to the `Stream` section.

![Kibana](../../../.attachments/plugins/fuse/development/fuse-logs/elastic-stream.png).

There by clicking on the `+` icon you can add a filter to see only the logs related to your service.

![Kibana](../../../.attachments/plugins/fuse/development/fuse-logs/elastic-stream-filter.png).
