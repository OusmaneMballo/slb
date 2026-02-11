# Reverse Proxy

Both DrillOps and ConnectBHA use a reverse proxy to route calls to various resources. Currently we are using NGINX for this purpose. None of the ports of the backend services are open publicly. So in order for external clients (i.e., web browsers) to make requests to backend services, they have to go through nginx. The following diagrams illustrates NGINX route configuration.

## Drillops

The following diagram demonstrates nginx configuration for drillops setup:

![Drillops](./attachments/reverse-proxy/nginx-drillops.svg)

## ConnectBHA

The following diagram demonstrates nginx configuration for ConnectBHA setup:

![ConnectBHA](./attachments/reverse-proxy/nginx-connectbha.svg)
