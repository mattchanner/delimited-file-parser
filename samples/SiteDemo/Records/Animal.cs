namespace SiteDemo.Records;

using System;
using DelimitedFileParser.Attributes;

[Culture("en-GB")]
public class Animal
{
    [RequiredField]
    public string? Name { get; set; }

    [RequiredField]
    public string? Genus { get; set; }

    [RequiredField]
    public string? Order { get; set; }

    [ColumnName("Body Weight")]
    [NumericValidator(minValue: 0)]
    public decimal? BodyWeight { get; set; }

    [ColumnName("Date Weighed")]
    [FieldConverter(ConversionType.Date, "dd/MM/yyyy")]
    public DateTime? WeighDate { get; set; }
}
