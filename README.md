# DelimitedFileParser

A delimited file parser with support for mapping CSV data to generic types.

- RFC 4180 quoting: quoted fields may contain delimiters, line breaks and doubled (`""`) quotes
- Attribute based mapping, validation and type conversion
- Lazy `IEnumerable` and `IAsyncEnumerable` APIs, with no external dependencies
- Per-row error reporting, with line numbers, rather than failing the whole file
- Immutable, thread-safe parsers that can be reused

# Installation

```bash
dotnet add package DelimitedFileParser
```

Version 2 targets .NET 10. Version 1 (.NET Standard 2.0, Rx based) remains available on NuGet.

# Getting started

Using the following CSV file as an example:

| Name       | Genus    | Order        | Sleep Total | Body Weight | Date Weighed |
| ---------- | -------- | ------------ | ----------- | ----------- | ------------ |
| Cheetah    | Acinonyx | Carnivora    | 12.1        | 50.000      | 12/03/2018   |
| Cow        | Bos      | Artiodactyla | 4.0         | 600.000     | 10/10/2017   |
| Guinea pig | Cavis    | Rodentia     | 9.4         | 0.728       | 16/11/2017   |

Define a class to describe each row of data:

```cs
public class Animal
{
    public string Name { get; set; }

    public string Genus { get; set; }

    public string Order { get; set; }

    public decimal? SleepTotal { get; set; }

    public decimal? BodyWeight { get; set; }

    public DateTime? WeighDate { get; set; }
}
```

Then build a parser and enumerate the rows:

```cs
IDelimitedFileParser<Animal> parser =
    DelimitedInputBuilder
        .For<Animal>()
        .MapFromAttributes()
        .Build();

using Stream input = File.OpenRead("animals.csv");

foreach (ParsedRowResult<Animal> row in parser.Parse(input))
{
    if (row.Success)
    {
        Save(row.Result);
    }
    else
    {
        foreach (FieldError error in row.FieldErrors)
        {
            Console.WriteLine($"Line {row.LineNumber}, {error.FieldName}: {error.ErrorMessage}");
        }
    }
}
```

The first non-blank line of the input must be a header row. Columns are matched to properties by name, ignoring case and surrounding whitespace, and may appear in any order. Columns in the file that are not mapped are ignored.

# Class configuration

There are a number of attributes that can be used to influence how a type is parsed and validated.

## File format

By default the parser expects fields to be separated with a comma `,` and quoted with a double quote `"`. These can be changed with class level attributes:

```cs
[FieldDelimiter('\t')]
[QuoteCharacter('\'')]
public class Animal
{
    // ...
}
```

Quoting follows RFC 4180:

- A field is quoted only when the quote character is its first non-whitespace character, so `O'Brien` or `12" ruler` in an unquoted field are read as written.
- Inside a quoted field, delimiters and line breaks are part of the value and a doubled quote (`""`) is a literal quote.
- Unquoted fields are trimmed of surrounding whitespace; quoted fields are not.
- Lines may end with CRLF, LF or CR. Blank lines are skipped.

## Culture

Numbers and dates are parsed with `CultureInfo.CurrentCulture` at the time of parsing. To parse files in a fixed format regardless of where the code runs, specify a culture (an empty string means the invariant culture):

```cs
[FieldDelimiter(';')]
[Culture("de-DE")]
public class Animal
{
    // ...
}
```

## Mapping columns

Some properties in the class can map directly to the column defined within the file as their names match up. Others however do not map directly, so additional metadata is needed to instruct the parser how to map the CSV data.

The `[ColumnName]` attribute can be used to tell the parser how a property maps to a column in a file:

```cs
public class Animal
{
    public string Name { get; set; }

    public string Genus { get; set; }

    public string Order { get; set; }

    [ColumnName("Sleep Total")]
    public decimal? SleepTotal { get; set; }

    [ColumnName("Body Weight")]
    public decimal? BodyWeight { get; set; }

    [ColumnName("Date Weighed")]
    public DateTime? WeighDate { get; set; }
}
```

