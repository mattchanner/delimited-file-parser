# Mapping records

A record class describes one row of a file. `MapFromAttributes` turns its properties into column mappings when you build
the parser.

## Which properties are mapped

Every public instance property with a getter and a setter becomes a column. Read-only, write-only, static and indexed
properties are skipped. To leave out a property that would otherwise be mapped, mark it with `[IgnoreField]`:

```csharp
public class Animal
{
    public string? Name { get; set; }

    [IgnoreField]
    public DateTime ImportedAt { get; set; } = DateTime.UtcNow;
}
```

Each mapped property must have a [supported type](types-and-conversions.md). A property of any other type makes
`MapFromAttributes` throw an <xref:DelimitedFileParser.UnsupportedPropertyTypeException> naming the class and the type,
so a mistake shows up when the parser is built rather than while reading a file. Ignore the property if it isn't meant to
come from the file.

## Column names

By default a property reads the column with the same name. Use `[ColumnName]` when the file's name is different:

```csharp
[ColumnName("Body Weight")]
public decimal? BodyWeight { get; set; }
```

When the parser reads the header row it matches names without regard to case, and ignores spaces around them, so
`body weight`, `BODY WEIGHT` and ` Body Weight ` all find this property. The columns can be in any order, and columns
the class doesn't map are ignored.

Each column can only be mapped once. If two properties map to the same name (again ignoring case), `Build()` throws a
<xref:DelimitedFileParser.DuplicateColumnNameException>.

## Required fields

Mark a property `[RequiredField]` when every row must have it:

```csharp
[RequiredField]
public string? Name { get; set; }
```

This is checked in two places:

- **The header row.** If a required column isn't in the file at all, reading stops with an
  <xref:DelimitedFileParser.InvalidFileHeaderRowException>, whose `MissingRequiredColumns` lists every missing column.
  Nothing else in the file would be usable, so there is no point in reporting it row by row.
- **Each row.** If the field is empty, or the row ends before reaching it, the row gets a field error such as
  `Name is required`. That is the only error reported for the field: it isn't converted or validated as well.

Columns that aren't required may be missing from the file. Their properties are simply left as they are.

## What a header row must have

Reading a file fails with an <xref:DelimitedFileParser.InvalidFileHeaderRowException> when:

- the file is empty or has only blank lines,
- none of the header's columns match the record,
- a required column is missing (see `MissingRequiredColumns`),
- a mapped column appears twice (see `DuplicateColumns`), because the parser couldn't know which one you meant.

Blank lines before the header are skipped.

## Column order

The order of the properties doesn't matter when reading, because columns are found by name. It does matter when the
parser writes an [example file](example-files.md) for people to fill in. `[ColumnOrder]` sets it:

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

Columns are sorted by position, then by name. Columns without a position come after those with one.

## Setting up a parser in code

`MapFromAttributes` also reads three class level attributes: `[FieldDelimiter]`, `[QuoteCharacter]` and `[Culture]`.
They are described in [File format](file-format.md) and [Types and conversions](types-and-conversions.md). The builder
has methods for the same settings, which take precedence when called after `MapFromAttributes`:

```csharp
var parser = DelimitedInputBuilder
    .For<Animal>()
    .MapFromAttributes()
    .WithDelimiter('\t')
    .WithCulture(CultureInfo.InvariantCulture)
    .Build();
```

`Build()` throws an `InvalidOperationException` if no columns are mapped (usually because `MapFromAttributes` wasn't
called), or if the delimiter and quote character are the same or are a line break.
