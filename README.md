# DelimitedFileParser

# Installation

```cli
> Install-Package DelimitedFileParser -Version 1.0.0
```

A delimited file parser with support for mapping CSV data to generic types.

# Getting started

Using the following CSV file as an example:

| Name|Genus|Order|Sleep Total|Body Weight|Date Weighed
|-----|-----|-----|-----|-----|-----|
|Cheetah|Acinonyx|Carnivora|12.1|50.000|12/03/2018|
|Cow|Bos|Artiodactyla|4.0|600.000|10/10/2017|
|Guinea pig|Cavis|Rodentia|9.4|0.728|16/11/2017|


Define a class to describe each row of data:

```cs
public class Primate
{
    public string Name { get; set; }

    public string Genus { get; set; }

    public string Order { get; set; }

    public decimal? SleepTotal { get; set; }

    public decimal? BodyWeight { get; set; }

    public DateTime? WeighDate { get; set; }
}
```

# Class configuration
There are a number of attributes that can be used to influence how a type is parsed and validated.

## Setting a file delimiter

By default, the parser expects the file to be delimited with a comma ',' character.  It is however possible to change this behaviour by setting a different delimiter using the `[FieldDelimiter(char)]` attribute at the class level.

```cs
[FieldDelimiter('\t')]
public class Primate
{
    public string Name { get; set; }

    public string Genus { get; set; }

    public string Order { get; set; }

    public decimal? SleepTotal { get; set; }

    public decimal? BodyWeight { get; set; }

    public DateTime? WeighDate { get; set; }
}
```

## Mapping columns

Some properties in the class can map directly to the column defined within the file as their names match up.  Others however do not map directly, so additional metadata is needed to instruct the parser how to map the CSV data.

The `[ColumnName]` attribute can be used to tell the parser how a property maps to a column in a file:

```cs
public class Primate
{
    public string Name { get; set; }

    public string Genus { get; set; }

    public string Order { get; set; }

    [ColumnName("Sleep Total")]
    public decimal? SleepTotal { get; set; }

    [ColumnName("Body Weight")]
    public decimal? BodyWeight { get; set; }

    [ColumnName("Date Weighed")]
    public DateTime? WeighDate { get; set; }
}
```

## Mandatory fields
A property on a class can be markers as `[RequiredField]`.  If this column is not present in the file at all, parsing will not commence once the header data has been obtained.

If at the row level this field is absent, a `FieldError` will be reported for that property.

```cs
public class Primate
{
    [RequiredField]
    public string Name { get; set; }

    [RequiredField]
    public string Genus { get; set; }

    [RequiredField]
    public string Order { get; set; }

    [ColumnName("Sleep Total")]
    public decimal? SleepTotal { get; set; }

    [ColumnName("Body Weight")]
    public decimal? BodyWeight { get; set; }

    [ColumnName("Date Weighed")]
    public DateTime? WeighDate { get; set; }
}
```

## Property mapping
As fields are mapped to properties on a class, data type validation is performed to ensure the parsed data can be converted to the destination type.  The following property types are supported:

|Type|
|----|
| System.Boolean
| System.DateTime
| System.Decimal|
| System.Double|
| System.Guid|
| System.Int32|
| System.Nullable&lt;bool&gt;|
| System.Nullable&lt;DateTime&gt;|
| System.Nullable&lt;decimal&gt;|
| System.Nullable&lt;double&gt;|
| System.Nullable&lt;Guid&gt;|
| System.Nullable&lt;int&gt;|
| System.String|

Nullable types are recommended for value type fields so it is easier to identify whether a value is present in the file or not as a value of 0 is ambiguous.

If a value cannot be converted from a string to the destination type, an appropriate `FieldError` will be raised for that entry in the file.

### Custom date mappings
The file may contain dates in any number of formats. It is possible to tell the parser how to interpret the field value by decorating the property with a `[FieldConverter]` attribute.

This attribute is given a conversion type, and a format mask to apply.

