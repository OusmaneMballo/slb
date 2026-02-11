# Fuse secrets

Several secrets have been specified in Azure for `Fuse`.

The procedure explained [here](https://dev.azure.com/slb1-swt/Prism/_git/CDaaS.Ext?path=/README.md&_a=preview) has been used.

When executing the pipeline the following parameters have been used.

- Branch: **master**
- CMRID: n/a for the time being
- envs: **int** and **demo**
- scope: **ro**

## Our secrets

### emails

The created secret is: {"fuseapp-sendgrid-key":"..."}

Values specified:

- int: cf Ganesh email.
- demo: same as int

### delfi departement

The created secret is: {"fuseapp-department-key":"..."}

Values specified:

- int: **Department-Shared**
- demo: **DrillOps Fuse**
