# Example files

When people prepare files for you by hand, the easiest way to get the columns right is to give them a file that already
has them. A parser can write the header row it expects.

```csharp
string header = parser.CreateExampleHeader();
```

```csharp
Stream template = parser.CreateExampleFileStream();
```

`CreateExampleHeader` returns the header row as a string, ending with `\r\n`. `CreateExampleFileStream` returns the same
text as a UTF-8 stream, positioned at the start and ready to send as a download:

```csharp
app.MapGet("/animals/template.csv", () =>
    Results.File(Parsers.Animals.CreateExampleFileStream(), "text/csv", "animals.csv"));
```

## What goes in it

Every mapped column, using the delimiter the parser reads with. Ignored properties are left out. A column name that
contains the delimiter, the quote character or a line break is quoted, with any quotes doubled, so the parser can read
its own template back.

## Column order

Without any `[ColumnOrder]` attributes, the columns are in alphabetical order:

```csharp
public class Animal
{
    public string? Name { get; set; }

    public string? Genus { get; set; }

    [ColumnName("Body Weight")]
    public decimal? BodyWeight { get; set; }
}
```

```text
Body Weight,Genus,Name
```

People usually expect the key columns first. `[ColumnOrder]` takes a position: columns are sorted by position, then by
name, and columns without a position go last. Positions don't need to start at 0 or be consecutive, and several columns
can share one:

```csharp
public class Animal
{
    [ColumnOrder(0)]
    public string? Name { get; set; }

    [ColumnOrder(1)]
    public string? Genus { get; set; }

    [ColumnName("Body Weight")]
    public decimal? BodyWeight { get; set; }
}
```

```text
Name,Genus,Body Weight
```

Column order only affects example files. When reading, columns are always found by name.
