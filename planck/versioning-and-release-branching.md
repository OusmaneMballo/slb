# Versioning & Release Branching

## Branches

Dev branches are made off `master` with a `dev/` prefix.

Releases are branched off `master` with a `release/` prefix. e.g. `release/21.09.0`

When a release branch is created, it is important that the version numbers on master are bumped (see [below](#Branching-the-planck-and-planck-x-repositories)) to ensure that we have 'room' for patching.

## Versioning Scheme

The versioning strategy that we use for Planck components is `Release.Major.Minor`.

Incrementing versions:

- **release**: If we branch for a specific release.
- **major**: If a component modification affects / breaks consumers (either syntactically or semantically). Note that ANY code change to an api interface (method name, getter, setter, arguments, parameter, adding or removing methods) should be considered a breaking change and the major version number should be incremented.
- **minor**: If the change is insignificant to consumers. This is largely linked to internal changes or purely cosmetic / documentation-like changes.

So a change in the `release` number is purely to support branching / patching and **does not** indicate api compatibility.

When a release is created, we preserve the `major` & `minor` components and ONLY increment the `release` number. So `7.1.3` -> `8.1.3` (not `8.0.0`). This is to ensure that we do not lose important information around breaking changes in our versioning.

## Release Branching Procedure

### Setup

1. Determine a branch point:
    1. Most (if not all) the desired user stories for the release are resolved.
    1. Pipeline (Heisenberg or Drillops) should be green.
    1. V&V + project manager determine the branch point
1. Assign someone the job of performing the branch (rotate this responsibility across dev teams).
1. Create a slack thread on #dev for the release where teams are notified and agree to branch.
1. Once the Branch point has been agreed upon, **lock master** in the following repositories:
    - planck
    - release-definition-drillops
    - release-definition-heisenberg

### Branching the planck monorepo

1. Branch the [planck](https://dev.azure.com/slb1-swt/Planck/_git/planck) repository from master using naming convention described above (e.g. `release/YY.MM`)  [YY.MM - current year and month (include leading zeros if necessary), assuming there is no such version already].

1. In the **master** branch of `planck`:
    1. Bump the version in `planck` repo `\planck-info.json`
    1. Bump the `Release` version (`Release.Major.Minor`) in `info.json`/`VERSION` files for ALL components except `ddp-format-library`, for which we should keep the version unchanged. There is an optional script available in `/_misc/branching-scripts/bump-everything.ps1` that will bump the versions for you.
        1. VERSION file in [jazz-cli](https://dev.azure.com/slb1-swt/Planck/_git/planck?path=%2Fjazz-cli&version=GBmaster&_a=contents) should also be updated.
    1. Run the `_misc/branching-scripts/fix-apiversion.ps1` script which will scan through all `info.json` files within `api-*` folders to fix any `apiVersion` properties that are invalid.

1. In the **release** branch of `planck`:

    Edit file `_config/tools.ps1` as indicated:

    ```pwsh
    ...
    function Optimize {
        ...

        $parentBranch = 'master'  # <---- change to branch name on release! (e.g. 'release/22.02')
        Write-Output "parentBranch: $parentBranch"

        ...
    }
    ```

### Branching the release-definition-heisenberg and release-definition-drillops repositories

The following applies to BOTH the following repositories:

- [release-definition-heisenberg](https://dev.azure.com/slb1-swt/Planck/_git/release-definition-heisenberg)
- [release-definition-drillops](https://dev.azure.com/slb1-swt/Planck/_git/release-definition-drillops)

1. **important**: Before branching the 3 above repositories, bump their version in `build_info.yml` on master to the desired calendar version. e.g. `20.4.0` if it's in April, 2020. (Note that there's **no** leading-0 for the month value).
1. Branch the repository from master with the same branch naming convention as used in the planck repo (e.g. `20.04.0`). (Note that there **is** a leading-0 for the month value).
1. On **master** update in build_info.yml:
    1. `version` - to the draft version of RD package for the next possible release. (This is just updating the MM.N from YY.MM.N - e.g. `20.4.X` -> `20.5.0`). [Note: We only support 1 release branch off master per month]
    1. `release` - to match the major version in planck repo (master). This number is going to be used by build to find latest packages for corresponding release.

### Finishing up

1. The newly created **release** branches (`planck`, `release-definition-heisenberg`, `release-definition-drillops`) are locked, and policies applied.
1. Update [RD Upgrade in build too repo](https://dev.azure.com/slb1-swt/Planck/_git/build-tools?path=/.vsts-ci.yml) reference new release branch. i.e   value: 'release/22.05'               # <---- change this on each branch.
1. Unlock master and notify team.
1. Rebuilding components / services (with their newly updated versions) is optional but not required. See below

### Rebuilding components (optional)
During the version bump on master, it is common for not all components to be built successfully. This can be due to random failures or timeouts (the build is compiling everything in the planck repo). If a component is then not subsequently updated in future development it will continue to have the `Release` version of the previous release. This is not a problem but can be confusing/misleading.
We can trigger a selective-rebuild of the version-bump branch. This will update components from e.g. "28.5.4" to "29.5.4".
1. Find the build on [Planck](https://dev.azure.com/slb1-swt/Planck/_build?definitionId=5782&branchFilter=40273%2C40273%2C40273) that contains your bump of component version numbers
1. Wait for this build to have completed, and the corresponding RD update has run
1. Open the [DrillOps release-definition](https://dev.azure.com/slb1-swt/Planck/_git/release-definition-drillops?version=GBmaster&path=/drillops/release/artifacts/chocolatey.sls)
1. Compile a list of components whose major version is not the latest `Release` version.
1. Open [Planck](https://dev.azure.com/slb1-swt/Planck/_build?definitionId=5782&branchFilter=40273%2C40273%2C40273)  and select "Run pipeline". Change "Branch/tag" to the commit of your version-bumping build. Under "Components to build" paste your list of component names separated by spaces.
1. Run build

## Release Definition Versioning

The release definition (both drillops and heisenberg) versioning scheme is `major.minor.patch.yymmddhhmm`, which comes from 2 sources:

1. `major.minor.patch` - which comes from a `build_info.yaml -> version: "19.12.1"`. (as described above)
1. `yymmddhhmm` - comes when the release definition build pipeline is run.

Note: The version in the `build_info.yaml` file is the version number that is used to create the Release Definition Package. It is possible to override the RD package name using a Tag). Usually it is version-part from name of the branch.

Also note that python packaging will unfortunately strip out leading zeros in version numbers. So even though the branch and the version number in `build_info.yaml` is `20.04.0`, the RD package will be `20.4.0.xxxxx`.

## Commits / Fixes to a Release Branch

When an issue has been marked as 'Must Fix' for a specific release, the change should **first be merged (via a standard PR) into the desired target release branch** where it will be verified (by QA).

(Ensure that automated tests are added / run as appropriate)

The commit can then be cherry-picked and merged into master if necessary.

This will enable QA to certify the release much sooner, rather than with the previous approach where the fix would first be verified on master, and then again on the release branch.

Remember to update the bug / issue with the commit ids for both release as we as master branch (as appropriate).

## Release to field

When a specific version of a release branch is picked for field deployment the last digit in the `build_info.yaml` file should be bumped to prepare for the potential next 'patch'.

Example scenario:

* Release branch created in February 2022 -> `build_info.yml: version => 22.2.0`
* Various builds on that branch result in RD versions like `22.2.0.2202120644`, etc...
* Specific RD chosen for deployment is say `22.2.0.2202180644` -> released!
    * Bump version in `build_info.yml: version => 22.2.1` to prepare for subsequent 'patch' when needed
* Various builds on the branch will NOW result in RD versions like `22.2.1.2202190214`, etc...

Note that the RD version has a lot of information. e.g. for `22.2.1.2202190214`

```
| 22 | 2 | 1 | 2202190214 |
|  Release   |   Build    |

Release: User friendly calendar version number (Year.Month.Patch)
Build: Explicit timestamp when that RD was built (YYMMDDhhmm) 
```
