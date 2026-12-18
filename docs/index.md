---
_disableToc: true
---
# DelimitedFileParser documentation

DelimitedFileParser reads CSV and other delimited files into your own C# classes. Describe a row with a class and a few
attributes, and the parser gives you back one object per row, together with any problems it found in that row, so a
single bad value never stops the rest of the file.

```csharp
public class Animal
{
    [RequiredField]
    public string? Name { get; set; }

    [ColumnName("Body Weight")]
    [NumericValidator(minValue: 0)]
    public decimal? BodyWeight { get; set; }
}

var parser = DelimitedInputBuilder.For<Animal>().MapFromAttributes().Build();

foreach (var row in parser.Parse(File.OpenRead("animals.csv")))
{
    if (row.Success)
        Console.WriteLine($"{row.Result.Name} weighs {row.Result.BodyWeight} kg");
    else
        Console.WriteLine($"Line {row.LineNumber}: {row.FieldErrors[0].ErrorMessage}");
}
```

## Start here

- [Getting started](guide/getting-started.md): install the package, describe a row and read your first file.
- [Reading files](guide/reading-files.md): what each row gives you, and the few problems that stop a file altogether.

## Go further

- [Mapping records](guide/mapping-records.md): which properties are read, column names, required columns and order.
- [Types and conversions](guide/types-and-conversions.md): numbers, dates, GUIDs, empty values and cultures.
- [Validation](guide/validation.md): ranges, patterns, allowed values and your own checks.
- [File format](guide/file-format.md): delimiters, quoting, line endings and encodings.
- [Example files](guide/example-files.md): give people a header row to fill in.
- [Recipes](guide/recipes.md): uploads in ASP.NET Core, error reports, tab separated files and files saved by Excel.

## Reference

- [API reference](api/index.md): every public type, generated from the source.
- [Migrating from 1.x](guide/migrating-from-1.x.md): what changed in version 2 and how to update your code.
