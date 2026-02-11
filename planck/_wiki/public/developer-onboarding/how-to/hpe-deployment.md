# Deployment on HPE (Code L-V2)

To deploy a DrillOps RD on a `HPE` (Coda L-V2) the steps below must be performed:

- Do a request access to Doremi platform
- Onboard the HPE device in Zededa
- Create an USB (64GB or 3.0 usb) bootable
- Deploy an official DrillOps RD
- Deploy a current RD(master)

## Request access

Open the [Doremi platform](https://www.doremi.slb.com/) and click on Request access button. 

1. Enter the following information in the request form.
    2. Department: Software Engineering
    2. Project: SENG - Concerto Lab
    2. Role: Development Team
1. Wait till the request has been approved or rejected. You can refresh request state by using "Refresh" button.
1. If request approved, click Login.
1. If request is rejected, read the rejection reason provided in the "comment" section, then Quit.
1. Send new access request with corrections.

Once access has been granted to you, go to `Help Menu` within Doremi platform.

## Onboard the HPE device in Zededa

To onboard the HPE in zededa, we must apply the `Register Device` and the `Upgrade Device` steps as it is explained on the Doremi platform.

**Note**: After the Register Device step, create a IT-ticket to whiteList the device MAC 1 address.

![doremi](./attachments/hpe/doremy.png)

## Create an USB bootable

To create the USB key bootable, go to Create USB section and apply the instructions.

- Make sure the USB key has at least 64 GB.
- Failures at the network check may be frequent, think to unplug and plug ethernet cable or/and  reboot HPE.

![usb key](./attachments/hpe/doremy-usb.png)

## Deploy an official DrillOps RD

- Go to Rig section and create a new rig.

![new rig](./attachments/hpe/doremy-new-rig.png)

- Go to Devices section, search your device
- On the Rig Tab select your rig newly added

![rig tab](./attachments/hpe/doremy-rig.png)

- On the TCC tab, put the right TCC information's

![rig tab](./attachments/hpe/doremy-tcc.png)

- Go now to the deployment section and create a new deployment as it explained on the Doremi platform.

![rig tab](./attachments/hpe/doremy-deployment.png)

- On the YAML file you can add this following config

```YML
rig:
  datastore_sync: true
  environment_id: [Your_ID]
  firewall:
    config: true
    device:
      roles:
      - production
      - support
  region:
    code: us1455
    group: DrillOps-Dev
```

**Note**:

If the deployment is successful, you can access the DrillOps UI through the url `https://device_ip:5114`.

If the deployment fail to pass you can try to use the `Cache packages` option before starting the deployment.

The default config has been saved in Doremi platform `Rigs` section: `Concerto-lab` / `Taurus-config`.

## Deploy a current RD (master)

In this section, we suppose that you already have an Access in `DOREMI`, with an Onboarded HPE.

- Log in the DOREMI platform, go to on Deploy section and create a new deployment

![new deployment](./attachments/hpe/new-deployment.png)

- To get the RD version that you want, go to the AzureDevops, search for DrillOps-Pipeline-CI and choose your RD version.

![RD version](./attachments/hpe/rd-image.png)

- To get the drillops-coda version, on pen this link.
- After saving the new deplyment, add this item datastore_sync: true in you YAML config and save the config.
- Click on Cache-Packages and wait the job to finish.
- If the Cache-Packages finish successfully, click now on Deploy.

![new deployment](./attachments/hpe/new-deployment-2.png)
