# API reference

The public types of DelimitedFileParser, by namespace:

| Namespace | What's in it |
| --- | --- |
| <xref:DelimitedFileParser.Builder> | <xref:DelimitedFileParser.Builder.DelimitedInputBuilder>, where every parser starts, and the `MapFromAttributes` extension |
| <xref:DelimitedFileParser.Parser> | <xref:DelimitedFileParser.Parser.IDelimitedFileParser`1>, and the rows and errors it returns |
| <xref:DelimitedFileParser.Attributes> | The attributes that describe a record: column names, required fields, conversions, validators, delimiter, quote and culture |
| <xref:DelimitedFileParser.Validation> | <xref:DelimitedFileParser.Validation.IFieldValidator> and <xref:DelimitedFileParser.Validation.FieldValidationContext>, for writing your own validators |
| <xref:DelimitedFileParser> | The exceptions thrown when a record type or a file can't be read |

Start with <xref:DelimitedFileParser.Builder.DelimitedInputBuilder.For``1> and
<xref:DelimitedFileParser.Parser.IDelimitedFileParser`1.Parse(System.IO.Stream,System.Text.Encoding)>, or read
[Getting started](../guide/getting-started.md).
