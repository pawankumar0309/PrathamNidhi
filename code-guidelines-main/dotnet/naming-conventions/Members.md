# Members
### Type level non-static private field members.
All private field members in a type must be declared in camel case with underscore (`_`) prefix and `private readonly` modifier.

:heavy_check_mark: Do
```c#
public sealed class CasualLeaveHandler
{
  private readonly ILogger<CasualLeaveHandler> _logger;
}
```
:x: Don't use short names, or abbreviations in a field name. A name must be descriptive enough.
```c#
public sealed class CountryController
{
  // Not accepted
  private readonly MstCountryBal _MstCountryBAL;
}
```
:heavy_check_mark: Use name of the declaring type in camel case with `_` prefix.
```c#
public sealed class CountryController
{
  private readonly CountryService _countryService;
}
```
> [!NOTE]
> When a member is declared as `readonly`, it must be initialized inline, or from constructor.

A type level private field can be declared without `readonly` when there is a reason to change the value or reference of field in member methods.
```c#
public sealed class HeavyMapDataProcessor
{
  private IMapData _mapData;
  private readonly IMapDataFactory _mapDataFactory;

  int _counter = 0;

  public HeavyMapDataProcessor(IMapDataFactory mapDataFactory)
  {
    _mapDataFactory = mapDataFactory ?? throw new ArgumentNullException(nameof(mapDataFactory));
  }

  public IMapData GetMapData()
  {
    _counter++;
    return _mapData ??= mapDataFactory.Create();
  }
}
```
### Type level static private field members.
A static field with `private` modifier must be declared in camel case without `_` prefix.
```c#
private static readonly Color baseColor = Color.FromHex("#eeafa0");
```
> [!CAUTION]
> Do not create any static member mutable (without `readonly` keyword) because it produces unexpected and unwanted side effects.

### Local Members
All local members, except local functions, must be declared with camel case.
```C#
public void Add(int first, int second)
{
  int result = first + second;
  return result.
}

// A class member method with local function.
public IEnumerable<Address> GetAllAddress()
{
  ...
  return persons
    .Where(person => person.City != null)
    .Select(GetAddress)
    .OrderBy(address => address.City);

  static Address GetAddress(Person person)
  {
    return new Address(person.CityName, person.State, person.PinCode);
  }
}
```
Use `_` to discard parameters in Lambda Expressions, if they are not used in the code block.
```c#
buttonOk.Click += (_, _) =>
{
  ...
};
```

Use discard `_` to imply that the returned value or reference from a function is intentionally not used during invocation.
```c#
// Assuming that return type of AddNew is Address object,
// and we don't want to use it, we should use _.
_ = _addressHandler.AddNew(addressDto);

// NOT OK if address is not used further in code block.
Address address = _addressHandler.AddNew(addressDto);
```

### Public members
All public members must be declared in pascal case naming convention without any short form, or abbreviation.

A property represents data or state of the type. The name should be defined with noun, adjective, or third form of verb in English language.
```c#
public string Address { get; init; }

public bool Activated { get; }
//OR
public bool IsActive { get; }

public StepLevel StepLevel { get; set; }
```

Name boolean properties with an affirmative phrase, i.e `IsEnabled` instead of `IsDisabled`. Also, consider prefixing boolean properties with `Is`, `Has`, `Can`, `Allows`, or `Supports`.
```c#
public bool HasMembers { get; }

public bool AllowsModification { get; }
```

A method or local function name should use verbs or verb-object pairs.
```C#
public void Show()
{
  ...
}

public Address GetAddress(int addressId)
{
  ...
}
```
Also, don’t include `And` in the name of a method or local function. That implies that it is doing more than one thing, which violates the Single Responsibility Principle.
```c#
// NOT OK
public void CreateAddressAndUpdateCity(Address address, City city)
{

}
```

Use plural form in name when a method, property, or field returns an enumerable.
```c#
private readonly IEnumerable<string> _names;

public IEnumerable<City> GetCities()
{
...
}

public ICollection<Country> Countries { get; }
```

Use `List` suffix only when a member returns a `IList`, `IReadOnlyList`, or any of their implementation.
```c#
private readonly IList<Coordinate> _coordinateList;

public IReadOnlyList<City> GetCityList()
{
  return _context.Cities.Where(c => c.State == "Goa")
    .ToList();
}
```

Use `Set` suffix if a member returns `ISet`, `IReadOnlySet`, or any of their implementations.
```c#
private readonly ISet<Student> _studentSet;

public IReadOnlySet<City> GetCitySet()
{
  return _context.Cities.Where(c => c.State == "Goa")
    .ToHashSet();
}
```
Use `Async` suffix in a method only when there is another non-async method with same name.
```c#
public IReadOnlyList<City> GetCityList()
{
  return _context.Cities.Where(c => c.State == "Goa")
    .ToList();
}

public async Task<IReadOnlyList<City>> GetCityListAsync()
{
  return await _context.Cities.Where(c => c.State == "Goa")
    .ToListAsync();
}

// This method does not have any non-async declaration. So async suffix is not required.
public async Task<IReadOnlyList<Country>> GetCountryList()
{
  return await _context.Countries.ToListAsync();
}
```
Do not repeat the name of type in their members.
```c#
class Employee
{
  // NOT OK
  static GetEmployee() {...}
  DeleteEmployee() {...}

  // OK
  static Get() {...}
  Delete() {...}

  // Also OK.
  AddNewJob() {...}
  RegisterForMeeting() {...}
}
```
Declare members that handle events with `Handle` prefix.
```c#
buttonOk.Click += HandleOkClick;

private void HandleOkClick(sender s, EventArgs e)
{
  ...
}
```
---
Next: [Naming Convention: Entity Framework](./EF.md)
