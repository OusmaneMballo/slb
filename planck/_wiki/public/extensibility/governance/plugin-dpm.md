# Plugin in DPM

The DrillOps Rig architecture type entry in the DPM system is defined as `Platform Host`.

![dpm1](./attachments/dpm-system-1.png)

Thus all DrillOps Rig plugins must:

- Define Architecture Type as: `Platform Application`.
- Define Platform Host as: `DrillOps Rig`.

![dpm2](./attachments/dpm-system-2.png)

This simplifies the DLO process associated to the plugin creation.

*Note**: Plugins created prior this rule should be updated accordingly.
