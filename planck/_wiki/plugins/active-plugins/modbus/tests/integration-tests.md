# Integrations Tests

## With the simulator

a Modbus simulator is part of the `planck-tools` suite. It can be used to simulate one or several Modbus TCP/IP devices.

## Third party tools

### Modbus Slave

Third party tool available [wwww.modbustools.com](https://wwww.modbustools.com).

![modbus slave](../../../../.attachments/plugins/active-plugins/modbus/tests/integration-tests/modbus-slave.png)

This tool can be used to simulate a modbus slave device.

It can be used with this sample modbus [XML config file](../../../../.attachments/plugins/active-plugins/modbus/tests/integration-tests/config-modbus-slave-1.xml)  

#### Communication interruptions

The `Modbus Slave` software can also be used to simulate some communications errors on the slave side.
Have a look to the `Slave Definition` dialog available when clicking on the `Setup\Slave Definition...` menu item.

The following tests have been done using the same scenario:

1. Start an acquisition
1. Set auto increment on `Address 1`
1. Monitor acquisition is going on
1. Activate one error option in the `Slave Definition` dialog box (Close the dialog with OK to validate changes).

![Read/Write Disable](../../../../.attachments/plugins/active-plugins/modbus/tests/integration-tests/tests-errors.png)

##### Test 1 - Disable Read/Write Operation

When the acquisition is running, tick the `Read/Write Disable` check box.

**Result - [OK]**:

- When the `read/write` operation is disabled the acquisition stop.
- The acquisition resume when we enable back the option.

##### Test 2 - Skip response

When the acquisition is running, tick the `skip response`check box.

**Result - [OK]**:

- When the `skip response` operation is checked you can see that something acquisition points are missing.

**Notes**:

This test pass only starting with version RD 23.10.

##### Test 3 - [ms] response

When the acquisition is running, put a value of 3000 (max) in the `[ms] response` text field.

**Result - [OK]**:

Acquisition `slow down` and resume to normal when `[ms] response` is changed back to 0.

No log information visible in SEQ.

##### Test 4 - return exception 06, Busy

When the acquisition is running, tick the `return exception 06, Busy`check box.

**Result - [OK]**:

Acquisition stop and resume normaly when the `return exception 06, Busy` check box is unselected.

No log information visible in SEQ.
