namespace SiteDemo.Records;

using DelimitedFileParser.Attributes;

public class Person
{
    [RequiredField]
    public string? Name { get; set; }

    public string? Height { get; set; }

    public string? Nickname { get; set; }
}
