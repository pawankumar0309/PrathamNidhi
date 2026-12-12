# Case Convention
### Pascal Case
Use Pascal case with following:

**Namespace, Class, Enum, Struct, Record**
```c#
namespace TaskManagement.Web;

public sealed class MasterGetController
{
  ...
}
public enum Weekday
{
  ...
}

public record Email(string email);
```
**Interface**: An interface must always have `I` prefix.
```c#
public interface IAuditRepository
{
  ...
}
```

**Event, Property, Method, Local Function, Resource Key (in `.resx` file), constant, and `public static` field**
```c#
// Event
public event EventHandler Click;

// Property
public int FirstName { get; init; }

// Public static field
public static readonly string ModuleName = "Master";

// Constant
public const int MinimumAgeForBook = 10;

// Method
public void Start()
{
  ...
}
```

### Camel Case
**Private field, parameter, and local variable or object**
```c#
public class Shape
{
  # Private field.
  private readonly int Color _color;

  # Parameters
  public void Draw(int width, int height)
  {
    # Local object;
    Canvas canvas = new();
    Rect rect = GetRect();
  }
}
```

:x: Do not use ALL CAPS name in any identifier.
```c#
// NOT OK
public string UDISECode { get; }

// OK
public string UdiseCode { get; }
```

---
Next: [Naming Convention: Types](./naming-conventions/Types.md)