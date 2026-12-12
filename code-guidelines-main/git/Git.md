# Git
[Git](https://en.wikipedia.org/wiki/Git) is a distributed version control system that tracks versions of files. It is often used to control source code by programmers who are developing software collaboratively.

## Github, GitLab, BitBucket etc.
These are Git hosting service providers. They use Git to provide distributed version control, with access control, bug tracking, software feature requests, task management, continuous integration, and wikis for every project.

## Client Softwares

### Git CLI
It is a command line interface to manage git repositories in local system. [Learn more about git commands](./Commands.md).

In Windows, [Git for Windows](https://gitforwindows.org/) can be downloaded and installed. `git` commands can be run in `CMD`, `Powershell`, or `Git Bash` that is packaged with Git for Windows.

In MacOS, run `brew install git` to install.

In Linux, many distros usually include `git` by default, otherwise use search engine to find the way to install.

### SourceTree
Sourcetree is a free Git client for Windows and MacOS that simplifies the management of Git repositories through a user-friendly graphical interface, making it easier for beginners to visualize and manage their projects. It supports features like Git Large File Support and smart branching with Git-flow, enhancing productivity in version control. 

[Download](https://www.sourcetreeapp.com/)
### Visual Studio and JetBrains Rider
These IDEs already have built in support for git repository manegement. However, we can install Plugins/Extensions for some extra features that are missing in built-in plugins.

### VS Code/VSCodium
Just like Visual Studio and Rider, VS Code/VSCodium also has built-in support of git, but for extra features are supported through extensions.
* Git Stash: `ext install arturock.gitstash`
* Git History: `ext install donjayamanne.githistory`
* Git Graph: `ext install mhutchie.git-graph`

# Diff and Merge
In computing, the utility `diff` is a data comparison tool that computes and displays the differences between the contents of files. In Git, this tool is usually used to resolve merge conflics by comparing `local` and `remote` versions of conflicted file.

Merging in Git means combining changes from one branch into another, allowing you to integrate work from multiple branches. 

The `diff` and `merge` tool needs to configured in global or local `.gitconfig` file. Example of `.gitconfig` with DiffMerge registered as  a diff and merge tool:
```
[difftool]
	cmd = 'C:/Program Files/SourceGear/Common/DiffMerge/sgdm.exe' \"$LOCAL\" \"$REMOTE\"
[mergetool]
	cmd = 'C:/Program Files/SourceGear/Common/DiffMerge/sgdm.exe' -merge -result=\"$MERGED\" \"$LOCAL\" \"$BASE\" \"$REMOTE\"
```

These tools provide visual support for Diff and Merge: [DiffMerge](https://www.sourcegear.com/diffmerge/downloads.php)(Windows, Mac and Linux), [Meld](https://meldmerge.org/)(Windows, and Linux).

---
Next: [Branching Strategy](./Branching.md)