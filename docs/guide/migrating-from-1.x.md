# Migrating from 1.x

Version 2 targets .NET 10, drops the dependency on Reactive Extensions, and fixes several ways version 1 could misread a
file. Your record classes and most attributes carry over unchanged. This page lists everything you might need to change.

## Reading rows

Version 1 pushed rows to an observable. Version 2 returns them, so you read them with `foreach` and handle problems with
ordinary control flow.

Before:

```csharp
parser.RowParsed.Subscribe(
    Observer.Create<ParsedRowResult<Animal>>(
        row => { /* one row */ },
        error => { /* the header row was wrong */ },
        () => { /* finished */ }));

parser.ParseStream(stream);
```

After:

```csharp
try
{
    foreach (var row in parser.Parse(stream))
    {
        // one row
    }

    // finished
}
catch (InvalidFileHeaderRowException ex)
{
    // the header row was wrong; ex.MissingRequiredColumns lists what's missing
}
```

There is also `ParseAsync`, which returns an `IAsyncEnumerable`. See [Reading files](reading-files.md).

If you relied on several subscribers seeing the same rows, enumerate once and hand each row to each consumer.

## Parsers can be reused

A version 1 parser could only read one file: a second `ParseStream` silently produced no rows. Version 2 parsers can be
reused, and shared between threads, so you can build each one once and keep it.

## Behaviour changes

| Area | Version 1 | Version 2 |
| --- | --- | --- |
| Quotes | `'` and `"` started a quoted section anywhere, so `O'Brien` swallowed the rest of the file | Only `"` quotes, and only at the start of a field. `""` inside quotes is a literal quote. For single quotes, add `[QuoteCharacter('\'')]`. |
| Culture | `CultureInfo.CurrentUICulture` | `CultureInfo.CurrentCulture`, or the culture from `[Culture]` or `WithCulture` |
| Short rows | Required fields missing from the end of a row weren't reported | Reported as `… is required` |
| Empty required fields | Two errors for a non-nullable property: missing, and failed to convert | One error: missing |
| Validators | Ran on empty values, so `[AllowedValues]` rejected empty optional fields | Only run on non-empty values |
| `[NumericValidator]` maximum | The "too large" message showed the minimum | Shows the maximum |
| `ConversionType.Date` | Same as `DateTime` | Drops the time of day |
| Line numbers | Counted records | Count physical lines, so they stay right after a quoted line break |

## API changes

- `IDelimitedFileParser<T>.RowParsed` and `ParseStream` are replaced by `Parse` and `ParseAsync`.
- `ParsedRowResult<T>.Fields` is an `IReadOnlyDictionary<string, string>` and `FieldErrors` an
  `IReadOnlyList<FieldError>`. `FieldError` is a record.
- Custom validators: `ValidatorAttribute.CreateValidator` is now `public`, so you can override it from your own
  assembly, and `IFieldValidator.Validate` takes a <xref:DelimitedFileParser.Validation.FieldValidationContext> instead of
  the internal property mapping. In version 1 the documented extension point couldn't actually be used from outside the
  library. See [Writing your own validator](validation.md#writing-your-own-validator).
- `BooleanConverter`, `DoubleConverter` and `StringConverter` are no longer public. They were never used by the public API.
- `InvalidFileHeaderRowException` now has a message and the `MissingRequiredColumns` and `DuplicateColumns` lists.
- New: `[QuoteCharacter]`, `[Culture]`, `ConversionType.Guid`, `CreateExampleHeader()`, and the builder methods
  `WithDelimiter`, `WithQuoteCharacter` and `WithCulture`.
- New exceptions: <xref:DelimitedFileParser.DuplicateColumnNameException> when two properties map to the same column,
  and <xref:DelimitedFileParser.DelimitedFileFormatException> for a quote that's never closed.

## Packages

Remove the `System.Reactive.*` packages if nothing else in your project uses them. Version 2 has no dependencies.
