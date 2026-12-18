<p align="center"><img src="https://raw.githubusercontent.com/mattchanner/delimited-file-parser/master/logo/logo.png" alt="" width="128" height="128"></p>

# DelimitedFileParser

[![CI](https://github.com/mattchanner/delimited-file-parser/actions/workflows/ci.yml/badge.svg)](https://github.com/mattchanner/delimited-file-parser/actions/workflows/ci.yml)
[![NuGet](https://img.shields.io/nuget/v/DelimitedFileParser)](https://www.nuget.org/packages/DelimitedFileParser)
[![Docs](https://img.shields.io/badge/docs-mattchanner.github.io-512bd4)](https://mattchanner.github.io/delimited-file-parser/docs/)

**[Website and documentation](https://mattchanner.github.io/delimited-file-parser/)**

DelimitedFileParser reads CSV and other delimited files into your own C# classes. Describe a row with a class and a few
attributes, and the parser gives you back one object per row, together with any problems it found in that row, so a
single bad value never stops the rest of the file.

- **Attributes, not code.** Column names, required fields, date formats, ranges, patterns and allowed values are all
  declared on the class. Add your own validators in a few lines.
- **Errors per row.** Each row comes back with its object and its errors, with line numbers and column names ready to
  show to whoever sent the file. Only problems with the file as a whole throw.
- **Real CSV.** Quoted fields can hold delimiters, doubled quotes and line breaks, as in RFC 4180. `O'Brien` is just a
  name. Any delimiter, and the culture of your choice for numbers and dates.
- **Lazy and reusable.** Rows are read as you enumerate, with `IEnumerable` or `IAsyncEnumerable`, so large files never
  sit in memory. Parsers are immutable and safe to share between threads.
- **No dependencies.** Built for .NET 10.

## Installation

```bash
dotnet add package DelimitedFileParser
```

## Example

Given a file like this:

```text
Name,Genus,Order,Body Weight,Date Weighed
Cheetah,Acinonyx,Carnivora,50.0,12/03/2018
Cow,Bos,Artiodactyla,lots,10/10/2017
```

describe a row:

```csharp
using DelimitedFileParser.Attributes;

[Culture("en-GB")]
public class Animal
{
    [RequiredField]
    public string? Name { get; set; }

    public string? Genus { get; set; }

    public string? Order { get; set; }

    [ColumnName("Body Weight")]
    [NumericValidator(minValue: 0)]
    public decimal? BodyWeight { get; set; }

    [ColumnName("Date Weighed")]
    [FieldConverter(ConversionType.Date, "dd/MM/yyyy")]
    public DateTime? WeighDate { get; set; }
}
```

then build a parser once and read the rows:

```csharp
using DelimitedFileParser.Builder;
using DelimitedFileParser.Parser;

IDelimitedFileParser<Animal> parser = DelimitedInputBuilder.For<Animal>().MapFromAttributes().Build();

using var stream = File.OpenRead("animals.csv");

foreach (ParsedRowResult<Animal> row in parser.Parse(stream))
{
    if (row.Success)
    {
        Console.WriteLine($"{row.Result.Name}: {row.Result.BodyWeight} kg");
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

```text
Cheetah: 50.0 kg
Line 3, Body Weight: Decimal field conversion failed, field value was lots
```

The cow's row still comes back, with its name, genus, order and date filled in.

## Documentation

- [Getting started](https://mattchanner.github.io/delimited-file-parser/docs/guide/getting-started.html)
- [Mapping records](https://mattchanner.github.io/delimited-file-parser/docs/guide/mapping-records.html): column names,
  required fields, column order
- [Types and conversions](https://mattchanner.github.io/delimited-file-parser/docs/guide/types-and-conversions.html):
  supported types, empty values, date and GUID formats, cultures
- [Validation](https://mattchanner.github.io/delimited-file-parser/docs/guide/validation.html): ranges, patterns,
  allowed values and your own validators
- [Reading files](https://mattchanner.github.io/delimited-file-parser/docs/guide/reading-files.html): `Parse`,
  `ParseAsync`, row results and exceptions
- [File format](https://mattchanner.github.io/delimited-file-parser/docs/guide/file-format.html): delimiters, quoting,
  line endings and encodings
- [Example files](https://mattchanner.github.io/delimited-file-parser/docs/guide/example-files.html): give people a
  header row to fill in
- [Recipes](https://mattchanner.github.io/delimited-file-parser/docs/guide/recipes.html): ASP.NET Core uploads, error
  reports, tab separated files, files saved by Excel
- [API reference](https://mattchanner.github.io/delimited-file-parser/docs/api/)

## Upgrading from 1.x

Version 2 replaces the Reactive Extensions observable with `Parse` and `ParseAsync`, which return the rows directly, and
fixes several ways version 1 could misread a file (such as an apostrophe in an unquoted field). Record classes carry
over largely unchanged. See
[Migrating from 1.x](https://mattchanner.github.io/delimited-file-parser/docs/guide/migrating-from-1.x.html).

## Contributing

Build and test with the .NET 10 SDK. Warnings are treated as errors.

```bash
dotnet build
dotnet test --solution DelimitedFileParser.sln
```

Code is formatted with [CSharpier](https://csharpier.com), run on staged files by a
[Husky.Net](https://alirezanet.github.io/Husky.Net/) pre-commit hook. The hook installs itself the first time you
restore or build (set `HUSKY=0` to skip). To format everything: `dotnet tool restore && dotnet csharpier format .`

The website is `site/` (the landing page), `samples/SiteDemo` (which runs the parser over the landing page's sample
files) and `docs/` (DocFX), published by `.github/workflows/pages.yml`. To build and preview it locally:

```bash
dotnet tool restore
dotnet build src/DelimitedFileParser -c Release
dotnet docfx docs/docfx.json --serve                         # docs only, at http://localhost:8080
cp logo/logo.svg site/assets/ && dotnet run --project samples/SiteDemo -- site/demo-data.js   # then open site/index.html
```

## Licence

[MIT](LICENSE).
