# MonoRepo - Development Guidelines

## branching

when creating a new branch for development, use the following naming pattern:

`dev/{username}/{component}/{short description}`

or

`dev/{username}/{short description including component [if possible]}`

e.g. `dev/joe/messaging/fix-subscription-timeout` or `dev/lucas/fix-msg-subscription-timeout`

in short - the new approach eliminates the `change type` classification in the branch name.

```text
note: this replaces the earlier convention - `dev/{change_type}/{short description}` which was not particularly useful. it is fine to continue adding the `changeType` after the `username` if desired.
```

the `short description` describes the purpose of the change being developed in the branch. try to make the first 15 characters unique, as it will be used to form the pre-release version suffix for NuGet packages. use all lowercase letters with dashes between words
for most git tooling the `/` separator will break the branch names into a tree view.

## master / release commit naming guidelines

when merging a PR into the master or release branch, please use the following format:

`change_type (component): description of fix`

the `change_type` is one of:

- feat: a new feature
- fix: a bug fix
- doc: documentation only changes
- style: changes that do not affect the meaning of the code (white-space, formatting, missing semi-colons, etc)
- refactor: a code change that neither fixes a bug nor adds a feature
- perf: a code change that improves performance
- test: adding missing tests or correcting existing tests
- build: changes that affect the build system, CI configuration or external dependencies (example scopes: gulp, broccoli, npm)
- hack: a short term fix to address an immediate problem
- chore: other changes that don't modify src or test files

the `component` is any name that can unambiguously identify the affected component. it is usually the simple name of the service or library (e.g. `timedata`, `businesses`, `presto-gateway`, `messaging-lib`). 

example commit message:

- `chore (apihub): address field naming violations`
- `fix (messaging-lib): fix memory leak in signalr connections`
- `doc (wiki): update planck-cli instructions`
- `test (sanity): verify equipment validation in ddp`
- `hack (symphony): short-term fix for receiving plan constrains`

when completing a pull request, select the option to delete the branch (if you forget, delete the branch manually).

## important

- **retain the `Merged PR #####` on the final merge commit message. (this is the default using the new azure PR ui).**

  [Note: we previously would strip this out but the new policy (as of 2021.02.22) is to leave it.]

- **ALWAYS squash merge PRs**

![commit history](../.attachments/development/monorepo-development-guidelines/2019.03.11-git-commit-history.png)

## component versioning

components in the planck monorepo are assigned version numbers with this pattern:

`<release>.<major>.<minor>`.

new version numbers for a component are assigned by editing the "version" property in the `info.json` file at the root of each component's sub-folder.

e.g., this content in the file core-businesses-messages\info.json would set the version number for the Slb.Planck.Core.Businesses.Messages package:

```json
{
    "version":"5.0.1"
}
```

When you make a change to a component, you should update the version number using these rules:

- Never change the `<release>` number, this is incremented synchronously for all components on each **release**.
- For changes that affect consumers – either syntactically or semantically – increment the `<major>` number and reset the the `<minor>` number to zero.
  - For example, if you rename a request message property in version `5.0.3`, you should update the version to `5.1.0`.
  - Breaking changes within a **release** should be minimal.
- For all changes that are not breaking, only increment the `<minor>` number.
  - Example non-breaking changes include: adding a new API message or a new optional message property, bug fixes, performance improvements, refactoring that is not visible to clients, etc.

in the planck monorepo, versioning is done in code (via the `info.json` file) and are part of the pull request – tagging is no longer required (or supported).

### notes

- if two pull requests attempt to change the same component's version, a merge conflict may not be obvious.  
  **please be vigilant on the subsequent build (which will likely only partially succeed due to the existence of the built component in artifactory from the earlier version bump).**  
  The author of the second PR should then update the version appropriately relative to the new version introduced by the first PR.

## run manual pipeline

- clone [Drillops release definition](https://slb1-swt.visualstudio.com/Planck/_git/release-definition-drillops) or [Heisenberg release definition](https://slb1-swt.visualstudio.com/Planck/_git/release-definition-heisenberg) and create a branch.  
- Update the version of the service to test in [chocolatey.sls](https://slb1-swt.visualstudio.com/Planck/_git/release-definition-drillops?path=/drillops/release/artifacts/chocolatey.sls) or everything related to the tests in [.vsts-ci.yml](https://slb1-swt.visualstudio.com/Planck/_git/release-definition-drillops?path=/_config/.vsts-ci.yml&version=GBmaster&line=6&lineEnd=20&lineStartColumn=2&lineEndColumn=30&lineStyle=plain&_a=contents)  
- Commit and Push your branch
- Go to [DrillOps-Pipeline-Manual](https://slb1-swt.visualstudio.com/Planck/_build?definitionId=5795) or [Heisenberg-Pipeline-Manual](https://slb1-swt.visualstudio.com/Planck/_build?definitionId=6050)
- Click on `Run pipeline`
- Select your branch and click on `Run`
- You will be notify the end of your pipeline in `#hooks` slack channel