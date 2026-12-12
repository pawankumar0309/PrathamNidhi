# Dos and Donts

:x: Don't use short names. A name must be descriptive enough.
```c#
// NOT OK
public sealed class Addr
{
  ...
}

// OK
public sealed class Address
{
  ...
}
```


:x: Don't use abbreviation in type name unless the full text of abbreviation is longer.
```c#
// NOT OK
public sealed class CLHandler
{
  ...
}

// OK
public sealed class CasualLeaveHandler
{
  ...
}

// OK
public sealed class UdiseCodeHandler
{
  ...
}
```
*Exception*: Use well-known acronyms and abbreviations that are widely accepted or well-known in your work domain. For instance, use acronym `UI` instead of UserInterface and abbreviation `Id` instead of Identity.

:x: Do not use numbers in name of any type or their members.
```c#
// NOT OK
public sealed class AadharService1
{
  ...
}

// OK
public sealed class MaskedAadharService
{
  ...
}

public sealed class AadharService
{
  ...
}
```
:heavy_check_mark: Do name members, parameters and variables according to their meaning and not their type.
```c#
// NOT OK
public int GetInt()
{
  ...
}

// OK
public int GetLength()
{
  ...
}
```
:x: Don’t use terms like `Enum`, `Class` or `Struct` in a name.
```c#
// NOT OK
public enum EnumWeekday
{
  ...
}
```
