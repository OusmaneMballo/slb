# The Planck Repository

Component Information
`powershell ./_config/tools.ps1 Get-PackageInfo ./_config/info.json core-trajectory-messages`

Tasks:

1. Variable for components to build: `COMPONENTS`: `'core-trajectory-messages', 'core-trajectory-service'` or `all`
1. Condition on TaskGroup? to determine whether to skip component
1. Determine files changed via commitid & git -> update `COMPONENTS` variable
1. Figure out EventLog-Service build issue

```bash
export component=core-computationprocesses-service
git remote add $component ssh://slb1-swt@vs-ssh.visualstudio.com:22/Planck/_ssh/$component
git fetch $component
git merge $component/master --allow-unrelated-histories -m "merge $component"
git remote remove $component
mkdir $component

```

```bash
git diff-tree --no-commit-id --name-only -r bd61ad98

```
