# Reading files

A parser reads from a stream or a `TextReader` and gives you one result per row, as you ask for them.

## Parse and ParseAsync

| Method | Returns |
| --- | --- |
| `Parse(Stream stream, Encoding? encoding = null)` | `IEnumerable<ParsedRowResult<T>>` |
| `Parse(TextReader reader)` | `IEnumerable<ParsedRowResult<T>>` |
| `ParseAsync(Stream stream, Encoding? encoding = null, CancellationToken cancellationToken = default)` | `IAsyncEnumerable<ParsedRowResult<T>>` |
| `ParseAsync(TextReader reader, CancellationToken cancellationToken = default)` | `IAsyncEnumerable<ParsedRowResult<T>>` |

```csharp
foreach (var row in parser.Parse(stream))
{
    // ...
}

await foreach (var row in parser.ParseAsync(stream, cancellationToken: cancellationToken))
{
    // ...
}
```

Use `ParseAsync` when reading from the network or anywhere else that waits, such as an uploaded file or a blob, so the
thread isn't blocked while the next block of the file arrives.

### Reading is lazy

Nothing is read until you start enumerating, and then only as much as needed for the next row. So:

- **Big files are fine.** Only the current row is held in memory, plus a small buffer.
- **You can stop early.** `parser.Parse(stream).Take(10)` reads ten rows and stops.
- **Errors arrive while enumerating**, not when you call `Parse`. A bad header row throws on the first `MoveNext`.
- **Each enumeration reads the stream again, from where it is.** After one pass the stream is at its end, so a second
  pass finds no header row and throws. Enumerate once (call `ToList()` if you need the rows more than once), or rewind
  the stream first.

### Who closes the stream

The parser never closes the stream or reader you give it. Dispose it yourself, usually with `using`.

## What each row gives you

<xref:DelimitedFileParser.Parser.ParsedRowResult`1> has:

| Property | Description |
| --- | --- |
| `LineNumber` | The line the row starts on. The header is line 1, and blank lines are counted. |
| `Success` | `true` when the row has no field errors |
| `Result` | The new instance of your record, with every field that converted and validated set |
| `FieldErrors` | The problems found in the row, in the order of the record's properties |
| `Fields` | The text of each field present in the row, keyed by property name |

Each <xref:DelimitedFileParser.Parser.FieldError> has the `FieldName` (the column name in the file), the `PropertyName`
it maps to, and an `ErrorMessage`.

`Result` is never `null`, even when the row has errors, so you can use the values that did read, for example to show
which record an error belongs to:

```csharp
foreach (var row in parser.Parse(stream))
{
    if (!row.Success)
    {
        Console.WriteLine($"Line {row.LineNumber} ({row.Result.Name ?? "no name"}):");
        foreach (var error in row.FieldErrors)
        {
            Console.WriteLine($"  {error.FieldName}: {error.ErrorMessage}");
        }
    }
}
```

`Fields` is handy for showing the original text next to an error, since the property only holds a value that converted.

## Problems that stop the whole file

Problems with a single value are reported on the row. A few problems mean nothing in the file can be trusted, and those
throw an exception while you enumerate:

| Exception | When |
| --- | --- |
| <xref:DelimitedFileParser.InvalidFileHeaderRowException> | The file is empty, its header row matches none of the record's columns, a required column is missing (`MissingRequiredColumns`), or a mapped column appears twice (`DuplicateColumns`). Thrown before any rows are returned. |
| <xref:DelimitedFileParser.DelimitedFileFormatException> | A quoted field is never closed. `LineNumber` is the line the broken row starts on. Earlier rows have already been returned. |
| `OperationCanceledException` | `ParseAsync` was cancelled with its token. |

Their messages are written to be shown to the person who supplied the file, for example
`The header row is missing the required columns: Name, Genus.`

## Reusing a parser

A parser holds no state between reads. Build one per record type, when your app starts or in a static field, and use it
for every file, including from several threads at once:

```csharp
public static class Parsers
{
    public static readonly IDelimitedFileParser<Animal> Animals =
        DelimitedInputBuilder.For<Animal>().MapFromAttributes().Build();
}
```

Building a parser uses reflection and compiles a setter for each property, so it's worth doing once.
