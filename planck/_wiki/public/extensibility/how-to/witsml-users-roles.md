# User Management for WITSML acquisition

This section describe how to configure **Roles** and **Users** within DrillOps to start a **WITSML Server** connection.

The procedure described here can be used as a sample for any user management needs.

The first time DrillOps is started, it has only an `admin` user pre-defined.
This user can only:

- Create other users (and Roles).
- Install plugins.

## Create Roles

As the `admin` user, the first step is to define the `Roles` you will need.

![Create Roles](./attachments/users/create-roles.png)

For the WITSML server you should create 2 Roles.

- engineer (role for a generic user)
- witsml.groups.slb (role for the witsml server)

For each role you have to manually assigned all required permissions

### engineer Role

![User Role](./attachments/users/role-user.png)

**Note**: by default the `Logout` button is not accessible to the user. You must unselect the option to make it visible.

### WITSML Role

This role has to be specifically named `witsml.groups.slb`.
It only needs the Witsml Server Plugin Permissions. Nothing else.

![WITSML Role](./attachments/users/role-witsml.png)

## Create Users

Once the roles are created you can then create 2 users and assign the corresponding role to them.

- User: `engineer` with Role: `engineer`
- User: `witsml` with Role: `witsml.groups.slb`

![Users & Roles](./attachments/users/users-roles.png)

When this Users & Roles configuration is done, save it, and logout from the `administrator` account.

## WITSML Connection

Login again but now with the generic user account `engineer` you have created above.

You can now setup the **WITSML Server** Connection and use the `witsml` user for the communication.

![Users & Roles](./attachments/users/witsml-connection.png)
