# Log Aggregation with Seq

`Seq` (pronounced 'seek' as in 'seqence') collects data over http and can be used for searching and analyzing structured log data.

## Links

- [home page](https://getseq.net) -> windows installer.
- [docker image](https://hub.docker.com/r/datalust/seq).

## Integration with Planck

`Slb.Planck.Core.Logging.Library - v7.0.2` has been updated for seq support, and most of our services have been updated to use this version.

```csharp
using ...
using Slb.Planck.Core.Logging;

namespace Slb.Planck.Super.Duper.Service
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        static void Main(string[] args)
        {
            // initialize dependencies
            var logger = PlanckLoggerFactory.CreateLogger();

            // ... other initialization

            var app = new Application(logger);
            app.SetupBusConnection(logger);
            app.RegisterService(() => logger);

            // ... more registration

            WindowsServiceHost.Run(app);

            PlanckLoggerFactory.DestroyLogger(logger);   // <--- flush logs
        }
    }
}
```

Note the explicit destruction of the logger at the end to ensure that any pending logs are flushed out.

## Running

1. After installing `seq` note the port that it is listening on. The default is `5341`.
1. Set a **<u>system</u>** environment variable. (Note:  **<u>user</u>** environment variables **ARE NOT** visible to services)

    `PLANCK_SEQ_URL = http://localhost:5341` <- or whichever port was specified.

1. The `seq` logging sink is only enabled if this variable is set.
1. Restart services / machine if necessary to make sure that the services read this new variable.

## Retention Policy

A fresh install of Seq may, over time, show a significant amount of cpu / memory consumption.

This can be addressed by introducing a Retention Policy. Go to `settings -> retention -> add policy ->  'All events' after '0' days '3' hours`. (or however long you'd like).

Note: that if you are using the cli to ingest logs from a job or pipeline that occurred earlier than your retention policy will permit, you will need to modify / delete that policy in order to view older logs.

## Viewing Logs

[http://localhost:5341/#/events](http://localhost:5341/#/events) for viewing, querying, filtering, deleting logs.

![seq1](./attachments/seq-log-aggregation/seq-1.png)

Note that the `.logx` files are still stored and available in the `{env:PLANCK_DATA_DIR}/Logs` folder.

Event properties can be shown as columns by expanding a log entry and clicking the `green check` -> `Show as column` as shown below:

![seq1](./attachments/seq-log-aggregation/seq-2.png)

Check out the [seq documentation](https://docs.getseq.net/docs) for more details.

## Improved styling for messages

If you prefer using a fixed-width / monospace font messages, this can be customized in the seq ui `settings->instance->style overrides` screen.

Paste in the following css:

```css
.event .description .message,
.event-properties .property .property-name,
.event-properties .property .property-value,
.event-actions, 
.event-actions a.action, 
.event-actions a.action,
.event-columns .property-name,
.event .exception,
.event-timestamp,
.event-actions a.dropdown-toggle
{
  font-size: 10px;
  font-family: Consolas, Monaco, monospace;
}

.event .timestamp 
{
  width: 165px;
}

body.dark-theme .events .tag .property-name.tag-0, body.dark-theme .events .next-tag.tag-0 {
  color: #ff7f00;
  background-color: rgba(21, 78, 79, 0.2);
}

body.dark-theme .events .tag .property-name.tag-1, body.dark-theme .events .next-tag.tag-1 {
  color: #d6bb06;
  background-color: rgba(21, 78, 79, 0.2);
}

body.dark-theme .events .tag .property-name.tag-2, body.dark-theme .events .next-tag.tag-2 {
  color: #20eb9c;
  background-color: rgba(21, 78, 79, 0.2);
}

body.dark-theme .events .tag .property-name.tag-3, body.dark-theme .events .next-tag.tag-3 {
  color: rgb(0, 227, 255);
  background-color: rgba(21, 78, 79, 0.2);
}

body.dark-theme .events .tag .property-name.tag-4, body.dark-theme .events .next-tag.tag-4 {
  color: rgb(229, 143, 232);
  background-color: rgba(21, 78, 79, 0.2);
}

body.dark-theme .events .tag .property-name.tag-5, body.dark-theme .events .next-tag.tag-5 {
  color: rgb(142, 150, 254);
  background-color: rgba(21, 78, 79, 0.2);
}
```

![instance styling](./attachments/seq-log-aggregation/seq-styling-0.png)

**Note that this will ONLY work for this specific seq installation.**


If you would like to apply that setting for ALL instances that might connect to, the following instructions explain how a browser extension can be applied.

This can be fixed in **chrome** using the `stylus` extension.

![stylus extension](./attachments/seq-log-aggregation/seq-styling-1.png)

After installing it click on its `icon -> manage`.

![manage](./attachments/seq-log-aggregation/seq-styling-2.png)

Click on `Write new style`.

![new style](./attachments/seq-log-aggregation/seq-styling-3.png)

Give the style a name, paste in the following css, and save.

```css
.event .description .message,
.event-properties .property .property-name,
.event-properties .property .property-value,
.event-actions, 
.event-actions a.action, 
.event-actions a.action, 
.event-actions a.dropdown-toggle
{
  font-size: 12px;
  font-family: Consolas, Monaco, monospace;
}
```

![new style](./attachments/seq-log-aggregation/seq-styling-4.png)

Go into your chrome extension -> stylus settings.

![chrome extensions](./attachments/seq-log-aggregation/seq-styling-5.png)

And update the extension to ONLY apply on click.

![on click](./attachments/seq-log-aggregation/seq-styling-6.png)

Navigate to your `seq` tab and click the stylus button, and reload the page

![reload](./attachments/seq-log-aggregation/seq-styling-7.png)

that should change the events view from:

![from](./attachments/seq-log-aggregation/seq-styling-8.png)

to:

![to](./attachments/seq-log-aggregation/seq-styling-9.png)
