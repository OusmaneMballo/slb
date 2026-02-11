Exception while setting planck proxy
`HRESULT: 0x8007000D Exception while setting planck proxy`

If you get ERROR: The data is invalid. (Exception from HRESULT: 0x8007000D) while doing :

```bat
planck-cli proxy --type=heisenberg
```

![exceptionError](./attachments/hresult_exception_proxy.png)

Steps to resolve:

- Open IIS Manager
- Click on your machine name under Connections
- Click on Sites
- Remove Default Website

Now do:

```bat
planck-cli install --tags"heisenberg"
```
