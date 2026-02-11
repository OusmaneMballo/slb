# Play a pbin file

If you want to be able using the [data-source](http://localhost/setup/mwd/data-source) page, you can playback a **pbin** file.

The procedure described bellow is dedicated to the specific file: 20lav0327_2_20200401_122356.pbin. You may adapt it according to the file you use.

Note: you can see the current configuration of a pbin file by opening it in any text editor.

## Session configuration

The **pbin** file should be run with no active well.

Run the command `planck-cli pbin --path 20lav0327_2_20200401_122356.pbin`  a first time.

It will start creating the configuration for you.

Go to the DrillOps [data-source](http://localhost/setup/mwd/data-source) page.

A PIB device should have been created.  Remove it.

Add an eSAM device using the default localhost IP address.

![add esam](../attachments/how-to/how-to-pbin/add-box-esam.png)

A Tile is added in bellow the box toolbar. Click on it. And configure the  first source to use **SPT1** sensor as show in the following screen shot.

![esam config](../attachments/how-to/how-to-pbin/esam-config.png)

Come back  to the main Data sources page.

Add an XM4 device using the default COM port 256 (port nb reserved for emulators).

![add xm4](../attachments/how-to/how-to-pbin/add-box-xm4.png)

Click on the added Title, and configure the  first source to use **Stake1** sensor.

![xm4 config](../attachments/how-to/how-to-pbin/xm4-config.png)

## Session run

Once the configuration above has been done. you can run again the `planck-cli pbin` command with the **--play-only** option.

 `planck-cli pbin --path 20lav0327_2_20200401_122356.pbin --play-only`

 For each device (eSAM & XM4) you can then see sensor values updated with the ones recorded.

![xma4 values](../attachments/how-to/how-to-pbin/xm4-reading.png)
