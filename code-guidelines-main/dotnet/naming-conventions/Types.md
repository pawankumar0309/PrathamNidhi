# Naming Convention
The name of a type and the `.cs` must be same.
```c#
// TaskManagement.Utils/Handlers/FileUploadHandler.cs
internal sealed class FileUploadHandler
{
  ...
}
```

### Namespace
A root namespace must match with the name of project. When the project name is changed, all namespaces in the `cs` files must be renamed as well.

When a `cs` file resides in a directory, the namespace must match with the directory name.
```c#
// In TaskManagement.Utils/Handlers/DateHandler.cs

namespace TaskManagement.Utils.Handlers;

internal sealed class DateHandler : IDateHandler
...
```

Use file scoped namespace in `cs` files instead of block level.

:heavy_check_mark: Do
```c#
namespace TaskManagement.Utils.Handlers;

internal sealed class DateHandler : IDateHandler
{
  ...
}
```
:x: Don't
```c#
namespace TaskManagement.Utils.Handlers
{
  internal sealed class DateHandler : IDateHandler
  {
    ...
  }
}
```
### Class
A `cs` file must have only one class, and it must be declared with access modifier - `public`, `internal`.

:heavy_check_mark: Do
```c#
internal sealed class DateHandler : IDateHandler
{
  ...
}
```
:x: Don't
```c#
sealed class DateHandler : IDateHandler
{
  ...
}
```
Inner class, a class within a class, must be declared with access modifier. Also, the implementation of outer class must be split in separate `cs` files in same directory.
```c#
// File: Logger.cs
public partial class Logger : ILogger
{
  public static readonly ILogger Null => new NullLogger();
}

// File: Logger.NullLogger.cs
public partial class Logger : ILogger
{
  private sealed class NullLogger : ILogger
  {
    ...
  }
}
```
When a class is not designed to be a base class for other types, it must be marked as `sealed`.
```c#
public sealed class CountryController : Controller
{
  ...
}
```

When a class contains all `static` members, it must be marked as `static` as well.
```c#
public static class DbContextExtensions
{
  public static IEnumerable<T> GetAll<T>(this DbContext dbContext)
  {
    ...
  }
}
```

### Struct, Record, and Enum
Like class, these types must be declared with access modifier, and they must be defined in their own `cs` files.

### Interface
Interface must also be declared with `public` or `internal` access modifier in its own `cs` file. Also, an interface must be declared with `I` prefix.
```c#
public interface ITransferRepository
{
  ...
}
```
---
__*Dos and Donts*__

:x: Don't Use prefixes. If a type requires a prefix, it can be moved to a directory.
```c#
// NOT OK
// File: TaskManagement.Entities/Country.cs
namespace TaskManagement.Entities;

public sealed class MstCountry

// OK
// File: TaskManagement.Entities/Master/Country.cs
namespace TaskManagement.Entities.Master;

public sealed class Country
```
### Type Parameters in Generic
Always prefix type parameter names with the letter `T`, and the name should represent what type is expected.
```c#
public interface IRepository<TEntity>
{

}
```

### Extensions

A class having extension methods must have `Extensions` prefix.
```c#
public static class RepositoryExtensions
{
  public static IReadOnlyList<TResult> ToList<TEntity, TResult>(this IRepository<TEntity> repository)
  {
    ...
  }
}
```
---
Next: [Naming Convention: Members](./Members.md)