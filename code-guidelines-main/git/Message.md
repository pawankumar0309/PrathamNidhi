# Composing Commit Messages

Each commit must have a legible message that explains the changes done in one or more files. Messages in English with proper grammar and without spelling mistakes must be preferred.

Follow this template to compose commit messages for small or minor task.
```
[<MODULE_NAME>]-<feature|fix|refactor|cleanup>: Message
```
For example
```
[Master]-feature: Created a master page to add, and edit Country details.
```
or
```
[Master]-fix: Fixed a bug in edit Country view that prevented submission of data.
```
or
```
[Master]-refactor: Moved a calculation of percentage of Student's marks in its own class.
```

However, the commits having major changes in one or more modules, it should have comprehensive list of messages.

```
<Title>
[<MODULE_NAME>]
* <feature|fix|refactor|cleanup>: Message 1
* <feature|fix|refactor|cleanup>: Message 2
...

[<MODULE_NAME>]
* <feature|fix|refactor|cleanup>: Message 1
* <feature|fix|refactor|cleanup>: Message 2
...
```

For example
```
UI changes for several modules.
[UserManagement]
* fix: Removed border from textboxes in Login view.
* feature: Added a component to register a new user.

[Shared]
* feature: Added a new shared component to display Modal dialog view.
* refactor: Moved Button component to its own file.
```