All public properties with a getter and a setter are mapped. Use `[IgnoreField]` to exclude a property. Each column name may only be mapped once; mapping two properties to the same column throws a `DuplicateColumnNameException` when the parser is built.

## Mandatory fields

A property on a class can be marked as `[RequiredField]`. If this column is not present in the header row, parsing fails with an `InvalidFileHeaderRowException` listing the missing columns.

If the field is empty, or missing because the row is shorter than the header, a `FieldError` is reported for that property.

```cs
public class Animal
{
    [RequiredField]
    public string Name { get; set; }

    [RequiredField]
    public string Genus { get; set; }

    [RequiredField]
    public string Order { get; set; }

    [ColumnName("Sleep Total")]
    public decimal? SleepTotal { get; set; }

    [ColumnName("Body Weight")]
    public decimal? BodyWeight { get; set; }

    [ColumnName("Date Weighed")]
    public DateTime? WeighDate { get; set; }
}
```

## Property mapping

As fields are mapped to properties on a class, data type validation is performed to ensure the parsed data can be converted to the destination type. The following property types are supported:

| Type                      | Accepted values                                    |
| ------------------------- | -------------------------------------------------- |
| `string`                  | Anything                                           |
| `bool` / `bool?`          | `true`, `false`, `yes`, `no` (case-insensitive)    |
| `int` / `int?`            | Integers, with optional thousands separators       |
| `decimal` / `decimal?`    | Numbers, with optional thousands and currency      |
| `double` / `double?`      | Numbers, with optional thousands separators        |
| `DateTime` / `DateTime?`  | Dates in the culture's formats, or a custom format |
| `Guid` / `Guid?`          | GUIDs in any standard format, or a custom format   |

Nullable types are recommended for value type fields so it is easier to identify whether a value is present in the file or not, as a value of 0 is ambiguous. An empty value for a nullable property is converted to `null`; an empty value for a non-nullable value type is reported as a conversion error.

If a value cannot be converted from a string to the destination type, an appropriate `FieldError` will be raised for that row. Other properties of the row are still populated.

A property of any other type causes `MapFromAttributes` to throw an `UnsupportedPropertyTypeException`.

### Custom conversions

The file may contain dates in any number of formats. It is possible to tell the parser how to interpret the field value by decorating the property with a `[FieldConverter]` attribute. This attribute is given a conversion type, and a format to apply:

| Conversion type           | Property type            | Format                                                        |
| ------------------------- | ------------------------ | ------------------------------------------------------------- |
| `ConversionType.Date`     | `DateTime` / `DateTime?` | A date format string; any time component is discarded         |
| `ConversionType.DateTime` | `DateTime` / `DateTime?` | A date and time format string                                 |
| `ConversionType.Guid`     | `Guid` / `Guid?`         | A GUID format specifier: `N`, `D`, `B`, `P` or `X`            |

An optional third argument sets the format shown to users in error messages, e.g. `[FieldConverter(ConversionType.Date, "dd/MM/yyyy", "DD/MM/YYYY")]`.

```cs
public class Animal
{
    [RequiredField]
    public string Name { get; set; }

    [RequiredField]
    public string Genus { get; set; }

    [RequiredField]
    public string Order { get; set; }

    [ColumnName("Sleep Total")]
    public decimal? SleepTotal { get; set; }

    [ColumnName("Body Weight")]
    public decimal? BodyWeight { get; set; }

    [ColumnName("Date Weighed")]
    [FieldConverter(ConversionType.Date, "dd/MM/yyyy")]
    public DateTime? WeighDate { get; set; }
}
```

Applying a conversion to a property of the wrong type causes `MapFromAttributes` to throw an `InvalidConversionTypeException`.

## Property validation

It may be necessary for extra validation to be applied to a field other than what has already been described. The following attributes enable metadata based validation to be applied.

Validators check the raw text of non-empty fields before it is converted. Empty fields are not validated, so use `[RequiredField]` when a value must be present. If a validator fails, the property is left unset.