```cs
public class Primate
{
    [Required]
    public string Name { get; set; }

    [Required]
    public string Genus { get; set; }

    [Required]
    public string Order { get; set; }

    [ColumnName("Sleep Total")]
    public decimal? SleepTotal { get; set; }

    [ColumnName("Body Weight")]
    [NumericValidator(minValue: 0.0)]
    public decimal? BodyWeight { get; set; }

    [ColumnName("Date Weighed")]
    [FieldConverter(ConversionType.Date, "dd/MM/yyyy")]
    public DateTime? WeighDate { get; set; }
}
```

## Property validation
It may be necessary for extra validation to be applied to a field other than what has already been described.  The following attributes enable metadata based validation to be applied:

### NumericValidator attribute
The `[NumericValidator]` attribute allows a property to be decorated with a minimum or maximum value (or both). 

```cs
public class Primate
{
    [RequiredField]
    public string Name { get; set; }

    [RequiredField]
    public string Genus { get; set; }

    [RequiredField]
    public string Order { get; set; }

    [ColumnName("Sleep Total")]
    public decimal? SleepTotal { get; set; }

    [ColumnName("Body Weight")]
    [NumericValidator(minValue: 0.0)]
    public decimal? BodyWeight { get; set; }

    [ColumnName("Date Weighed")]
    [FieldConverter(ConversionType.Date, "dd/MM/yyyy")]
    public DateTime? WeighDate { get; set; }
}
```

Values falling outside the range set by a numeric validator will cause a `FieldError` to be reported with appropriate text.

### RegexValidator attribute
The `[RegexValidator]` attribute allows a regular expression to be applied to the source string for a property. If the value does not match the provided pattern, a `FieldError` will be reported with a custom message.

```cs
public class Primate
{
    [RequiredField]
    [RegexValidator("[A-z]*", "Invalid primate name")]
    public string Name { get; set; }

    [RequiredField]
    public string Genus { get; set; }

    [RequiredField]
    public string Order { get; set; }

    [ColumnName("Sleep Total")]
    public decimal? SleepTotal { get; set; }

    [ColumnName("Body Weight")]
    [NumericValidator(minValue: 0.0)]
    public decimal? BodyWeight { get; set; }

    [ColumnName("Date Weighed")]
    [FieldConverter(ConversionType.Date, "dd/MM/yyyy")]
    public DateTime? WeighDate { get; set; }
}
```

### Allowed Values attribute
The `[AllowedValues]` attribute constrains the value of a field to a list of pre determined strings.

```cs
public class ConstainedClass
{
    [AllowedValues("Value1", "Value2")]
    public string EnumerationField { get; set;}
}
```

### Extensible attribute validation
It is possible for a client to extend the validation system by defining their own custom validator attributes.  

As a bogus example, we will create an attribute that enforces values to be in title case. A new attribute type needs to be created that extends `DelimitedFileParser.Attributes.ValidatorAttribute`

e.g.
```cs
public class TitleCaseValidatorAttribute : ValidatorAttribute 
{
}

```

For the validator to compile, it must provide an implementation of an `IFieldValidator` which will be used to perform the actual validation of the field. For simplicity, this is defined as an inner class:

```cs
public class TitleCaseValidatorAttribute : ValidatorAttribute 
{
    internal abstract IFieldValidator CreateValidator()
    {
        return new TitleCaseValidator();
    }

    class TitleCaseValidator : IFieldValidator
    {
        public bool Validate(string fieldValue, PropertyMapping property, ICollection<string> errorCollector)
        {
            if (!(char.IsUpper(fieldValue[0]) && fieldValue.Substring(1).All(char.IsUpper))
            {
                errorCollector.Add($"{fieldValue} should be in title case");
            }
        }
    }
}

```

Now the custom validator has been created, it can be added to the class to validate the file:

