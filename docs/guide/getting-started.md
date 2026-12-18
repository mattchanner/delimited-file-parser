# Getting started

This page reads a small CSV file into C# objects and reports the rows that have problems. You need the
[.NET 10 SDK](https://dotnet.microsoft.com/download).

## Install the package

```bash
dotnet add package DelimitedFileParser
```

## The file

Save this as `animals.csv`:

```text
Name,Genus,Order,Body Weight,Date Weighed
Cheetah,Acinonyx,Carnivora,50.0,12/03/2018
Cow,Bos,Artiodactyla,lots,10/10/2017
Guinea pig,Cavia,Rodentia,0.728,16/11/2017
```

The first line is the header row. The parser uses it to find each column, so the columns can come in any order.

## Describe a row

Write a class with a property for each column you want. The property names match the column names, ignoring case, and
attributes cover the rest:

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

- `[Culture]` reads numbers and dates the British way, whatever the culture of the machine running the code.
- `[RequiredField]` means the file must have a `Name` column, and every row must have a name.
- `[ColumnName]` maps a property to a column whose name isn't a valid C# identifier.
- `[NumericValidator]` rejects negative weights.
- `[FieldConverter]` reads dates in an exact format rather than any format the culture accepts.

The record class needs a public parameterless constructor, and the properties a public getter and a setter.

## Build a parser

```csharp
using DelimitedFileParser.Builder;
using DelimitedFileParser.Parser;

IDelimitedFileParser<Animal> parser = DelimitedInputBuilder
    .For<Animal>()
    .MapFromAttributes()
    .Build();
```

`MapFromAttributes` reads the class and its attributes once. Build one parser per record type and keep it: parsers are
immutable and safe to share between threads.

## Read the rows

```csharp
using var stream = File.OpenRead("animals.csv");

foreach (ParsedRowResult<Animal> row in parser.Parse(stream))
{
    if (row.Success)
    {
        Console.WriteLine($"{row.Result.Name}: {row.Result.BodyWeight} kg on {row.Result.WeighDate:yyyy-MM-dd}");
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

This prints (the weights in your machine's number format):

```text
Cheetah: 50.0 kg on 2018-03-12
Line 3, Body Weight: Decimal field conversion failed, field value was lots
Guinea pig: 0.728 kg on 2017-11-16
```

The cow's weight isn't a number, so that row comes back with an error. It still has its name, genus, order and date,
and the parser carries on with the guinea pig.

## Next steps

- [Reading files](reading-files.md) explains everything a row gives you, and the problems that stop a file altogether.
- [Mapping records](mapping-records.md) and [Validation](validation.md) cover the attributes in detail.
- [Recipes](recipes.md) has complete examples, such as checking an uploaded file in ASP.NET Core.
