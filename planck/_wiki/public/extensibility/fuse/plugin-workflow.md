# Plugin workflow

## Getting Started

### *1. Breadcrumb Navigation:*
   Just below the top navigation bar, you will find the breadcrumb trail. On the landing page, this will display “Plugins” followed by the number of plugins available in brackets. This helps you keep track of your location within the application.

### *2. Action Bar:*
   - *New Plugin:* On the left side of the action bar, there’s a button labeled `New Plugin` with a plus icon. Clicking this will allow you to start the process of submitting a new plugin.
   - *Search Bar:* In the middle of the action bar, you will see a search bar. This helps you quickly find specific plugins by name or keyword.
   - *Filters:* On the right side, you will find three filters—**All**, **Favorite**, and **Pending**:
     - *All:* Displays all plugins you have access to.
     - *Favorite:* Shows only the plugins you’ve marked as favorites using the star icon.
     - *Pending:* Filters to show only those plugins that require action from you.
     
     ![Pending Action Filter](attachments/PendingActionFilter.png)

## Submitting a Proposal

#### *1. Starting a New Proposal:*
   To submit a new plugin proposal, click the `New Plugin` button in the action bar on the main dashboard. This will direct you to the *Registration Page*.

![Creating New Plugin](attachments/NewPlugin.png)

#### *2. Filling Out the Registration Form:*
   The registration page features a single form with the following fields:

   - *Plugin Name:* This is the name that will be displayed in the app store. Choose a descriptive and unique name for your plugin.
   - *Plugin ID:* Enter this in the format *company-scope-name, such as **slb-automation-downhole*.
   - *Project Manager:* Provide the name of the person managing the project.
   - *Product Champion:* Enter the name of the person championing the product.
   - *Platforms:* Select the platforms applicable to your plugin. You can choose between *DrillOps* and *ConnectBHA* by ticking the corresponding checkboxes.
   - *DPM-ID:* This is the Digital Portfolio Management ID. Enter the relevant ID in this field. Please refer to compliance & readiness page for more details.
   - *Overview:* Use this text area to provide a detailed description of your plugin. You can include HTML for formatting to create a more polished presentation.

## Plugin Detail Page

![Plugin Draft Mode](attachments/DraftMode.png)

On the plugin’s detail page, you will find a left navigation menu that can be expanded using the double arrow icon at the bottom. This menu includes the following sections:

- *Registration*
- *Builds*
- *Release Information*
- *Archives*
- *Release Compatibility*

### 1. Registration
In this section, you will see a `Save`, `Delete`  buttons and the `Unsubscribe` or `Subscribe` button too. When the plugin status is on **Accepted**, the `Save` button is disabled. This page is composed of several tabs: `overview`, `attachments`, `approval status`, `team members` and `audit logs`.

   *a. Overview:*
      An editable form with information that was saved during the plugin proposal creation. You can edit any information here before the plugin moves to **Accepted** phase.

   *b. Attachments:*
      In this section, you will see the plugin’s attachments. You can attach any relevant document or file for review here.
      ![Attachments](attachments/Attachments.png)

   *c. Approval Status:*
      A timeline status that is showing the progression of approvals for your plugin. Please read section [Approval Process](#approval-process) for more details.

   *d. Team Members:*
      You can add members from by clicking on the `Add Member` button for this plugin<br/>
      **Add Member:** Opens a pop-up with a search bar for selecting an existing Fuse user.<br/>
      **Remove Member:** Allows removal of team members.<br/>
      ![Team Member Addition](<attachments/Add_Team_Member.png>)
      **Notification Subscription:** When your a plugin Team member, you are subscribed by default on the plugin notifications service. It mean you will be notified by email about all the approvals activity regarding this plugin. You can always unsubscribed to this notification service if you want by clicking on the `Unsubscribe` button at the right of the **Plugin-detail** page. **Important Note:** You must add your team members using this workflow in order for them to be able to access the plugin in Fuse. This is particularly important for QA since they will require access to the plugin page to test releases later on (Make sure your QA has a role of Quality Assurance assigned by Fuse admin, as well as you have added them as QA in the team member section). Team members will also be notified for any progress on plugin through email.

   *5. Audit Logs:*
      Shows the historical log of actions taken.

#### Approval Process

![Approval Status Plugin](<attachments/plugin approval status.png>)

*1. Draft Phase:*
   After you submit a plugin proposal using the *Save* button, you will be redirected to the plugin’s detail page. Initially, the plugin will be in *Draft* mode. Here, the approval status will show as *Draft*, and the detail will say **Not Submitted**.

*2. Submitting for Review:*
   To move the plugin to the next phase, you can click `Submit for Review`. Before doing so, you may want to add attachments, include team members, or review the plugin’s description in the **Overview** tab. Once submitted, the plugin enters the **Business Review** phase. And all the Plugin Team-member subscribed will be notified.

*3. Business Review Phase:*
   During this phase, the status will show as *Pending* with a yellow pending icon. The plugin will be marked for both *Business Review* and *Technical Review*, and the details will indicate **Not Reviewed** until an approval has been provided by the relevant personnel.

*4. Review Outcome:*

   - If at least one *Business Review* and one *Technical Review* are approved, the plugin will transition to the *Accepted* phase.
   - If any review is rejected, the plugin will be marked as *Rejected* unless the rejection is revoked or rectified.
   - In either case, comments are provided for more detailed explanation.

### 2. Builds:
   After the plugin is accepted, developers need to clone the repository and create a folder named exactly as the Plugin ID. They should follow guidelines and use the plugin CLI tool for development. As they push to master, a build pipeline will create and track builds, which will appear in the Builds section. Each build entry will include:

   - *Package Version:* The version of the build.
   - *Build Details:* Includes links to the pull request, commit ID, created date, and an *Artifact* column where you can click to download directly from JFrog.
   ![Creating a release](<attachments/create release.png>)

### 3. Archives:
   Here you can view the list of builds or releases that have been archived.

### 4. Release Workflow and Approvals
To be able to create a release from the builds section, the plugin must be in **Approved** status. 
   *New Releases:* After creating a release from the Builds section, it will appear in the `New` phase under `Releases`. These releases will undergo a similar approval process by being validated by QA and Architect.

   - *Status Progression:*

     - *New:* Users can click `Submit for Review` to start the review process.
     - *Submitted for Review:* Shows details about who submitted and when.
     - *Pending QA Validation:* QA members validate the release. They will see this in their pending plugins list.
     - *Pending Architect Validation:* Deployment managers review the release.
     - *Pending Submission to Store:* Users can click `Submit to Store` to move the release to production.
     - *Available in Store:* The final status when the release is deployed to production in Jfrog and available in plugin store.

   - *Tabs in Release Details:*
     - *Plugin Info:* Includes the manifest information.
     - *Raw Manifest:* Displays the raw manifest file.
     - *Release Status:* Displays a timeline of the release’s status changes.
     - *Audit Logs:* Shows the historical log of actions taken.

     ![Release Overview](<attachments/release overview.png>)

   - *In Production:*
      - *Hide from Store:* Allows you to hide the release from the app store.
      - *Unhide from Store:* Allows you to make the release visible again in the app store.
      ![Production](attachments/production-release.png)

### 5. Release Compatibility

This section shows on a graph which plugin version is compatible with which RD in **_DrillOps_** and **_ConnectBHA_**.

![Release Compatibility](<attachments/releaseCompatibility.png>)