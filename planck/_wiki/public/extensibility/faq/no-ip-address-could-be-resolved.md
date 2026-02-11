# No IP address could be resolved

## Issue

The front end is not able to communicate with the backend, and you can see the following Error in SEQ:

```error
No ip address could be resolved for heis-heisenberg.drillops.rig
```

## Solution

You may need to update the windows `hosts` file located into `C:\Windows\System32\drivers\etc` Folder.
And ensure you have this following line:

```txt
127.0.0.1     heis-heisenberg.drillops.rig
```
