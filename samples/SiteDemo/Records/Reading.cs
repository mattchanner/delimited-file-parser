namespace SiteDemo.Records;

using System;
using DelimitedFileParser.Attributes;

[FieldDelimiter(';')]
[Culture("de-DE")]
public class Reading
{
    [RequiredField]
    public string? Station { get; set; }

    [ColumnName("Temperatur")]
    public decimal? Temperature { get; set; }

    [ColumnName("Datum")]
    public DateTime? Date { get; set; }
}
