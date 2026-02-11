
# Setup git
Download git for your platform <https://git-scm.com/downloads> and <https://git-lfs.github.com/>

git is very configurable. There are a number of useful settings every developer should apply. Some of these settings are for convenience. Some of them help to support our workflow.

These settings are global git settings. If you find they are not useful for a particular repo, you can override them with repo-specific config settings later.

* Configure User Name and Email

    You should set your `user.name` to your "FirstName LastName". Include middle initial if you prefer. This is what will usually appear in revision history logs.

    You should set your `user.email`

    Prefer lowercase in your email address reports (example: `john.smith@google.com` rather than `John.Smith@google.com`)

    ```bash
    git config --global user.name "Your Name"
    git config --global user.email "your.email@blah.com"
    ```

* Tell git to not try to mess with line endings by default (this can be changed for specific repos as desired)

    ```bash
    git config --global core.autocrlf false
    ```

* Tell git to automatically track remote branches

    ```bash
    git config --global branch.autosetupmerge true
    ```

* Tell "git push" to just push the current branch to its remote origin

    ```bash
    git config --global push.default upstream
    ```

* Tell git to use rebase instead of merge when performing a "git pull" from a remote branch

    ```bash
    git config --global branch.autosetuprebase always
    ```

* Tell git to never fast-forward merge to our key branches: We want a merge commit (even if empty) which shows the "feature" being merged. [also tell it to include in the merge commit message a summary of the commits being]merged.

    ```bash
    git config --global merge.log 25
    git config --global branch.master.mergeoptions --no-ff
    git config --global branch.develop.mergeoptions --no-ff
    ```

* Prevents the prompting for a merge commit message

    ```bash
    git config --global core.mergeoptions --no-edit
    ```

* Tell git to do I/O in parallel. Critical on network mounted file shares, e.g. Linux

    ```bash
    git config --global core.preloadindex true
    ```

* Rebase autosquash will apply your `git commit --fixup` commands automatically during interactive-rebases

    ```bash
    git config --global rebase.autosquash true
    ```

* Make git show colorized output by default

    ```bash
    git config --global color.branch auto
    git config --global color.diff auto
    git config --global color.interactive auto
    git config --global color.status auto
    ```

* Create "git hist" alias which presents history with branch/tag names and ASCII branch graph

    ```bash
    git config --global alias.hist "log --oneline --decorate --graph"
    ```

* Create "git hista" alias which is like hist but considers all branches, not just your current branch

    ```bash
    git config --global alias.hista "log --oneline --decorate --graph --all"
    ```

    Optional git Config
    When doing commits, merges, or resolving conflicts within git, you are sometimes shows a text editor.  The default text editor for git is vim.  This is a keyboard command based text editor with special commands to edit, save, and exit.  Some developers usually do not possess the skills to navigate such an editor.  So, you can change what text editor is used during these cases.  Type the command below, and be sure to set your favorite text editor as the default editor.

* Set your default text editor

    ```bash
    git config --global core.editor "path_to_editor"
    ```

* The default is "vim"

    ```bash
    git config --global core.editor "vim"
    ```

* If you want to use Sublime Text Editor then edit your .gitconfig file
    1. Edit `%userprofile%\.gitconfig`
    1. Find the section "core" and set the value for "editor" like below:
        ```ini
        [core]
        editor = 'subl' --wait
        ```
    1. Make sure you have "--wait" at the end.
    1. Now, save your config file and exit.

* Configuring git to work with VSTS 
	This works out of the box with git for windows.
	If you are having problems try:
	* [VSTS Authenticate with Git Credential Manager](https://docs.microsoft.com/en-us/vsts/repos/git/set-up-credential-managers?view=vsts)
	* [VSTS Authenticate with SSH](https://docs.microsoft.com/en-us/vsts/repos/git/use-ssh-keys-to-authenticate?view=vsts)

* See just the global settings

    ```bash
    git config --global --list
    ```

* See just the settings of the git Repo you are inside

    ```bash
    git config --local --list
    ```

* See the union of the 2 (the local settings take precedence over the global settings)

    ```bash
    git config --list
    ```
