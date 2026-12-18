namespace SiteDemo.Records;

using DelimitedFileParser.Attributes;

[Culture("en-GB")]
public class Product
{
    [RequiredField]
    public string? Name { get; set; }

    public string? Description { get; set; }

    [NumericValidator(minValue: 0)]
    public decimal Price { get; set; }
}
