# Plugin Pack workflow

## Getting Started

### *1. Breadcrumb Navigation:*
   Just below the top navigation bar, you will find the breadcrumb trail. On the landing page, this will display “Plugin Packs” followed by the number of plugin packs available in brackets. This helps you keep track of your location within the application.

### *2. Action Bar:*
   - *Add Plugin Pack:* On the left side of the action bar, there’s a button labeled `Add Plugin Pack` with a plus icon. Clicking this will allow you to start the process of submitting a new plugin.
   - *Search Bar:* In the middle of the action bar, you will see a search bar. This helps you quickly find specific plugin packs by name or keyword.
   - *Filters:* On the right side, you will find three filters—**All**, **Favorite**, and **Pending**:
     - *All:* Displays all plugin packs you have access to.
     - *Favorite:* Shows only the plugin packs you have marked as favorites using the star icon.
     - *Pending:* Filters to show only those plugin packs that require action from you.
     
     ![Pending Action Filter](attachments/plugin-packs-landing-page.png)

## Submitting a Proposal

#### *1. Starting a New Proposal:*
   To submit a new plugin pack proposal, click the `Add Plugin Pack` button in the action bar on the main dashboard. This will direct you to the *Registration Page*.

![Creating New Plugin Pack](attachments/AddPluginPack.png)

#### *2. Filling Out the Registration Form:*
   The registration page features a single form with the following fields:

   - *Plugins:* This is a list of plugins that are accepted. Minimum two plugins are required to create a plugin-pack.
   - *Name:* This is the name that will be displayed in the app store. Choose a descriptive and unique name for your plugin.
   - *Plugin-pack ID:* Enter this in the format *company-scope-name, such as slb-automation-downholePack*.
   - *Overview:* Use this text area to provide a detailed description of your plugin pack. You can include HTML for formatting to create a more polished presentation.

## Plugin Detail Page

![Plugin Draft Mode](attachments/pluginPackDetail.png)

On the plugin packs detail page, you will find a left navigation menu that can be expanded using the double arrow icon at the bottom. This menu includes the following sections:

- *Registration*
- *Builds*
- *Release Information*
- *Archives*
- *Release Compatibility*

### 1. Registration
In this section, you will see a `Save` and `Delete` buttons. When the plugin status is on **Accepted**, the `Save` button is disabled. This page is composed of three tabs `overview`, `approval status` and `audit logs`.

   *a. Overview:*
      An editable form with information that was saved during the plugin proposal creation. You can edit any information here before the plugin pack moves to **Accepted** phase.

   *c. Approval Status:*
      A timeline status that is showing the progression of approvals for your plugin. Please read section [Approval Process](#approval-process) for more details.

   *5. Audit Logs:*
      Shows the historical log of the actions taken.

#### Approval Process

![Approval Status Plugin](<attachments/PluginPack-ApprovalProcess.png>)

*1. Draft Phase:*
   After you submit a plugin pack proposal using the *Save* button, you will be redirected to the plugin pack detail page. Initially, the plugin pack will be in *Draft* mode. Here, the approval status will show as *Draft*, and the detail will say **Not Submitted**.

*2. Submitting for Review:*
   To move the plugin pack to the next phase, you can click `Submit for Review`. Before doing so, you may want to review the plugin pack description in the **Overview** tab. Once submitted, the plugin pack enters the **Business Review** and **Technical Review** phases.

*3. Business Review Phase:*
   During this phase, the status will show as *Pending* with a yellow pending icon. The plugin pack will be marked for both *Business Review* until an approval has been provided by the relevant personnel.

*4. Review Outcome:*

   - If at least one *Business Review* and one *Technical Review* are approved, the plugin pack will transition to the *Accepted* phase.
   - If any review is rejected, the plugin pack will be marked as *Rejected* unless the rejection is revoked or rectified.
   - In either case, comments are provided for more detailed explanation.

### 2. Builds:
   After the plugin pack is `Accepted`, developers can create a new build by clicking on the `Create Build` button. The `Create Build` button will open a Modal form where you can specify:

   - **Version**
   - **Short Description**
   - **Full Description**

   ![Creating a release](<attachments/createBuildForm.png>)

### 3. Archives:
   Here you can view the list of builds or releases that have been archived.

### 4. Release Workflow and Approvals
To be able to create a release from the builds section, the plugin pack must be in **Approved** status. 
   *New Releases:* After creating a release from the Builds section, it will appear in the `New` phase under `Releases` section. These releases will undergo a similar approval process by being validated by QA and Architect.

   - *Status Progression:*
     - *New:* Users can click `Submit for Review` to start the review process.
     - *Submitted for Review:* Shows details about who submitted and when.
     - *Pending QA Validation:* QA members validate the release. They will see this in their pending plugins list.
     - *Pending Architect Validation:* Deployment managers review the release.
     - *Pending Submission to Store:* Users can click `Submit to Store` to move the release to production.
     - *Available in Store:* The final status when the release is deployed to production in Jfrog and available in plugin store.

   - *Tabs in Release Details:*
     - *Plugin Pack Info:* Includes the manifest information.
     - *Raw Manifest:* Displays the raw manifest file.
     - *Release Status:* Displays a timeline of the release’s status changes.
     - *Audit Logs:* Shows the historical log of actions taken.

     ![Release Overview](<attachments/plgPackReleaseDetail.png>)

   - *In Production:*
      - *Hide from Store:* Allows you to hide the release from the app store.
      - *Unhide from Store:* Allows you to make the release visible again in the app store.
      ![Production](attachments/production-release.png)

### 5. Release Compatibility

This section shows on a graph which plugin version is compatible with which RD in **_DrillOps_** and **_ConnectBHA_**.

![Release Compatibility](<attachments/releaseCompatibility.png>)
