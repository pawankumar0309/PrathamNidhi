# Solution (.sln)
Use this guide to setup solution folder and `.sln` file.
## Project Initialization
Create an empty solution first while initializing a new project, and then add new projects in solution. Always add solution at the root of solution folder. For example, use this folder structure
* :open_file_folder: TaskManagement
  - :page_facing_up: .editorconfig
  - :page_facing_up: .gitignore
  - :office: TaskManagement.sln
  - :open_file_folder: TaskManagement.Web
    - :notebook: TaskManagement.Web.csproj
    - :page_facing_up: Program.cs
    - :page_facing_up: appsettings.json
  - :open_file_folder: TaskManagement.Utils
    - :notebook: TaskManagement.Utils.csproj
    - :open_file_folder: Abstractions
      - :page_facing_up: IDateHandler.cs
    - :page_facing_up: DateHandler.cs

## [.editorconfig](./.editorconfig)
This configuration file helps maintaining consistent coding style and standards for the developers working in a project across IDEs. This file is placed with Solution file (.sln) in the root of project folder.

## [.gitignore](./.gitignore)
This template allows exclusion of folders or files from being committed to git repository. For example, we must never add `bin` and `obj` folders in repository so we can add these folders in `.gitignore` file.

## Project
A project name must be consistent with directory name. Also the root namespace and name of project must always match. For example, `TaskManagement.Web` is a folder name as well as root namespace for `TaskManagement.Web.csproj` file.

---
Next: [Code Cleanup & Inspection using Resharper](./CodeAnalysis.md)