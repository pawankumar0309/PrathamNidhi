# Entity Framework
Create EF context class with `DbContext` suffix.
```c#
public sealed class MasterDbContext : DbContext
{
  ...
}
```
An entity class name must match with the database table, or view it is being mapped with.
```c#
// Table name: ProcurementConsolidation
public sealed class ProcurementConsolidation
```

A primary key property in EF entity must be named `Id`.
```c#
// Table name: Country
public sealed class Country
{
  // Primary key in Country table is expected to be named Id as well.
  public Guid Id { get; set; }
}
```
If a primary key column name in database is not `Id`, map it.
```c#
// Table name: Country
public sealed class Country
{
  [Column("CountryId")]
  public Guid Id { get; set; }
}
// OR in EF Context class
protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    modelBuilder.Entity<Country>()
        .Property(b => b.Id)
        .HasColumnName("CountryId");
}
```
A reference key in an entity class must have a property name with parent table prefix followed by `Id`.
```c#
public sealed class City
{
  public Guid Id { get; set; }
  
  // A reference to Country table.
  public Guid CountryId { get; set; }
}
```
In EF context class, the entity `DbSet<T>` property must have plural name.
```c#
public sealed class MasterDbContext : DbContext
{
  public DbSet<Country> Countries { get; set; }
}
```
---
Next: [Naming Convention: Dos and Don'ts](./DosDonts.md)