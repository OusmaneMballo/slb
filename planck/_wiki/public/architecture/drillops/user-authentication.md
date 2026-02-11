# User Authentication

## Overview

Both DrillOps and ConnectBHA use the same authentication services with the only difference being that ConnectBHA has all services installed on a single machine whereas Drillops has a dedicated machine for all back-end services including apigateway and identity service.  

## Authentication Flow

The following diagram illustrates the high-level user authentication flow.

![User authentication flow](./attachments/user-authentication/user-auth-flow.svg)

### Login Flow

- user logs in from drillops UI, and specifies username / password
- nginx sends request to Identity service through ApiGateway
- Identity service validates username/password in DB
- If it's good, then Identity service
  - sets the `auth` cookie (which contains the JWT). The JWT is signed by Identity service, and is good for 12 hours. This allows it to verify the JWT on subsequent requests.
  - sets a response header called `HTTP_X_Planck_User_Identity` [details](#user-identity-header)
  - returns response to nginx
  - nginx caches both the cookie and the header for 15 minutes.
- If it's bad, Identity service removes the `auth` cookie
- nginx sees that the cookie is not set, and redirects to the DrillOps auth application to force the user to provide correct credentials.

### Auth Check Flow

#### Cookie auth

- client makes a request
- nginx checks if the request has a `auth` cookie that matches cached cookie
- if yes, it sends the request directly to the route. (Does not make any calls to Identity service).
- if no, it sends a request to Identity service (`/users/auth-check`) to. Note: the request goes through api-gateway.
- identity service validates the cookie (signature is valid, and token is not expired)
- if it's good, return 200 + `HTTP_X_Planck_User_Identity` header. This means nginx can forward the request to the target route.
- if it's bad, identity service returns 401
- depending on the route, nginx might redirect to the auth application (login page). Or just return the error (in the case of API calls).

#### Basic Auth

- client makes a request
- nginx sends a request to Identity service (`/users/auth-check`) to. Note: the request goes through api-gateway.
- identity service validates the basic auth credentials are valid
- if it's good, return 200, `HTTP_X_Planck_User_Identity` header, and an `auth` cookie`
- if it's bad, identity service returns 401
- depending on the route, nginx might redirect to the auth application (login page). Or just return the error (in the case of API calls).

#### Client Auth

- Same as Basic Auth, but identity service checks the client certificate from the header instead of basic auth header. The name of the header it check is called `X-SSL-Client-S-DN`.

## Identity

The Identity service is responsible for validating the credentials of users. It currently supports the following user authentication schemes.

- Client Certificates (GET `user/auth-check`)
  - only used by the Automation HMI which has a predefined certificate installed on the device. All calls made from that device provides the client cert which is validated against the Identity service.
- Forms Authentication (POST `user/login`)
  - used by the drillops UI to enable the user login workflow
- Basic Authentication (GET  `user/login`)
  - used primarily by external systems to access DrillOps APIs (e.g., witsml server).

[user/auth-check](https://dev.azure.com/slb1-swt/Planck/_git/planck?path=/core-identity-service/src/Identity.Service/Controllers/AuthController.cs&version=GBmaster&line=69&lineEnd=70&lineStartColumn=1&lineEndColumn=1&lineStyle=plain&_a=contents) endpoint is used by nginx to validate request. Cliet certificates are verified first, then cookie. If cookie is not present it checks for basic authentication. In case client certificates or basic authentication is used it creates the cookie which is a JWT token. Token contains user name and list of roles, it expires in 12 hours (same as cookie). Cookie is valid if the token is valid and has not been expired.

## ApiGateway

The [apigateway service](https://dev.azure.com/slb1-swt/Planck/_git/planck?version=GBmaster&path=/core-apigateway-service) runs on the `apps-pi` VM (DrillOps) or on the Laversab (ConnectBHA). It responds on port 9301, and at present, performs NO auth checks on incoming requests. The primary purpose of this service is to proxy API requests to the underlying services/plugins.

Port 9301 is NOT publically exposed, so access from another host / machine to the apigateway service is blocked.

Instead, there exists an NGINX rule that maps `{host}/apis/...` -> `{host}:9301/apis/...`, enabling incoming requests to planck (via nginx) to perform api calls.

So requests from other hosts (and even localhost) that look like `http(s)://host/apis/blah` will be rewritten to `http://host:9301/apis/blah` which gets handled by the apigateway.

So, in summary, inbound requests WILL be authenticated if routed through NGINX, and if the auth packages are installed.

Access to apigateway on port 9301 is NOT authenticated, but is ONLY accessible locally on the machine, not remotely.

## User Identity Header

The syntax of the header is:

**X-Planck-User-Identity**: `userid`={userid}, `roles`={role>[,{role} ...]

Note: there are no quotation marks in the header values.

All inbound requests to the ApiGateway & ApiHub SHOULD contain an `X-Planck-User-Identity` header. This header is propagated by the ApiGateway to the destination service where it can be used to determine access.

The user management service utilizes this header to return which features are visible to the user. these 'features' are restricted solely at the ui level. For more details, see the [feature management wiki](feature-management.md).

## Dev Environment

By default, when installing planck on a development environment using `planck-cli install`, it does not install the authentication packages. This means when you launch the DrillOps UI, it wont ask you to login.

In this scenario requests to `/api/...` (usually by the frontend) will not perform any authentication checks and eventually end up being handled by apigateway.

The auth packages for ConnectBHA (heisenberg) are:

- `Slb.Web.Auth.App` - contains the Login UI web app (only frontend)
- `Slb.Web.Nginx.Cbha` - nginx config with preconfigured auth

The ‘Login’ rules added by the `Slb.Web.Nginx.Cbha` package verifies that a cookie is present on the incoming request, allowing it to continue if it is valid, or redirecting to the Login UI if either invalid or not present.

If you want to install the authentication packages on your dev environment, run the following command:

```text
planck-cli proxy --type="heisenberg"
```

To remove authentication use the following command:

```text
planck-cli setup-nginx
```

**Note**: This command installs an nginx config that has a hardcode user (`testuser1`).  You can create user or update features assignment by running: `planck-cli create-user --force`.
