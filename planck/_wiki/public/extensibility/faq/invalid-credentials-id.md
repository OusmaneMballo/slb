# Invalid credentials ID doesn't exist

## Issue

```error
System.AggregateException: One or more errors occurred. (Invalid credentials. ID doesn't exist.)
```

## Reason for this issue

The reason for this issue is your plugin try to make an authenticated request (call a any interface) without it being installed. When you do this, the Drillops Framework will try to authenticate the reqest with ``Identity`` to obtain a token, it does this by making an authentication request to ``Identity`` passing some informations including the ID of the manifest.
So if ``Identity`` doesn't know about this plugin, then the authenticate call fail.

## Solutions

We have two way to fix it:

- You should install your plugin
- Or copy your plugin manifest file in the ``C:\ProgramData\Schlumberger\Planck\PluginRegistry`` folder.
