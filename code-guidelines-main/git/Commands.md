# Basic Git Commands
A Git directory can be managed with `git` commands. In Windows, [Git for Windows](https://gitforwindows.org/) must be used to install Git CLI that allows users to run commands in `CMD`, `Powershell` or `Git Bash`.

After installing Git in the system, a global setting for name and email must be configured.
```shell
git config --global user.name "Your Name"
git config --global user.email "youremail@example.com"
```

These global config settings can be found in following directories:
* Windows: `$HOME\.gitconfig`
* Linux and MacOS: `~/.gitconfig`

A git server is needed to host a repository. Examples in this document use [GitHub](https://github.com), but these commands can be applied to manage a repository hosted on any git server.

Create a repository in git server, and use one of the following methods to replicate the repository in development machine.
#### Create a directory, and initialize it as a git repository.
```shell
# Create a directory
mkdir test-git

# Enter the directory
cd test-git

# Initialize the git repo.
git init
```
Change the default branch name to `main`. Usually git picks the name `master` when repository is created on git server.
```shell
git branch -M main
```
Add some files in the directory, and then stage the changes. `.` or `--all` argument allows staging all changed files.
```shell
git add --all
# or
git add .
```
Commit the staged changes. `-m` can be used to set up the commit message.
```shell
git commit -m "Initial commit"
```
Since this is a new git directory, it does not track any remote repository. Add remote origin.
```shell
git remote add origin https://github.com/mygitserver/test-git.git
```
Finally, push to server in `main` branch.
```shell
git push -u origin main
```
#### Alternatively clone the remote repository to development machine.
```shell
git clone https://github.com/mygitserver/test-git.git
```
By default, current branch of the directory is `main`.

> [!IMPORTANT]
> `init` and `clone` commands create a hidden `.git` directory in the current directory. It contains all git tracking information such as remote branches, locally checked out branches, commit history, stashes etc.

## Other important Commands
Check the current status of repository. This command shows tracked, untracked, or staged files.
```shell
git status
```
Get list of branches.
```shell
# List all local branches
git branch

# List all remote branches
git branch -r

# List all local and remote branches
git branch -a
```
Create and checkout a branch locally.
```shell
# Creates a branch from current branch as a base.
git branch <new-branch-name>

# Checkout a branch
git checkout <new-branch-name>

# Create and checkout a new branch
git checkout -b <new-branch-name>

# Make changes in current directory, and stage changes.
git add .
git commit -m "Message"

# Since the branch is created locally we cannot directly push them.
# We need to set up creating a new branch on server as well.
git push --set-upstream origin <new-branch-name>
```
If a branch is created on git server, it must be fetched from remote first.
```shell
# Fetch all remote branches first
git fetch --all

# Then checkout newly fetched remote branch.
git checkout <branch-name>

# Make changes in current directory, and stage changes.
git add .
git commit -m "Message"

# Since the branch is pulled from remote, we can simply push the changes.
git push
```
Pull the changes of current branch in local directory.
```shell
git pull
```
> [!NOTE]
> `pull` command requires merge strategy configuration. If prompted, run this command to set it up once in global config.
> ```shell
> git config --global pull.rebase false
> ```

Retrieve changes from a remote repository, including new branches and commit.
```shell
git fetch
```
Remove any remote-tracking branches that no longer exist on the remote repository.
```shell
git fetch --prune
```
Merge current branch from other branch. In the example below, `main` is the base branch we are merging from, and `feature/test` is the current branch.
```shell
# Make sure that we are in the branch where code must be merged.
git checkout feature/test

# Merge main into this.
git merge main
```
> [!NOTE]
> If there is a `Already Up to date` status on merge, make sure to pull the base branch first.
> ```shell
> git checkout main
> git pull
> ```
Discard changes made to the specified file and revert it to the version in the last commit.
```shell
git checkout -- <file-name>
```

---
Next: [Composing commit messages](./Message.md)