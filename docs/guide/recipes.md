# Recipes

Complete examples for common jobs. They use this record:

```csharp
[Culture("en-GB")]
public class Animal
{
    [RequiredField]
    public string? Name { get; set; }

    [RequiredField]
    public string? Genus { get; set; }

    [ColumnName("Body Weight")]
    [NumericValidator(minValue: 0)]
    public decimal? BodyWeight { get; set; }
}
```

## Check an uploaded file in ASP.NET Core

Accept a CSV upload, save it only if every row is good, and otherwise tell the uploader exactly what to fix. Problems
with the whole file become a `400` with the exception's message; problems in rows become a list of line numbers and
messages.

```csharp
using DelimitedFileParser;
using DelimitedFileParser.Builder;
using DelimitedFileParser.Parser;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

var animalParser = DelimitedInputBuilder.For<Animal>().MapFromAttributes().Build();

app.MapPost("/animals/import", async (IFormFile file, CancellationToken cancellationToken) =>
{
    var animals = new List<Animal>();
    var problems = new List<object>();

    await using var stream = file.OpenReadStream();

    try
    {
        await foreach (var row in animalParser.ParseAsync(stream, cancellationToken: cancellationToken))
        {
            if (row.Success)
            {
                animals.Add(row.Result);
                continue;
            }

            problems.AddRange(row.FieldErrors.Select(e => new { line = row.LineNumber, column = e.FieldName, message = e.ErrorMessage }));
        }
    }
    catch (Exception ex) when (ex is InvalidFileHeaderRowException or DelimitedFileFormatException)
    {
        return Results.Problem(ex.Message, statusCode: StatusCodes.Status400BadRequest);
    }

    if (problems.Count > 0)
    {
        return Results.UnprocessableEntity(new { problems });
    }

    // Save the animals here
    return Results.Ok(new { imported = animals.Count });
})
.DisableAntiforgery();

app.Run();
```

The parser is built once, outside the handler, and shared by every request. For a browser form, keep the antiforgery
check and remove `DisableAntiforgery()`.

## Collect every problem into a report

When files come from people, it helps to send back one report covering every problem rather than the first one. Group
the errors by row:

```csharp
var report = parser
    .Parse(stream)
    .Where(row => !row.Success)
    .Select(row =>
        $"Line {row.LineNumber}: " + string.Join("; ", row.FieldErrors.Select(e => $"{e.FieldName}: {e.ErrorMessage}")))
    .ToList();
```

```text
Line 3: Body Weight: Decimal field conversion failed, field value was lots
Line 5: Name: Name is required; Body Weight: Column Body Weight cannot have a value less than 0
```

## Stop after the first few problems

A file with the wrong columns in the right places can produce an error on every row. Because reading is lazy, you can
stop once you've seen enough, without reading the rest of the file:

```csharp
var firstProblems = parser.Parse(stream).Where(row => !row.Success).Take(10).ToList();
```

## Tab separated files

Set the delimiter to a tab. Everything else, including quoting, works the same:

```csharp
[FieldDelimiter('\t')]
public class Animal { /* ... */ }
```

or, to read the same class from both kinds of file, build two parsers:

```csharp
var csvParser = DelimitedInputBuilder.For<Animal>().MapFromAttributes().Build();
var tsvParser = DelimitedInputBuilder.For<Animal>().MapFromAttributes().WithDelimiter('\t').Build();
```

## Files saved by Excel

Excel writes CSV using the settings of the computer it runs on. On a computer set up for Germany, France and many other
countries, that means semicolons between fields and commas in numbers:

```text
Name;Genus;Body Weight
Gepard;Acinonyx;50,5
```

Read those files with a matching delimiter and culture:

```csharp
var parser = DelimitedInputBuilder
    .For<Animal>()
    .MapFromAttributes()
    .WithDelimiter(';')
    .WithCulture(CultureInfo.GetCultureInfo("de-DE"))
    .Build();
```

Excel's plain "CSV" format is saved in the computer's legacy code page, not UTF-8, which garbles accented letters. Ask
for "CSV UTF-8" when saving if you can. Otherwise pass the encoding to `Parse`. `Encoding.Latin1` is built in; for
Windows code pages such as 1252, register them first:

```csharp
// Code page encodings are part of .NET but must be registered once before use
Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

foreach (var row in parser.Parse(stream, Encoding.GetEncoding(1252)))
{
    // ...
}
```
