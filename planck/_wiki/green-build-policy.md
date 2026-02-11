# Green Build Policy 

It is everyone's responsibility to keep the pipelines green. Please observe the practices below to help make this happen.

Ideally, in order to quickly detect new issues, we should avoid introducing new changes while the pipelines are red. Currently, this won't be strictly enforced -- use your own judgement. But in cases where the pipelines become significantly distressed, the lead architects may decide to lock the repo to prevent new changes.   
In cases where the pipelines become significantly distressed, the lead architects may decide to lock the repo to prevent new changes.

## Pre-push recommendation
1. Build all affected solution locally
2. Run unit test locally
3. Run integration tests **locally** if possible or unsure about potential impact
   - Most of our integration tests use xUnit, which executes tests in random order. Run integration tests locally more than once if needed.

## Completing a Pull Request (PR)

1.	Consider **running a manual pipeline** first.
    - Do this for **major changes, new integration tests**, etc.
1.	After completing, monitor the pipelines until the first one with your changes finishes.
    - Don't complete if you can't do this. For example, don't complete then go home and check the pipeline in the morning! 
1.	If the pipeline fails, rapidly do the following:
    - **Create a thread attached to the failure in the *#pipelines Slack channel*** announcing that you are working on it.
    - Decide whether to fix the code (if it is quick) or revert the change.
    - Document your decision on the thread as “Fix” or “Revert”.
    - Once resolved, mark the thread as “Solved”.

## intermittent failures or false negatives tests
If we are unable to determin WHY a test failed, consider adding more logs in the tests/services to help determine problems if it failed again. 
Avoid just re-run the pipeline in an attempt to get a green result.
- Re-run is only acceptable if the issue was due to deployment or infrastructural issue


On the **master**, there is a choice to mute the tests, report bugs, and fix them afterward
1. Announce that you will mute the test on the thread.
2. Write a bug for the failing test and assign it to the responsible developer or project manager.
3. "Mute" the test with a PR that adds the [Ignore] attribute, including the bug ID in a comment.
4. The bug should remain open until the [Ignore] is removed and the test is green again.

On the **release branch**, the developer needs to communicate to QA via *#drillops_release_test* Slack channel whether the RD can be used by QA 

## Managing unowned test failures in the pipelines
Take these action for test failures that no one is working on.
1.  If you can identify the change that caused the failure, "tag" the developer who made it:
    - Create a #pipelines thread (like above) and alert the developer using @DeveloperDisplayname.
1.  If you cannot identify the breaking change, or the developer doesn't respond quickly:
    - Announce that you will mute the test on the thread.
    - Write a bug for the failing test and assign it to the responsible developer or project manager.
    - "Mute" the test with a PR that adds the [Ignore] attribute, including the bug ID in a comment. 

    ```C#
    [Ignore] // BUG 7654321
    [TestMethod]
    public void SomeTroublesomeTest()
    {
        ...
    }
    ```
    - The bug should remain open until the [Ignore] is removed and the test is green again

    