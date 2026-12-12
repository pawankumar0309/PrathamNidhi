# Branching Strategy
A Git branching strategy is a set of rules that developers follow to manage how they create, merge, and deploy code changes in a version control system like Git. Common strategies include using feature branches for new developments and maintaining a clean main branch to ensure smooth collaboration and integration among team members.

> [!NOTE]
> This strategy may differ based on project delivery schedule. However, everyone should follow the guidelines to name the branch in specified format.

### Structure
* **Main Branches**
  - `main`: Maintains the official release history. Code in this branch must always in sync with latest production build.
* **Supporting Branches**
  - `feature/*`: New Feature development branch created from `main`. Once the feature is complete, a pull/merge request must be created by the developer who created `feature` branch to merge the branch it in `qa` branch.
  - `qa`: Initially branched off from `main`, this branch may contain several new features, or bug-fixes from previous releases. It helps prepare a testing code base for QA team. After code review is approved in pull/merge request, the merge must only be done by QA team member that merges `feature` branch into `qa`. If QA find any bug in code base, the dev team must create a `bugfix/*` branch from `qa`, and create a new pull/merge request to provide the fix. When QA clears the release/bugfix, it is then merged in `uat` branch.
  - `uat`: UAT stands for *User Acceptance Testing*. This branch contains final code that is ready for user acceptance, and the build is presented to client for acceptance. When the bug is found in `uat`, a `bugfix` branch is created and merged back to this base branch.
  - `bugfix/*`: Branched off from `qa`, or `uat` base, and merged back to the respective base when the fix has been committed.
  - `hotfix/*`: A critical bug that is identified in production, and it needs immediate attention should be fixed in `hotfix` branch created from `main`. This branch is merged back to `main` after the fix.

During development, there is a possiblity of a code created in one branch is used by other developers. For example, Bob created an entity class `Country`, and added its reference in `AppDbContext` class. Alice needs that class for `JOIN` in EF Query. So Bob should must commit the `Country` and `AppDbContext` without other files in his own feature branch, and Alice can `cherry-pick` that commit to merge the changes in her own feature branch.

### Convention
* All branch name must be created with kebab case notation i.e. all words with small letters separated by hyphen `-`. Example: `feature/create-or-update-country` or `bugfix/login-failed-error`. If the naming conventions are not followed, the branch will be removed without any notification to the developer.
* Branch name must not have any spelling mistake.
* It must be clear with branch name what kind of code is expected in it. Example: `feature/list-all-weathers-between-date-range`
* A feature branch must be started with `feature/` prefix, and it will be based on `main`.
* A bugfix branch must be started with `bugfix/` prefix. It will be based on `qa` or `uat` depending on the bug found during testing or UAT.
* A hotfix branch must be started with `hotfix/` prefix, and branched off from `main`.
* Only `uat` and `hotfix` branches can merge to `main`.
* Developers must never directly merge the changes of one branch to other. They must create a Pull/Merge Request for the code review. While creating the PR, the base branch will always be `qa` for any `feature` branch. The PR will be approved by the reviewer but the merge is always done by QA team member, who is going to test the feature. Screenshot of New PR in GitHub.
![Screenshot of New Pull Request in GitHub](/assets/GIT_Create_PR.png)
* The code without [Clean Up and Formatting](./../dotnet/CodeAnalysis.md) will not be accepted in Code Review. So the cleanup must be done before pushing the code to branch.
* During code review, the reviewer may comment or suggest the changes. The developer must make commits in same branch. The PR is automatically updated that accepts new changes in the branch.
* Once the code review approved and merged, the branch must be closed/removed.
* Developers must prune the branches to keep the server and local references in sync. Use `git fetch --prune` command.

---
Next: [Commands](./Commands.md)