### NumericValidator attribute

The `[NumericValidator]` attribute allows a property to be decorated with a minimum or maximum value (or both).

```cs
public class Animal
{
    [ColumnName("Body Weight")]
    [NumericValidator(minValue: 0.0)]
    public decimal? BodyWeight { get; set; }

    [ColumnName("Sleep Total")]
    [NumericValidator(minValue: 0, maxValue: 24)]
    public decimal? SleepTotal { get; set; }
}
```

Values falling outside the range set by a numeric validator will cause a `FieldError` to be reported with appropriate text.

### RegexValidator attribute

The `[RegexValidator]` attribute allows a regular expression to be applied to the source string for a property. If the value does not match the provided pattern, a `FieldError` will be reported with a custom message. Remember to anchor the pattern (`^...$`) if the whole value must match. The pattern is compiled with `RegexOptions.IgnorePatternWhitespace`, so escape literal spaces (`\ `) or use `\s`.

```cs
public class Animal
{
    [RequiredField]
    [RegexValidator(@"^[A-Za-z\s]+$", "Invalid animal name")]
    public string Name { get; set; }
}
```

### AllowedValues attribute

The `[AllowedValues]` attribute constrains the value of a field to a list of predetermined strings, compared case-insensitively.

```cs
public class ConstrainedClass
{
    [AllowedValues("Value1", "Value2")]
    public string EnumerationField { get; set; }
}
```

### Custom validators

The validation system can be extended by defining your own validator attributes. As an example, we will create an attribute that requires values to start with a capital letter.

A new attribute type extends `DelimitedFileParser.Attributes.ValidatorAttribute` and returns an `IFieldValidator` which performs the validation:

```cs
using DelimitedFileParser.Attributes;
using DelimitedFileParser.Validation;

public sealed class TitleCaseValidatorAttribute : ValidatorAttribute
{
    public override IFieldValidator CreateValidator() => new TitleCaseValidator();

    private sealed class TitleCaseValidator : IFieldValidator
    {
        public bool Validate(string fieldValue, FieldValidationContext context, ICollection<string> errorCollector)
        {
            if (char.IsUpper(fieldValue[0]))
            {
                return true;
            }

            errorCollector.Add($"{context.ColumnName} should start with a capital letter, but was {fieldValue}");
            return false;
        }
    }
}
```

`FieldValidationContext` provides the column name, property name and the culture used for parsing. Now the custom validator has been created, it can be added to the class:

```cs
public class Animal
{
    [RequiredField]
    [TitleCaseValidator]
    public string Name { get; set; }

    [RequiredField]
    [TitleCaseValidator]
    public string Genus { get; set; }
}
```

# Building a parser

A parser is constructed using `DelimitedInputBuilder`. `MapFromAttributes` creates the mappings from the attributes described above, and the format can also be set (or overridden) in code:

```cs
IDelimitedFileParser<Animal> parser =
    DelimitedInputBuilder
        .For<Animal>()
        .MapFromAttributes()
        .WithDelimiter('|')
        .WithQuoteCharacter(null) // disable quoting
        .WithCulture(CultureInfo.InvariantCulture)
        .Build();
```

Parsers are immutable, so build one per record type and reuse it, including from several threads at once.

## Using the parser

`Parse` accepts a `TextReader` or a `Stream` and returns a lazily evaluated sequence of `ParsedRowResult<T>`; rows are read as you enumerate. For streams, the encoding is detected from a byte order mark, falling back to UTF-8 or the encoding you pass. The reader or stream is not disposed.

```cs
foreach (ParsedRowResult<Animal> row in parser.Parse(stream, Encoding.Latin1))
{
    // ...
}
```

`ParseAsync` does the same asynchronously:

```cs
await foreach (ParsedRowResult<Animal> row in parser.ParseAsync(stream, cancellationToken: token))
{
    // ...
}
```

Each `ParsedRowResult<T>` contains:

