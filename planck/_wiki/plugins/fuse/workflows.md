# Workflows

Fuse application implements 2 distinct workflows:

- one for the `Plugin` itself.
- one for each `Release` generated for the plugin.

As explain [Here](doc portal workflow)

## Plugin Workflow

In order for a plugin to be included into the DrillOps-Rig ecosystem, it needs to be approved from both Business and Technical aspects.

The approval worflow for the plugin itself is handled from this page.

![plugin approval](../../.attachments/plugins/fuse/workflows/plugin-approval.png)

The different steps of a `Plugin` workflow are:

1. The development team (`fuse:contributors`) submit a proposal for the plugin creation.
1. The plugin then, has to be approved by both 1 business (`fuse:business-approvers`) and 1 technical (`fuse:technical-approvers`) representatives.
1. It both business and technical reviewers approve the plugin it becomes `Accepted`.
1. Both business and technical reviewers can revoke/change their approval as long as the plugin is not in `Accepted` state.
1. Once the Plugin is `Accepted` the plugin section is locked.
1. The only way to `cancel` an `Accepted` plugin is to `Delete` it.
1. Only ??? can `Delete` a plugin.

## Release Approval

When the plugin team as identified a build that could be distributed to the final users, this build can be promoted to the `release` state. This `release` needs then to be approval through its own approval process.

The approval worflow for a release is handled from this page.

![release approval](../../.attachments/plugins/fuse/workflows/release-approval.png)

The different steps of a `Release` workflow are:

1. The development team (`fuse:contributors`) can promote a build to the `Release` state.
1. Once a `Release` is created it is in a `New` state.
1. The development team (`fuse:contributors`) can submit the release for a review.
1. The QA team (`fuse:quality-assurance`) can approve or not the release.
1. If the release is approved by the Quality Assurance team then the Architect (`fuse:deployment-engineers`) has to give his approval.
1. Once the Architect (`fuse:deployment-engineers`) approved the release the development team (`fuse:contributors`) can publish the build artifact (`.plx`) into the production store.
1. If the `QA team` or the `Architect` reject the release it is back to the initial review state.

### Release Archival

The development team (`fuse:contributors`) can decide to Archive a build.
Once a build is archived ?!??