```cs
public class Primate
{
    [RequiredField]
    [RegexValidator("[A-z]*", "Invalid primate name")]
    [TitleCaseValidator]
    public string Name { get; set; }

    [RequiredField]
    [TitleCaseValidator]
    public string Genus { get; set; }

    [Required]
    public string Order { get; set; }

    [ColumnName("Sleep Total")]
    public decimal? SleepTotal { get; set; }

    [ColumnName("Body Weight")]
    [NumericValidator(minValue: 0.0)]
    public decimal? BodyWeight { get; set; }

    [ColumnName("Date Weighed")]
    [FieldConverter(ConversionType.Date, "dd/MM/yyyy")]
    public DateTime? WeighDate { get; set; }
}
```

# Building a parser
A parser is constructed using a `DelimitedInputBuilder` class (an implementation of the builder pattern).  A parser for the Primate class can be built using the following:

```cs
IDelimitedFileParser<Primate> parser =
    DelimitedInputBuilder
        .For<Primate>
        .MapFromAttributes()
        .Build();
```

This code example tells the builder to generate a parser using the attribute metadata defined within the class. It is possible (though not implemented) that the builder can add property mappings that are not attribute based (for legacy classes where you do not have access to the source code for example).

## Using the parser
The parser uses a push based approach to parsing files using the reactive framework (rx.net). Clients attach observers to the `RowParsed` observable prior to invoking the `ParseStream(inputStream)` method.

Each row in the file is then pushed to the caller via the `OnNext` method of the observer.

```cs

class ParserClient
{
    void DoParse(Stream inputStream)
    {
        IDelimitedFileParser<Primate> parser =
                DelimitedInputBuilder
                    .For<Primate>()
                    .MapFromAttributes()
                    .Build();

        parser.RowParsed.Subscribe(
            Observer.Create<ParsedRowResult<Primate>>(
                row => { /* notification for parsing a single row */},
                error => { /* notification of a parsing error */},
                () => { /* notification when parsing is complete */}
            ));

        parser.ParseStream(inputStream);
    }
}

```

# Producing example files
The parser is able to generate an example file with all expected headers that it has a mapping for.  This can be useful as a guide to users to know what file format is expected of them.

Generating this file can be done as follows:

```cs

class ExampleClient
{
    Stream ExampleFile()
    {
        IDelimitedFileParser<Primate> parser =
                DelimitedInputBuilder
                    .For<Primate>()
                    .MapFromAttributes()
                    .Build();

        return parser.CreateExampleFileStream();
    }
}
```

The result of calling `CreateExampleFileStream` will be a stream containing the following text.

```
Body Weight,Date Weighed,Genus,Name,Order,Sleep Total\r\n
```

## Column ordering
You may have observed that the example headers output by the parser are sorted alphanumerically.  This may be undesirable as a user is likely to expect key fields for the record to appear at the start of the table. It is possible to influence the ordering within the parser by assigning `[ColumnOrder]` attributes to each of the properties.  This attribute takes a position number which is then used to sort the properties in the parser prior to generating the headers.

The column order property can start at any position, not just 0 and can also be ommited from non key properties or even be duplicated across groups of properties.  The properties are sorted initially by their position, and then by their column name.

```cs
public class Primate
{
    [RequiredField]
    [RegexValidator("[A-z]*", "Invalid primate name")]
    [TitleCaseValidator]
    [ColumnOrder(0)]
    public string Name { get; set; }

    [RequiredField]
    [TitleCaseValidator]
    [ColumnOrder(1)]
    public string Genus { get; set; }

    [RequiredField]
    [ColumnOrder(2)]
    public string Order { get; set; }

    [ColumnName("Sleep Total")]
    [ColumnOrder(3)]
    public decimal? SleepTotal { get; set; }

    [ColumnName("Body Weight")]
    [NumericValidator(minValue: 0.0)]
    public decimal? BodyWeight { get; set; }

    [ColumnName("Date Weighed")]
    [FieldConverter(ConversionType.Date, "dd/MM/yyyy")]
    public DateTime? WeighDate { get; set; }
}
```

The annotated type above would produce the following header string:

```
Name,Genus,Order,Sleep Total,Body Weight,Date Weighed\r\n
```