| Property      | Description                                                                         |
| ------------- | ----------------------------------------------------------------------------------- |
| `LineNumber`  | The line the row starts on (the header is line 1; blank lines are counted)          |
| `Success`     | `true` if there were no field errors                                                |
| `Result`      | The created instance, with every valid field applied                                |
| `FieldErrors` | The errors found in the row, each with the column name, property name and a message |
| `Fields`      | The raw field values, keyed by property name                                        |

Problems with the file as a whole are thrown as exceptions while enumerating:

| Exception                       | Cause                                                                                     |
| ------------------------------- | ----------------------------------------------------------------------------------------- |
| `InvalidFileHeaderRowException` | No header row, no recognised columns, missing required columns or repeated mapped columns |
| `DelimitedFileFormatException`  | A quoted field is never closed (the exception gives the line it starts on)                |

# Producing example files

The parser is able to generate an example file with all expected headers that it has a mapping for. This can be useful as a guide to users to know what file format is expected of them.

```cs
string header = parser.CreateExampleHeader();
Stream file = parser.CreateExampleFileStream(); // UTF-8
```

For the `Animal` class above this produces:

```
Body Weight,Date Weighed,Genus,Name,Order,Sleep Total\r\n
```

Column names containing the delimiter, the quote character or a line break are quoted.

## Column ordering

You may have observed that the example headers output by the parser are sorted alphabetically. This may be undesirable as a user is likely to expect key fields for the record to appear at the start of the table. It is possible to influence the ordering by assigning `[ColumnOrder]` attributes to the properties. This attribute takes a position number which is used to sort the columns before generating the headers. Column order only affects example files; when parsing, columns are matched by name.

The column order can start at any position, not just 0, and can be omitted from non key properties or even be duplicated across groups of properties. The properties are sorted first by their position, and then by their column name.

```cs
public class Animal
{
    [ColumnOrder(0)]
    public string Name { get; set; }

    [ColumnOrder(1)]
    public string Genus { get; set; }

    [ColumnOrder(2)]
    public string Order { get; set; }

    [ColumnName("Sleep Total")]
    [ColumnOrder(3)]
    public decimal? SleepTotal { get; set; }

    [ColumnName("Body Weight")]
    public decimal? BodyWeight { get; set; }

    [ColumnName("Date Weighed")]
    [FieldConverter(ConversionType.Date, "dd/MM/yyyy")]
    public DateTime? WeighDate { get; set; }
}
```

The above class definition would generate the following example file:

```
Name,Genus,Order,Sleep Total,Body Weight,Date Weighed\r\n
```

# Upgrading from version 1

- The Rx based `RowParsed` observable and `ParseStream` method are replaced by `Parse` and `ParseAsync`, which return the rows directly. Header problems are thrown as exceptions instead of being sent to `OnError`.
- Values are parsed with `CultureInfo.CurrentCulture` (previously `CurrentUICulture`); use `[Culture]` or `WithCulture` to fix the culture.
- Only a double quote is treated as a quote by default. Files that quote with single quotes need `[QuoteCharacter('\'')]`.
- Custom validators implement `IFieldValidator.Validate(string, FieldValidationContext, ICollection<string>)` and override the now public `ValidatorAttribute.CreateValidator`.
- Validators are no longer run on empty values, so `[AllowedValues]` no longer rejects empty optional fields.
- `ParsedRowResult<T>.Fields` and `FieldErrors` are read-only collections, and `FieldError` is a record.
- The built-in converter classes (`BooleanConverter`, `DoubleConverter`, `StringConverter`) are no longer public.

# Contributing

The repository uses [CSharpier](https://csharpier.com) for formatting, run on staged files by a [Husky.Net](https://alirezanet.github.io/Husky.Net/) pre-commit hook. The hook is installed automatically the first time you restore or build the solution (set `HUSKY=0` to skip). To set it up manually, or to format everything:

```bash
dotnet tool restore
dotnet husky install
dotnet csharpier format .
```

Build and test with the .NET 10 SDK; warnings are treated as errors:

```bash
dotnet build
dotnet test --solution DelimitedFileParser.sln
```
