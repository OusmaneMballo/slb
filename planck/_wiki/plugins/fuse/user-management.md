# User Management

Users of Fuse application are managed from `Delfi` web site.

- for `INT` deployment: from [Delfi for developers](https://p4d.delfi.cloud.slb-ds.com/home) Portal.
- for `DEMO` & `NAM` deployment: from [Delfi](https://delfi.slb.com/home) Portal.

![users](../../.attachments/plugins/fuse/user-management/fuse-users.png).

You must ask to Delfi to be part of:

- for `INT` deployment: the `DrillPlan-Shared` Account and `Department-Shared` Department.
- for `DEMO` & `NAM` deployment: the `DrillOps - ConnectBHA` Subscrition and `DrillOps Fuse` Department.

![accounts](../../.attachments/plugins/fuse/user-management/accounts.png).

## Roles

To have access to Fuse, you must be in one of the following roles:

- fuse:admin
- fuse:business-approvers
- fuse:technical-approvers
- fuse:readers
- fuse:contributors
- fuse:quality-assurance
- fuse:deployment-engineers

`fuse:admin` (for INT) or `Admin` (for DEMO) role is specified at the Delfi level, all others are handled within the `Fuse` application.

The roles above are used to manage actions in 2 distinct [workflows](./workflows.md) in Fuse Application:

- Plugin Approval worflow
- Build Approval wokflow

### Administrator

The `fuse:admin` or `Admin` role can be used for any of the other roles.
