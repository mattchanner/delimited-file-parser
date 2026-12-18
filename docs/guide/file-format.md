# File format

The parser reads CSV as described in [RFC 4180](https://www.rfc-editor.org/rfc/rfc4180), and the same rules with
other delimiters. This page covers the details that decide how a line of text becomes fields.

## Delimiters

Fields are separated by commas unless you say otherwise. Set another delimiter on the class:

```csharp
[FieldDelimiter('\t')]
public class Animal { /* ... */ }
```

or on the builder, which takes precedence when called after `MapFromAttributes`:

```csharp
var parser = DelimitedInputBuilder.For<Animal>().MapFromAttributes().WithDelimiter(';').Build();
```

Any character works except a line break or the quote character.

## Quoted fields

A field that contains the delimiter, a quote or a line break is wrapped in double quotes:

```text
Name,Description,Price
"Bolt, M6","Zinc plated, ""bright"" finish",0.12
Washer,"Pack of 100.
Fits M6 bolts.",1.50
```

| Field | Value |
| --- | --- |
| `"Bolt, M6"` | `Bolt, M6` |
| `"Zinc plated, ""bright"" finish"` | `Zinc plated, "bright" finish` |
| `"Pack of 100.`↵`Fits M6 bolts."` | `Pack of 100.`↵`Fits M6 bolts.` |

The rules:

- **A quote only starts a quoted field when it's the field's first character** (spaces before it are ignored). A quote
  anywhere else is ordinary text, so `O'Brien` and `5' 4"` are read as written.
- **Inside a quoted field, two quotes in a row are one quote**, and delimiters and line breaks are part of the value.
- **Spaces around unquoted fields are trimmed. Quoted fields keep theirs**, so `" padded "` is ` padded `.
- **Anything after the closing quote and before the delimiter**, other than spaces, is kept: `"abc"def` reads as
  `abcdef`. Files shouldn't contain this, but the parser doesn't reject it.
- **A quoted field that's never closed** would swallow the rest of the file, so reading stops with a
  <xref:DelimitedFileParser.DelimitedFileFormatException>. Its `LineNumber` is the line the broken row starts on. Rows
  before it have already been returned by then.

### Other quote characters

Some systems quote with single quotes. Set the quote character on the class or the builder:

```csharp
[QuoteCharacter('\'')]
public class Animal { /* ... */ }
```

To turn quoting off, so that quotes are always ordinary text, call `WithQuoteCharacter(null)` on the builder.

## Lines and rows

- Lines can end with `\r\n`, `\n` or `\r`, and one file can mix them.
- The first line that isn't blank is the header row.
- Blank lines are skipped, and so are rows whose fields are all empty, such as `,,,`. They still count towards line
  numbers.
- A row's `LineNumber` is the line it starts on, counting the header as line 1. A row with a quoted line break covers
  more than one line, and the next row's number takes that into account.
- Rows with fewer fields than the header leave the remaining properties unset, and report any
  [required](mapping-records.md#required-fields) ones as missing. Extra fields at the end of a row are ignored.

## Encodings

`Parse(Stream)` reads UTF-8 unless the stream starts with a byte order mark for another Unicode encoding, which is
detected and skipped. For files in another encoding, such as Latin-1, pass it in. It's used whenever there's no byte
order mark:

```csharp
foreach (var row in parser.Parse(stream, Encoding.Latin1))
{
    // ...
}
```

When you pass a `TextReader` instead of a stream, the reader decides the encoding.
